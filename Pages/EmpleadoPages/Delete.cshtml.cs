using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;
using RutasRazorEilincita.Pages;

namespace RutasRazorEilincita.Pages.EmpleadoPages;

public class DeleteModel : PageModel
{
    private readonly RutasRazorEilincitaContext _context;

    public DeleteModel(RutasRazorEilincitaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Empleado Empleado { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleado.FirstOrDefaultAsync(m => m.Id == id);
        if (empleado is null)
        {
            return NotFound();
        }
        else
        {
            Empleado = empleado;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleado.FindAsync(id);
        if (empleado != null)
        {
            Empleado = empleado;
            _context.Empleado.Remove(Empleado);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
