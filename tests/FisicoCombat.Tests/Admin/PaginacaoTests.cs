using System.Net;
using System.Text.RegularExpressions;
using FisicoCombat.Tests.Infra;
using FisicoCombat.Web.Models;
using Microsoft.EntityFrameworkCore;
using static FisicoCombat.Tests.Admin.Auxiliar;

namespace FisicoCombat.Tests.Admin;

/// <summary>Paginação de 20 itens nas listas administrativas de postagens e moderação de comentários.</summary>
public partial class PaginacaoTests
{
    [GeneratedRegex(@"<tbody>(.*?)</tbody>", RegexOptions.Singleline)]
    private static partial Regex CorpoTabelaRegex();

    [GeneratedRegex(@"<tr>\s*<td>([^<]+)</td>", RegexOptions.Singleline)]
    private static partial Regex TituloLinhaRegex();

    [GeneratedRegex(@"<p class=""mb-3"" style=""white-space: pre-line"">([^<]+)</p>")]
    private static partial Regex TextoComentarioRegex();

    [GeneratedRegex(@"<nav aria-label=""Paginação""[^>]*>.*?</nav>", RegexOptions.Singleline)]
    private static partial Regex NavPaginacaoRegex();

    [GeneratedRegex(@"<a [^>]*aria-current=""page""[^>]*>([^<]*)</a>")]
    private static partial Regex PaginaAtualRegex();

    [GeneratedRegex(@"<form method=""post"" action=""([^""]+)""")]
    private static partial Regex ActionFormularioRegex();

