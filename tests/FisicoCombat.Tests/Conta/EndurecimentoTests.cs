using System.Net;
using FisicoCombat.Tests.Infra;
using FisicoCombat.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FisicoCombat.Tests.Conta;

/// <summary>Endurecimento de "Minha conta" (bloqueio prévio) e login (hash fictício para e-mail inexistente).</summary>
public class EndurecimentoTests(FabricaApp app) : IClassFixture<FabricaApp>
{
    private async Task BloquearAsync(string usuarioId)
    {
        using var scope = app.Services.CreateScope();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
        var usuario = (await usuarios.FindByIdAsync(usuarioId))!;
        var r = await usuarios.SetLockoutEndDateAsync(usuario, DateTimeOffset.UtcNow.AddMinutes(15));
        Assert.True(r.Succeeded, string.Join("; ", r.Errors.Select(e => e.Description)));
    }

    private async Task<int> TentativasFalhasAsync(string usuarioId)
    {
        using var scope = app.Services.CreateScope();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
        return await usuarios.GetAccessFailedCountAsync((await usuarios.FindByIdAsync(usuarioId))!);
    }

    [Fact]
    public async Task Conta_bloqueada_nao_troca_senha_nem_com_senha_certa()
    {
        const string email = "bloqueada-troca-certa@teste.local";
        var usuario = await Apoio.CriarUsuarioAsync(app, email);
        var cliente = await Apoio.ClienteLogadoAsync(app, email);
        await BloquearAsync(usuario.Id);

        var resposta = await GerenciarTests.EnviarAsync(cliente, "Senha", new()
        {
            ["Senha.SenhaAtual"] = Apoio.SenhaPadrao,
            ["Senha.NovaSenha"] = "SenhaTrocada456",
            ["Senha.ConfirmarSenha"] = "SenhaTrocada456",
        });

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal("/Conta/Entrar", resposta.Headers.Location!.OriginalString);
        Assert.Contains("sua conta foi bloqueada", await Apoio.HtmlAsync(await cliente.GetAsync("/Conta/Entrar")));
        Assert.False(await Apoio.LogadoAsync(cliente));
        Assert.Equal(0, await TentativasFalhasAsync(usuario.Id));

        using var scope = app.Services.CreateScope();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
        var salvo = (await usuarios.FindByIdAsync(usuario.Id))!;
        Assert.True(await usuarios.CheckPasswordAsync(salvo, Apoio.SenhaPadrao), "A senha antiga deve continuar valendo.");
        Assert.False(await usuarios.CheckPasswordAsync(salvo, "SenhaTrocada456"), "A nova senha não pode ter sido gravada.");
    }

    [Fact]
    public async Task Conta_bloqueada_nao_exclui_conta_nem_com_senha_certa()
    {
        const string email = "bloqueada-exclui-certa@teste.local";
        var usuario = await Apoio.CriarUsuarioAsync(app, email);
        var cliente = await Apoio.ClienteLogadoAsync(app, email);
        await BloquearAsync(usuario.Id);

        var resposta = await GerenciarTests.EnviarAsync(cliente, "Excluir", new()
        {
            ["Exclusao.SenhaAtual"] = Apoio.SenhaPadrao,
        });

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal("/Conta/Entrar", resposta.Headers.Location!.OriginalString);
        Assert.Contains("sua conta foi bloqueada", await Apoio.HtmlAsync(await cliente.GetAsync("/Conta/Entrar")));
        Assert.False(await Apoio.LogadoAsync(cliente));
        Assert.True(await app.ExecutarAsync(db => db.Users.AnyAsync(u => u.Id == usuario.Id)), "O usuário deve continuar existindo.");
        Assert.Equal(0, await TentativasFalhasAsync(usuario.Id));
    }

