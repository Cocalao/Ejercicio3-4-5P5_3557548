using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasRazorEilincita.Models;

namespace RutasRazorEilincita.Pages.ClientePages;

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
    public Cliente Cliente { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Cliente.Add(Cliente);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
