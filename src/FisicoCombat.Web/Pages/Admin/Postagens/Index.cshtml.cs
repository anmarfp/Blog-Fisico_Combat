using FisicoCombat.Web.Data;
using FisicoCombat.Web.Models;
using FisicoCombat.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FisicoCombat.Web.Pages.Admin.Postagens;

public class IndexModel(AppDbContext db) : PageModel
{
    public const int PorPagina = 20;

    public List<Postagem> Postagens { get; private set; } = [];
    public int Pagina { get; private set; }
    public int TotalPaginas { get; private set; }

    public async Task OnGetAsync(int pagina = 1)
    {
        var total = await db.Postagens.CountAsync();
        TotalPaginas = Math.Max(1, (total + PorPagina - 1) / PorPagina);
        Pagina = Math.Clamp(pagina, 1, TotalPaginas);
        Postagens = await db.Postagens.AsNoTracking()
            .Include(p => p.Modalidade)
            .OrderByDescending(p => p.PublicadaEm).ThenByDescending(p => p.Id)
            .Skip((Pagina - 1) * PorPagina).Take(PorPagina)
            .ToListAsync();
    }

    /// <summary>Parâmetros de consulta para os links de paginação.</summary>
    public Dictionary<string, string> Rota(int pagina) =>
        pagina > 1 ? new() { ["pagina"] = pagina.ToString() } : new();

    /// <summary>Data gravada em UTC exibida no horário do Rio de Janeiro (dd/MM/aaaa HH:mm).</summary>
    public static string DataLocal(DateTime utc) =>
        HoraLocal.DeUtc(utc).ToString("dd/MM/yyyy HH:mm");
}
