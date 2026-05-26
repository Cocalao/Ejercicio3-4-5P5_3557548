using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasRazorEilincita.Pages
{
    public class OficinasModel : PageModel
    {
        private readonly ILogger<OficinasModel> _logger;
        public DateTime FechaCreacion { get; set; } = new DateTime(2026, 5, 10);

        public int DiasDesdeCreacion { get; set; }

        public OficinasModel(ILogger<OficinasModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
            public int Id { get; set; }
        public void OnGet()
        {
            if (Id == 0)
            {
                Id = 1;
            }
        }
    }
}
