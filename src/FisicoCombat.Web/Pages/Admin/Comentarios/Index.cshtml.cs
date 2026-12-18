using FisicoCombat.Web.Data;
using FisicoCombat.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FisicoCombat.Web.Pages.Admin.Comentarios;

/// <summary>Moderação de comentários (RF10): pendentes por padrão, filtro por status.</summary>
public class IndexModel(AppDbContext db) : PageModel
{
    public const string Todos = "Todos";
    public const int PorPagina = 20;

    /// <summary>Filtro vindo da URL: Pendente (padrão), Aprovado, Rejeitado ou Todos.</summary>
    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    /// <summary>Página atual vinda da URL ou do formulário de ação; ajustada ao intervalo válido em GET.</summary>
    [BindProperty(SupportsGet = true)]
    public int Pagina { get; set; } = 1;

    public int TotalPaginas { get; private set; }

    public List<Comentario> Comentarios { get; private set; } = [];

    /// <summary>Status filtrado; null quando o filtro é "Todos". Valores desconhecidos viram Pendente.</summary>
    public StatusComentario? Filtro =>
        string.Equals(Status, Todos, StringComparison.OrdinalIgnoreCase) ? null
        : Enum.TryParse(Status, ignoreCase: true, out StatusComentario s) && Enum.IsDefined(s) ? s
        : StatusComentario.Pendente;

    public string FiltroAtual => Filtro?.ToString() ?? Todos;

    public async Task OnGetAsync()
    {
        var consulta = db.Comentarios.AsNoTracking();
        if (Filtro is { } status) consulta = consulta.Where(c => c.Status == status);
        var total = await consulta.CountAsync();
        TotalPaginas = Math.Max(1, (total + PorPagina - 1) / PorPagina);
        Pagina = Math.Clamp(Pagina, 1, TotalPaginas);
        Comentarios = await consulta
            .Include(c => c.Usuario).Include(c => c.Postagem)
            .OrderByDescending(c => c.CriadoEm).ThenByDescending(c => c.Id)
            .Skip((Pagina - 1) * PorPagina).Take(PorPagina)
            .ToListAsync();
    }

    /// <summary>Parâmetros de consulta com o filtro de status ativo, para os links de paginação.</summary>
    public Dictionary<string, string> Rota(int pagina)
    {
        var rota = new Dictionary<string, string> { ["status"] = FiltroAtual };
        if (pagina > 1) rota["pagina"] = pagina.ToString();
        return rota;
    }

    public Task<IActionResult> OnPostAprovarAsync(int id) => MudarStatusAsync(id, StatusComentario.Aprovado, "Comentário aprovado e publicado.");

    public Task<IActionResult> OnPostRejeitarAsync(int id) => MudarStatusAsync(id, StatusComentario.Rejeitado, "Comentário rejeitado.");

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        if (await db.Comentarios.Where(c => c.Id == id).ExecuteDeleteAsync() == 0) return NotFound();
        TempData["Mensagem"] = "Comentário excluído.";
        return Redirecionar();
    }

    private async Task<IActionResult> MudarStatusAsync(int id, StatusComentario novo, string mensagem)
    {
        var alterados = await db.Comentarios.Where(c => c.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Status, novo));
        if (alterados == 0) return NotFound();
        TempData["Mensagem"] = mensagem;
        return Redirecionar();
    }

    private RedirectToPageResult Redirecionar() =>
        RedirectToPage(new { status = FiltroAtual, pagina = Pagina > 1 ? (int?)Pagina : null });
}
