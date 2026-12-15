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

        public List<Utenti> UtentiList { get; set; } = new();
        public async Task OnGet()
        {
            UtentiList = await _Services.GetUtenti();
        }
    }
}