    private static List<string> TitulosTabela(string html)
    {
        var tbody = CorpoTabelaRegex().Match(html);
        if (!tbody.Success) return [];
        return TituloLinhaRegex().Matches(tbody.Groups[1].Value)
            .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value))
            .ToList();
    }

    private static List<string> TextosComentarios(string html) =>
        TextoComentarioRegex().Matches(html)
            .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value))
            .ToList();

    private static string? BlocoPaginacao(string html) =>
        NavPaginacaoRegex().Match(html) is { Success: true } m ? m.Value : null;

    private static List<string> PaginasAtuais(string blocoPaginacao) =>
        PaginaAtualRegex().Matches(blocoPaginacao).Select(m => m.Groups[1].Value).ToList();

    private static async Task CriarPostagensAsync(FabricaApp app, int quantidade, bool mesmaDataNosUltimos = false)
    {
        var inicio = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        await app.ExecutarAsync(async db =>
        {
            for (var i = 1; i <= quantidade; i++)
            {
                // Quando pedido, os dois últimos compartilham a mesma data para testar o desempate por Id desc.
                var deslocamento = mesmaDataNosUltimos && i == quantidade ? i - 1 : i;
                db.Postagens.Add(new Postagem
                {
                    Titulo = $"Postagem {i:00}",
                    Slug = $"postagem-{i:00}-{Guid.NewGuid():N}",
                    Tipo = TipoPostagem.Noticia,
                    Conteudo = "Conteúdo de teste.",
                    PublicadaEm = inicio.AddHours(deslocamento),
                });
            }
            await db.SaveChangesAsync();
        });
    }

    private static async Task<List<int>> CriarComentariosAsync(FabricaApp app, string usuarioId, int quantidade,
        StatusComentario status = StatusComentario.Pendente, string prefixo = "Comentário")
    {
        var inicio = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        var ids = new List<int>(quantidade);
        await app.ExecutarAsync(async db =>
        {
            var postagem = new Postagem
            {
                Titulo = "Postagem para moderação",
                Slug = "postagem-moderacao-" + Guid.NewGuid().ToString("N"),
                Tipo = TipoPostagem.Noticia,
                Conteudo = "Texto.",
                PublicadaEm = inicio,
            };
            db.Postagens.Add(postagem);

            var criados = new List<Comentario>(quantidade);
            for (var i = 1; i <= quantidade; i++)
            {
                var c = new Comentario
                {
                    Postagem = postagem,
                    UsuarioId = usuarioId,
                    Texto = $"{prefixo} {i:00}",
                    Status = status,
                    CriadoEm = inicio.AddMinutes(i),
                };
                db.Comentarios.Add(c);
                criados.Add(c);
            }
            await db.SaveChangesAsync();
            ids.AddRange(criados.Select(c => c.Id));
        });
        return ids;
    }

    [Fact]
    public async Task Postagens_ate_20_nao_mostram_paginacao()
    {
        using var app = new FabricaApp();
        await CriarPostagensAsync(app, 20);
        var admin = await app.CriarClienteAdminAsync();

        var resposta = await admin.GetAsync("/Admin/Postagens");
        var html = await HtmlAsync(resposta);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(20, TitulosTabela(html).Count);
        Assert.Null(BlocoPaginacao(html));
    }

    [Fact]
    public async Task Postagens_com_mais_de_20_paginam_20_por_pagina_e_ajustam_limites()
    {
        using var app = new FabricaApp();
        await CriarPostagensAsync(app, 23, mesmaDataNosUltimos: true);
        var admin = await app.CriarClienteAdminAsync();

        // Página 1: 20 mais recentes (desempate por Id desc coloca Postagem 23 antes da 22).
        var html1 = await HtmlAsync(await admin.GetAsync("/Admin/Postagens"));
        var titulos1 = TitulosTabela(html1);
        Assert.Equal(20, titulos1.Count);
        Assert.Equal("Postagem 23", titulos1[0]);
        Assert.Equal("Postagem 22", titulos1[1]);
        Assert.Equal("Postagem 04", titulos1[^1]);

        var nav1 = BlocoPaginacao(html1);
        Assert.NotNull(nav1);
        Assert.Equal(["1"], PaginasAtuais(nav1));
        Assert.Contains("href=\"/Admin/Postagens?pagina=2\"", nav1);
        Assert.Contains("Próxima", nav1);
        Assert.DoesNotContain("Anterior", nav1);

        // Página 2: 3 restantes.
        var html2 = await HtmlAsync(await admin.GetAsync("/Admin/Postagens?pagina=2"));
        var titulos2 = TitulosTabela(html2);
        Assert.Equal(["Postagem 03", "Postagem 02", "Postagem 01"], titulos2);

        var nav2 = BlocoPaginacao(html2);
        Assert.NotNull(nav2);
        Assert.Equal(["2"], PaginasAtuais(nav2));
        Assert.Contains("Anterior", nav2);
        Assert.DoesNotContain("Próxima", nav2);

        // pagina=0 vira 1; pagina=99 vira a última.
        var htmlZero = await HtmlAsync(await admin.GetAsync("/Admin/Postagens?pagina=0"));
        Assert.Equal(titulos1, TitulosTabela(htmlZero));
        Assert.Equal(["1"], PaginasAtuais(BlocoPaginacao(htmlZero)!));

        var htmlAlem = await HtmlAsync(await admin.GetAsync("/Admin/Postagens?pagina=99"));
        Assert.Equal(titulos2, TitulosTabela(htmlAlem));
        Assert.Equal(["2"], PaginasAtuais(BlocoPaginacao(htmlAlem)!));
    }

    [Fact]
    public async Task Moderacao_ate_20_nao_mostra_paginacao()
    {
        using var app = new FabricaApp();
        var (_, autor) = await app.CriarClienteUsuarioAsync("autor-20@teste.local");
        await CriarComentariosAsync(app, autor.Id, 20);
        var admin = await app.CriarClienteAdminAsync();

        var resposta = await admin.GetAsync("/Admin/Comentarios");
        var html = await HtmlAsync(resposta);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(20, TextosComentarios(html).Count);
        Assert.Null(BlocoPaginacao(html));
    }

    [Fact]
    public async Task Moderacao_com_mais_de_20_pagina_preservando_status_e_limites()
    {
        using var app = new FabricaApp();
        var (_, autor) = await app.CriarClienteUsuarioAsync("autor-pag@teste.local");
        await CriarComentariosAsync(app, autor.Id, 22, StatusComentario.Pendente, "Pendente");
        await CriarComentariosAsync(app, autor.Id, 21, StatusComentario.Aprovado, "Aprovado");
        var admin = await app.CriarClienteAdminAsync();

        // Pendentes (padrão): página 1 com 20 mais recentes e links preservando status=Pendente.
        var html1 = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios"));
        var textos1 = TextosComentarios(html1);
        Assert.Equal(20, textos1.Count);
        Assert.Equal("Pendente 22", textos1[0]);
        Assert.Equal("Pendente 03", textos1[^1]);

        var nav1 = BlocoPaginacao(html1);
        Assert.NotNull(nav1);
        Assert.Equal(["1"], PaginasAtuais(nav1));
        Assert.Contains("status=Pendente", nav1);
        Assert.Contains("pagina=2", nav1);

        // Página 2 de Pendentes.
        var html2 = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios?status=Pendente&pagina=2"));
        var textos2 = TextosComentarios(html2);
        Assert.Equal(["Pendente 02", "Pendente 01"], textos2);
        var nav2 = BlocoPaginacao(html2);
        Assert.NotNull(nav2);
        Assert.Equal(["2"], PaginasAtuais(nav2));
        Assert.Contains("status=Pendente", nav2);

        // Filtro Aprovado preserva status=Aprovado na paginação.
        var htmlAprov1 = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios?status=Aprovado"));
        Assert.Equal(20, TextosComentarios(htmlAprov1).Count);
        var navAprov = BlocoPaginacao(htmlAprov1);
        Assert.NotNull(navAprov);
        Assert.Contains("status=Aprovado", navAprov);
        Assert.Contains("pagina=2", navAprov);

        var htmlAprov2 = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios?status=Aprovado&pagina=2"));
        Assert.Equal(["Aprovado 01"], TextosComentarios(htmlAprov2));

        // Limites: pagina=0 -> 1 e pagina=99 -> última.
        var htmlZero = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios?status=Pendente&pagina=0"));
        Assert.Equal(textos1, TextosComentarios(htmlZero));

        var htmlAlem = await HtmlAsync(await admin.GetAsync("/Admin/Comentarios?status=Pendente&pagina=99"));
        Assert.Equal(textos2, TextosComentarios(htmlAlem));
    }

    [Fact]
    public async Task Moderacao_acoes_na_pagina_2_voltam_para_mesma_pagina_e_filtro_e_fazem_clamp()
    {
        using var app = new FabricaApp();
        var (_, autor) = await app.CriarClienteUsuarioAsync("autor-acoes@teste.local");
        var ids = await CriarComentariosAsync(app, autor.Id, 23, StatusComentario.Pendente, "Moderar");
        var admin = await app.CriarClienteAdminAsync();

        // Na página 2 ficam os 3 mais antigos: ids[2], ids[1], ids[0].
        var urlPag2 = "/Admin/Comentarios?status=Pendente&pagina=2";
        var htmlPag2 = await (await admin.GetAsync(urlPag2)).Content.ReadAsStringAsync();

        // Extrai as actions reais dos formulários de Aprovar, Rejeitar e Excluir para o primeiro item da página 2 (ids[2]).
        var actions = ActionFormularioRegex().Matches(htmlPag2)
            .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value))
            .ToList();

        var actionAprovar = Assert.Single(actions, a => a.Contains($"id={ids[2]}") && a.Contains("handler=Aprovar"));
        Assert.Contains("status=Pendente", actionAprovar);
        Assert.Contains("pagina=2", actionAprovar);

        var aprovar = await Formularios.EnviarAsync(admin, urlPag2, [], actionAprovar);
        AssertRedirecionaPara(aprovar, "/Admin/Comentarios?status=Pendente&pagina=2");
        Assert.Equal(StatusComentario.Aprovado,
            await app.ExecutarAsync(db => db.Comentarios.Where(c => c.Id == ids[2]).Select(c => c.Status).SingleAsync()));

        // Rejeitar o segundo item da página 2 (ids[1]) mantém status e pagina=2.
        var htmlPag2AposAprovar = await (await admin.GetAsync(urlPag2)).Content.ReadAsStringAsync();
        var actionRejeitar = Assert.Single(
            ActionFormularioRegex().Matches(htmlPag2AposAprovar).Select(m => WebUtility.HtmlDecode(m.Groups[1].Value)),
            a => a.Contains($"id={ids[1]}") && a.Contains("handler=Rejeitar"));
        var rejeitar = await Formularios.EnviarAsync(admin, urlPag2, [], actionRejeitar);
        AssertRedirecionaPara(rejeitar, "/Admin/Comentarios?status=Pendente&pagina=2");
        Assert.Equal(StatusComentario.Rejeitado,
            await app.ExecutarAsync(db => db.Comentarios.Where(c => c.Id == ids[1]).Select(c => c.Status).SingleAsync()));

        // Excluir o último item da página 2 (ids[0]): redireciona com pagina=2, e o clamp ao abrir leva à página 1 (20 itens, sem paginação).
        var htmlPag2AposRejeitar = await (await admin.GetAsync(urlPag2)).Content.ReadAsStringAsync();
        var actionExcluir = Assert.Single(
            ActionFormularioRegex().Matches(htmlPag2AposRejeitar).Select(m => WebUtility.HtmlDecode(m.Groups[1].Value)),
            a => a.Contains($"id={ids[0]}") && a.Contains("handler=Excluir"));
        var excluir = await Formularios.EnviarAsync(admin, urlPag2, [], actionExcluir);
        AssertRedirecionaPara(excluir, "/Admin/Comentarios?status=Pendente&pagina=2");
        Assert.False(await app.ExecutarAsync(db => db.Comentarios.AnyAsync(c => c.Id == ids[0])));

        var aposClamp = await HtmlAsync(await admin.GetAsync(excluir.Headers.Location));
        Assert.Equal(20, TextosComentarios(aposClamp).Count);
        Assert.Null(BlocoPaginacao(aposClamp));

        // Filtro não-padrão (Todos) também é preservado na página 2 (22 comentários no total após 1 exclusão).
        var urlTodos2 = "/Admin/Comentarios?status=Todos&pagina=2";
        var htmlTodos2 = await (await admin.GetAsync(urlTodos2)).Content.ReadAsStringAsync();
        var actionTodos = Assert.Single(
            ActionFormularioRegex().Matches(htmlTodos2).Select(m => WebUtility.HtmlDecode(m.Groups[1].Value)),
            a => a.Contains($"id={ids[1]}") && a.Contains("handler=Aprovar"));
        var aprovarTodos = await Formularios.EnviarAsync(admin, urlTodos2, [], actionTodos);
        AssertRedirecionaPara(aprovarTodos, "/Admin/Comentarios?status=Todos&pagina=2");
    }
}
