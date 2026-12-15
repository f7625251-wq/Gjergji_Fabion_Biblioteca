using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Biblioteca.Pages
{
    public class NoleggiModel : PageModel
    {
        private Services _Services;

        public NoleggiModel(Services Services)
        {
            _Services = Services;
        }

        public List<Services.NoleggioDettaglio> NoleggiList { get; set; } = new();

        public async Task OnGetAsync()
        {
            NoleggiList = await _Services.GetAllNoleggi();
        }
    }
}
