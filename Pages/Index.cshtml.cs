using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Biblioteca.Pages
{
    public class IndexModel : PageModel
    {
        private Services _Services;

        public IndexModel(Services Services)
        {
            _Services = Services;
        }

        [BindProperty]
        public Utenti utente { get; set; } = new();

        [BindProperty]
        public Libri libro { get; set; } = new();

        public List<Utenti> UtentiList { get; set; } = new();

        public async Task OnGetAsync()
        {
            UtentiList = await _Services.GetUtenti();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var validUtente = await _Services.GetUtente(utente.Nome, utente.Cognome);
            var validLibro = await _Services.GetLibro(libro.Titolo, libro.Autore);
            if (validUtente is null || validLibro is null)
            {
                ViewData["Esito"] = "Utente o libro non trovati!";
                return Page();
            }
            else
            {
                ViewData["Esito"] = "Noleggio creato con successo!";
                var noleggio = await _Services.CreateNoleggio(validUtente.IdUtente, validLibro.IdLibro);
                return Page();
            }
        }
    }
}
