using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Biblioteca.Pages
{
    public class RestituisciModel : PageModel
    {
        private Services _Services;

        public RestituisciModel(Services Services)
        {
            _Services = Services;
        }

        [BindProperty]
        public Noleggi noleggio { get; set; } = new();
        public List<Noleggi> NoleggiList { get; set; } = new();

        public async Task OnGetAsync()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var validNoleggio = await _Services.GetNoleggi(noleggio.IdNoleggio);

            if (validNoleggio is null)
            {
                ViewData["Esito"] = "Noleggio non trovato!";
                return Page();

            }
            else
            {
                await _Services.RestituisciNoleggio(noleggio.IdNoleggio);
                ViewData["Esito"] = "Noleggio restituito con successo!";
            }
            return Page();
        }
    }
}
