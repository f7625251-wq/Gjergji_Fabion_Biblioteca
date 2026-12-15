using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Biblioteca.Pages
{
    public class DisponibilitaModel : PageModel
    {
        private Services _Services;

        public DisponibilitaModel(Services Services)
        {
            _Services = Services;
        }

        public List<Libri> LibriList { get; set; } = new();

        public async Task OnGetAsync()
        {
            LibriList = await _Services.GetLibri();
        }


    }
}
