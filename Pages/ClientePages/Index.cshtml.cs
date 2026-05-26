using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;
using RutasRazorEilincita.Pages;

namespace RutasRazorEilincita.Pages.ClientePages;

public class IndexModel : PageModel
{
    private readonly RutasRazorEilincitaContext _context;

    public IndexModel(RutasRazorEilincitaContext context)
    {
        _context = context;
    }

    public IList<Cliente> Cliente { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Cliente = await _context.Cliente.ToListAsync();
    }
}
