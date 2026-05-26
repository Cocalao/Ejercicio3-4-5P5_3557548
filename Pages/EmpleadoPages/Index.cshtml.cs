using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;

namespace RutasRazorEilincita.Pages.EmpleadoPages;

public class IndexModel : PageModel
{
    private readonly RutasRazorEilincitaContext _context;

    public IndexModel(RutasRazorEilincitaContext context)
    {
        _context = context;
    }

    public IList<Empleado> Empleado { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Empleado = await _context.Empleado.ToListAsync();
    }
}
