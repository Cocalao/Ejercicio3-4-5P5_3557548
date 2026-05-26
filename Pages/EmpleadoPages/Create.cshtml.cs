using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;

namespace RutasRazorEilincita.Pages.EmpleadoPages;

public class CreateModel : PageModel
{
    private readonly RutasRazorEilincitaContext _context;

    public CreateModel(RutasRazorEilincitaContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Empleado Empleado { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Empleado.Add(Empleado);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
