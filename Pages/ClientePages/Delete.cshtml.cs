using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;
using RutasRazorEilincita.Pages;

namespace RutasRazorEilincita.Pages.ClientePages;

public class DeleteModel : PageModel
{
    private readonly RutasRazorEilincitaContext _context;

    public DeleteModel(RutasRazorEilincitaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Cliente.FirstOrDefaultAsync(m => m.Id == id);
        if (cliente is null)
        {
            return NotFound();
        }
        else
        {
            Cliente = cliente;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Cliente.FindAsync(id);
        if (cliente != null)
        {
            Cliente = cliente;
            _context.Cliente.Remove(Cliente);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