    [Theory]
    [InlineData("Senha")]
    [InlineData("Excluir")]
    public async Task Conta_bloqueada_com_senha_errada_encerra_sessao_sem_incrementar_tentativas(string handler)
    {
        var email = $"bloqueada-errada-{handler.ToLowerInvariant()}@teste.local";
        var usuario = await Apoio.CriarUsuarioAsync(app, email);
        var cliente = await Apoio.ClienteLogadoAsync(app, email);
        await BloquearAsync(usuario.Id);
        var tentativasAntes = await TentativasFalhasAsync(usuario.Id);

        var campos = handler == "Excluir"
            ? new Dictionary<string, string> { ["Exclusao.SenhaAtual"] = "NaoEhEssa123" }
            : new Dictionary<string, string>
            {
                ["Senha.SenhaAtual"] = "NaoEhEssa123",
                ["Senha.NovaSenha"] = "SenhaTrocada456",
                ["Senha.ConfirmarSenha"] = "SenhaTrocada456",
            };

        var resposta = await GerenciarTests.EnviarAsync(cliente, handler, campos);

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal("/Conta/Entrar", resposta.Headers.Location!.OriginalString);
        Assert.Contains("sua conta foi bloqueada", await Apoio.HtmlAsync(await cliente.GetAsync("/Conta/Entrar")));
        Assert.False(await Apoio.LogadoAsync(cliente));
        Assert.Equal(tentativasAntes, await TentativasFalhasAsync(usuario.Id));
    }

    [Theory]
    [InlineData("Senha")]
    [InlineData("Excluir")]
    public async Task Conta_bloqueada_com_formulario_invalido_ainda_encerra_a_sessao(string handler)
    {
        var email = $"bloqueada-invalida-{handler.ToLowerInvariant()}@teste.local";
        var usuario = await Apoio.CriarUsuarioAsync(app, email);
        var cliente = await Apoio.ClienteLogadoAsync(app, email);
        await BloquearAsync(usuario.Id);

        var resposta = await GerenciarTests.EnviarAsync(cliente, handler, new());

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal("/Conta/Entrar", resposta.Headers.Location!.OriginalString);
        Assert.Contains("sua conta foi bloqueada", await Apoio.HtmlAsync(await cliente.GetAsync("/Conta/Entrar")));
        Assert.False(await Apoio.LogadoAsync(cliente));
        Assert.Equal(0, await TentativasFalhasAsync(usuario.Id));
    }

    [Fact]
    public async Task Login_com_email_inexistente_verifica_hash_ficticio_e_mantem_mensagem_unica()
    {
        var espiao = new HasherEspiao();
        using var fabrica = app.WithWebHostBuilder(b =>
            b.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPasswordHasher<Usuario>>();
                services.AddSingleton<IPasswordHasher<Usuario>>(espiao);
            }));
        var cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var verificacoesAntes = espiao.Verificacoes;

        var primeira = await Apoio.EntrarAsync(cliente, "inexistente@teste.local", "SenhaQualquer123");
        var hashesAposPrimeira = espiao.Hashes;
        var segunda = await Apoio.EntrarAsync(cliente, "outro-inexistente@teste.local", "OutraSenha456");

        Assert.Equal(HttpStatusCode.OK, primeira.StatusCode);
        Assert.Contains("E-mail ou senha incorretos.", await Apoio.HtmlAsync(primeira));
        Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
        Assert.Contains("E-mail ou senha incorretos.", await Apoio.HtmlAsync(segunda));
        Assert.False(await Apoio.LogadoAsync(cliente));
        Assert.Equal(verificacoesAntes + 2, espiao.Verificacoes);
        Assert.Equal("OutraSenha456", espiao.UltimaSenhaVerificada);
        Assert.Equal(hashesAposPrimeira, espiao.Hashes);
    }

    private sealed class HasherEspiao : IPasswordHasher<Usuario>
    {
        private readonly PasswordHasher<Usuario> _real = new();
        private int _verificacoes;
        private int _hashes;

        public int Verificacoes => Volatile.Read(ref _verificacoes);
        public int Hashes => Volatile.Read(ref _hashes);
        public string? UltimaSenhaVerificada { get; private set; }

        public string HashPassword(Usuario user, string password)
        {
            Interlocked.Increment(ref _hashes);
            return _real.HashPassword(user, password);
        }

        public PasswordVerificationResult VerifyHashedPassword(Usuario user, string hashedPassword, string providedPassword)
        {
            Interlocked.Increment(ref _verificacoes);
            UltimaSenhaVerificada = providedPassword;
            return _real.VerifyHashedPassword(user, hashedPassword, providedPassword);
        }
    }
}
