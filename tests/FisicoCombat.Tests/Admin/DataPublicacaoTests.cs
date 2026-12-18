using System.Net;
using System.Text.RegularExpressions;
using FisicoCombat.Tests.Infra;
using FisicoCombat.Web.Models;
using FisicoCombat.Web.Services;
using Microsoft.EntityFrameworkCore;
using static FisicoCombat.Tests.Admin.Auxiliar;

namespace FisicoCombat.Tests.Admin;

public class DataPublicacaoTests(FabricaApp app) : IClassFixture<FabricaApp>
{
    private const string MensagemDataFutura = "A data de publicação não pode estar no futuro.";

    private Task<Postagem?> BuscarAsync(string titulo) =>
        app.ExecutarAsync(db => db.Postagens.SingleOrDefaultAsync(p => p.Titulo == titulo));

    private static Dictionary<string, string> Noticia(string titulo, string? dataPublicacao = null)
    {
        var campos = new Dictionary<string, string>
        {
            ["Postagem.Tipo"] = "Noticia",
            ["Postagem.Titulo"] = titulo,
            ["Postagem.Conteudo"] = "Texto da postagem de teste.",
        };
        if (dataPublicacao is not null) campos["DataPublicacao"] = dataPublicacao;
        return campos;
    }

    [Fact]
    public async Task Criar_sem_data_grava_horario_atual_utc()
    {
        var cliente = await app.CriarClienteAdminAsync();
        var formulario = await HtmlAsync(await cliente.GetAsync("/Admin/Postagens/Criar"));
        Assert.Contains("Data de publicação (horário de Brasília)", formulario);
        Assert.Matches(@"<input[^>]*type=""datetime-local""[^>]*name=""DataPublicacao""", formulario);

        var inicio = DateTime.UtcNow;
        var resposta = await Formularios.EnviarAsync(cliente, "/Admin/Postagens/Criar",
            Noticia("Postagem sem data informada", dataPublicacao: ""));

        AssertRedirecionaPara(resposta, "/Admin/Postagens");
        var postagem = await BuscarAsync("Postagem sem data informada");
        Assert.NotNull(postagem);
        Assert.InRange(postagem.PublicadaEm, inicio.AddSeconds(-1), DateTime.UtcNow.AddSeconds(1));
    }

    [Fact]
    public async Task Criar_com_data_converte_brasilia_para_utc_e_exibe_na_pagina()
    {
        var cliente = await app.CriarClienteAdminAsync();
        var resposta = await Formularios.EnviarAsync(cliente, "/Admin/Postagens/Criar",
            Noticia("Treino histórico do CT", dataPublicacao: "2025-10-11T19:30"));

        AssertRedirecionaPara(resposta, "/Admin/Postagens");
        var postagem = await BuscarAsync("Treino histórico do CT");
        Assert.NotNull(postagem);
        Assert.Equal(new DateTime(2025, 10, 11, 22, 30, 0), postagem.PublicadaEm);

        var publico = app.CriarCliente();
        var detalhes = await HtmlAsync(await publico.GetAsync($"/Postagens/{postagem.Id}/{postagem.Slug}"));
        Assert.Contains("11/10/2025", detalhes);
    }

    [Fact]
    public async Task Criar_com_minuto_corrente_e_aceita()
    {
        var cliente = await app.CriarClienteAdminAsync();
        var agoraLocal = HoraLocal.DeUtc(DateTime.UtcNow);
        var valor = agoraLocal.ToString("yyyy-MM-ddTHH:mm");

        var resposta = await Formularios.EnviarAsync(cliente, "/Admin/Postagens/Criar",
            Noticia("Postagem no minuto atual", dataPublicacao: valor));

        AssertRedirecionaPara(resposta, "/Admin/Postagens");
        var postagem = await BuscarAsync("Postagem no minuto atual");
        Assert.NotNull(postagem);
        var localGravado = HoraLocal.DeUtc(postagem.PublicadaEm);
        Assert.Equal(valor, localGravado.ToString("yyyy-MM-ddTHH:mm"));
    }

    [Fact]
    public async Task Criar_com_data_futura_e_recusada_sem_gravar_nem_salvar_foto()
    {
        var cliente = await app.CriarClienteAdminAsync();
        var antes = ArquivosEnviados(app).Length;
        var futura = HoraLocal.DeUtc(DateTime.UtcNow).AddMinutes(10).ToString("yyyy-MM-ddTHH:mm");
        var campos = new Dictionary<string, string>
        {
            ["Postagem.Tipo"] = "Midia",
            ["Postagem.Titulo"] = "Postagem no futuro",
            ["Postagem.ImagemDescricao"] = "Foto de teste",
            ["AutorizacaoImagem"] = "true",
            ["DataPublicacao"] = futura,
        };

        var resposta = await Formularios.EnviarMultipartAsync(cliente, "/Admin/Postagens/Criar",
            campos, "Foto", Formularios.PngFalso(), "foto.png", "image/png");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Contains(MensagemDataFutura, await HtmlAsync(resposta));
        Assert.Null(await BuscarAsync("Postagem no futuro"));
        Assert.Equal(antes, ArquivosEnviados(app).Length);
    }

