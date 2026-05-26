using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasRazorEilincita.Pages.Clientes
{
    public class IndexModel : PageModel
    {
        // colección de clientes
        public List<string> Clientes { get; set; }
        public void OnGet()
        {
            Clientes = new List<string>()
            {
                "Eileen Henriquez",
                "Cocolito Martínez",
                "Tenchis López",
                "Elmas Capito",
                "Elban Quito"
            };
        }
    }
}
