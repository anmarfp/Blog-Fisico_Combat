using System.Net;
using FisicoCombat.Tests.Conta;
using FisicoCombat.Tests.Infra;
using FisicoCombat.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;

namespace FisicoCombat.Tests.Publico;

/// <summary>Regras de envio de comentários: sessão de conta excluída e limite de pendentes por usuário.</summary>
public class ComentariosTests(FabricaApp app) : IClassFixture<FabricaApp>
{
    private async Task<Postagem> CriarPostagemAsync(string titulo)
    {
        var postagem = new Postagem
        {
            Titulo = titulo,
            Slug = "postagem-" + Guid.NewGuid().ToString("N")[..8],
            Tipo = TipoPostagem.Noticia,
            Conteudo = "Texto da postagem de teste.",
            PublicadaEm = DateTime.UtcNow,
        };
        await app.ExecutarAsync(async db =>
        {
            db.Postagens.Add(postagem);
            await db.SaveChangesAsync();
        });
        return postagem;
    }

    private static string Caminho(Postagem p) => $"/Postagens/{p.Id}/{p.Slug}";

    [Fact]
    public async Task Comentar_com_cookie_de_conta_excluida_encerra_sessao_e_leva_ao_login_com_retorno()
    {
        var postagem = await CriarPostagemAsync("Postagem para conta excluída");
        var usuario = await Apoio.CriarUsuarioAsync(app, "excluida-comentar@teste.local");
        var cliente = await Apoio.ClienteLogadoAsync(app, "excluida-comentar@teste.local");

        // Abre a postagem antes de a conta ser excluída para obter o token antiforgery com a sessão real.
        var htmlPostagem = await (await cliente.GetAsync(Caminho(postagem))).Content.ReadAsStringAsync();
        var token = Formularios.Token(htmlPostagem);

        using (var scope = app.Services.CreateScope())
        {
            var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
            var encontrado = await usuarios.FindByIdAsync(usuario.Id);
            Assert.NotNull(encontrado);
            var resultado = await usuarios.DeleteAsync(encontrado);
            Assert.True(resultado.Succeeded);
        }

        var resposta = await cliente.PostAsync(Caminho(postagem) + "?handler=Comentar",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Texto"] = "Comentário enviado após exclusão da conta",
                ["__RequestVerificationToken"] = token,
            }));

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal($"/Conta/Entrar?ReturnUrl={Uri.EscapeDataString(Caminho(postagem))}", resposta.Headers.Location!.OriginalString);

        Assert.True(resposta.Headers.TryGetValues(HeaderNames.SetCookie, out var cabecalhosCookie));
        var cookies = SetCookieHeaderValue.ParseList(cabecalhosCookie.ToList());
        var cookieAuth = Assert.Single(cookies, c => c.Name.Equals("fisicocombat.auth", StringComparison.Ordinal));
        Assert.True(string.IsNullOrEmpty(cookieAuth.Value.Value));
        Assert.True(cookieAuth.Expires is { } expira && expira <= DateTimeOffset.UtcNow);

        Assert.Equal(0, await app.ExecutarAsync(db => db.Comentarios.CountAsync(c => c.PostagemId == postagem.Id)));

        var telaLogin = await cliente.GetAsync(resposta.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, telaLogin.StatusCode);
        Assert.Contains("Sua sessão expirou. Entre novamente para comentar.", await Html.TextoAsync(telaLogin));
        Assert.False(await Apoio.LogadoAsync(cliente));
    }

    [Fact]
    public async Task Usuario_comum_com_5_pendentes_em_todo_o_blog_e_bloqueado()
    {
        var p1 = await CriarPostagemAsync("Postagem um");
        var p2 = await CriarPostagemAsync("Postagem dois");
        var p3 = await CriarPostagemAsync("Postagem três");
        var (cliente, usuario) = await app.CriarClienteUsuarioAsync("cinco-pendentes@teste.local");

        await app.ExecutarAsync(async db =>
        {
            db.Comentarios.AddRange(
                new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = "Pendente 1", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = "Pendente 2", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = "Pendente 3", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p2.Id, UsuarioId = usuario.Id, Texto = "Pendente 4", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p2.Id, UsuarioId = usuario.Id, Texto = "Pendente 5", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow });
            await db.SaveChangesAsync();
        });

        var resposta = await Formularios.EnviarAsync(cliente, Caminho(p3),
            new() { ["Texto"] = "Sexto comentário bloqueado" }, Caminho(p3) + "?handler=Comentar");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var html = await Html.TextoAsync(resposta);
        Assert.Contains("Você já tem 5 comentários aguardando moderação. Aguarde a aprovação do administrador para enviar outros.", html);
        Assert.Contains("Sexto comentário bloqueado", html);
        Assert.Equal(0, await app.ExecutarAsync(db => db.Comentarios.CountAsync(c => c.PostagemId == p3.Id)));
        Assert.Equal(5, await app.ExecutarAsync(db => db.Comentarios.CountAsync(c => c.UsuarioId == usuario.Id)));
    }

    [Fact]
    public async Task Usuario_comum_com_4_pendentes_mais_aprovados_e_rejeitados_grava_normalmente()
    {
        var p1 = await CriarPostagemAsync("Postagem histórico");
        var p2 = await CriarPostagemAsync("Postagem destino");
        var (cliente, usuario) = await app.CriarClienteUsuarioAsync("quatro-pendentes@teste.local");
        var (_, outro) = await app.CriarClienteUsuarioAsync("outro-limite@teste.local");

        await app.ExecutarAsync(async db =>
        {
            for (var i = 1; i <= 4; i++)
                db.Comentarios.Add(new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = $"Pendente {i}", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow });
            db.Comentarios.AddRange(
                new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = "Aprovado 1", Status = StatusComentario.Aprovado, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p2.Id, UsuarioId = usuario.Id, Texto = "Aprovado 2", Status = StatusComentario.Aprovado, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p1.Id, UsuarioId = usuario.Id, Texto = "Rejeitado 1", Status = StatusComentario.Rejeitado, CriadoEm = DateTime.UtcNow },
                new Comentario { PostagemId = p2.Id, UsuarioId = usuario.Id, Texto = "Rejeitado 2", Status = StatusComentario.Rejeitado, CriadoEm = DateTime.UtcNow });
            // Pendentes de outro usuário não entram na cota deste usuário.
            for (var i = 1; i <= 5; i++)
                db.Comentarios.Add(new Comentario { PostagemId = p1.Id, UsuarioId = outro.Id, Texto = $"Outro {i}", Status = StatusComentario.Pendente, CriadoEm = DateTime.UtcNow });
            await db.SaveChangesAsync();
        });

        var resposta = await Formularios.EnviarAsync(cliente, Caminho(p2),
            new() { ["Texto"] = "Quinto comentário pendente permitido" }, Caminho(p2) + "?handler=Comentar");

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal(Caminho(p2) + "#comentarios", resposta.Headers.Location!.OriginalString);
        var gravado = await app.ExecutarAsync(db => db.Comentarios.SingleAsync(
            c => c.PostagemId == p2.Id && c.UsuarioId == usuario.Id && c.Status == StatusComentario.Pendente));
        Assert.Equal("Quinto comentário pendente permitido", gravado.Texto);
    }

    [Fact]
    public async Task Administrador_nao_tem_limite_de_comentarios_pendentes()
    {
        var postagem = await CriarPostagemAsync("Postagem para administrador");
        var clienteAdmin = await app.CriarClienteAdminAsync();
        var admin = await app.ExecutarAsync(db => db.Users.SingleAsync(u => u.Email == FabricaApp.AdminEmail));

        await app.ExecutarAsync(async db =>
        {
            for (var i = 1; i <= 5; i++)
                db.Comentarios.Add(new Comentario
                {
                    PostagemId = postagem.Id,
                    UsuarioId = admin.Id,
                    Texto = $"Admin pendente {i}",
                    Status = StatusComentario.Pendente,
                    CriadoEm = DateTime.UtcNow,
                });
            await db.SaveChangesAsync();
        });

        var resposta = await Formularios.EnviarAsync(clienteAdmin, Caminho(postagem),
            new() { ["Texto"] = "Sexto pendente do administrador" }, Caminho(postagem) + "?handler=Comentar");

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal(Caminho(postagem) + "#comentarios", resposta.Headers.Location!.OriginalString);
        Assert.Equal(6, await app.ExecutarAsync(db => db.Comentarios.CountAsync(
            c => c.PostagemId == postagem.Id && c.UsuarioId == admin.Id && c.Status == StatusComentario.Pendente)));
    }
}