    [Fact]
    public async Task Editar_mostra_data_atual_altera_mantem_vazio_e_recusa_futura()
    {
        var cliente = await app.CriarClienteAdminAsync();
        var dataOriginalUtc = new DateTime(2025, 10, 11, 22, 30, 45, DateTimeKind.Utc);
        var id = await app.ExecutarAsync(async db =>
        {
            var p = new Postagem
            {
                Tipo = TipoPostagem.Noticia,
                Titulo = "Postagem para editar data",
                Slug = "postagem-para-editar-data-" + Guid.NewGuid().ToString("N")[..8],
                Conteudo = "Texto original.",
                PublicadaEm = dataOriginalUtc,
            };
            db.Postagens.Add(p);
            await db.SaveChangesAsync();
            return p.Id;
        });

        // GET preenche o input com a data atual em Brasília truncada ao minuto.
        var htmlGet = await HtmlAsync(await cliente.GetAsync($"/Admin/Postagens/Editar/{id}"));
        Assert.Matches(
            new Regex(@"<input[^>]*name=""DataPublicacao""[^>]*value=""2025-10-11T19:30""|<input[^>]*value=""2025-10-11T19:30""[^>]*name=""DataPublicacao"""),
            htmlGet);

        // POST com campo vazio mantém a data anterior (inclusive segundos).
        var respVazio = await Formularios.EnviarAsync(cliente, $"/Admin/Postagens/Editar/{id}",
            Noticia("Postagem para editar data", dataPublicacao: ""));
        AssertRedirecionaPara(respVazio, "/Admin/Postagens");
        var aposVazio = await app.ExecutarAsync(db => db.Postagens.SingleAsync(p => p.Id == id));
        Assert.Equal(dataOriginalUtc, aposVazio.PublicadaEm);

        // POST com data nova altera para o UTC correspondente.
        var respNova = await Formularios.EnviarAsync(cliente, $"/Admin/Postagens/Editar/{id}",
            Noticia("Postagem com data atualizada", dataPublicacao: "2024-05-20T08:15"));
        AssertRedirecionaPara(respNova, "/Admin/Postagens");
        var aposNova = await app.ExecutarAsync(db => db.Postagens.SingleAsync(p => p.Id == id));
        var novaDataUtc = new DateTime(2024, 5, 20, 11, 15, 0);
        Assert.Equal("Postagem com data atualizada", aposNova.Titulo);
        Assert.Equal(novaDataUtc, aposNova.PublicadaEm);

        // POST com data futura é recusado sem alterar nada.
        var futura = HoraLocal.DeUtc(DateTime.UtcNow).AddDays(1).ToString("yyyy-MM-ddTHH:mm");
        var respFutura = await Formularios.EnviarAsync(cliente, $"/Admin/Postagens/Editar/{id}",
            Noticia("Título que não deve ser salvo", dataPublicacao: futura));
        Assert.Equal(HttpStatusCode.OK, respFutura.StatusCode);
        Assert.Contains(MensagemDataFutura, await HtmlAsync(respFutura));
        var aposFutura = await app.ExecutarAsync(db => db.Postagens.SingleAsync(p => p.Id == id));
        Assert.Equal("Postagem com data atualizada", aposFutura.Titulo);
        Assert.Equal(novaDataUtc, aposFutura.PublicadaEm);
    }

    [Fact]
    public async Task Ordenacao_em_postagens_respeita_data_informada()
    {
        var cliente = await app.CriarClienteAdminAsync();
        // Cria a mais recente primeiro e a mais antiga depois para garantir que a ordem vem da data, não do Id.
        var respRecente = await Formularios.EnviarAsync(cliente, "/Admin/Postagens/Criar",
            Noticia("Postagem arquivo mais recente", dataPublicacao: "2025-08-15T14:00"));
        AssertRedirecionaPara(respRecente, "/Admin/Postagens");

        var respAntiga = await Formularios.EnviarAsync(cliente, "/Admin/Postagens/Criar",
            Noticia("Postagem arquivo mais antiga", dataPublicacao: "2024-03-10T09:00"));
        AssertRedirecionaPara(respAntiga, "/Admin/Postagens");

        // Cliente público sem o cookie TempData["Mensagem"] da criação anterior.
        var publico = app.CriarCliente();
        var lista = await HtmlAsync(await publico.GetAsync("/Postagens"));
        var posRecente = lista.IndexOf("Postagem arquivo mais recente", StringComparison.Ordinal);
        var posAntiga = lista.IndexOf("Postagem arquivo mais antiga", StringComparison.Ordinal);
        Assert.True(posRecente >= 0, "Postagem recente não apareceu em /Postagens.");
        Assert.True(posAntiga >= 0, "Postagem antiga não apareceu em /Postagens.");
        Assert.True(posRecente < posAntiga, "A postagem mais recente deveria aparecer antes da mais antiga.");
    }
}
