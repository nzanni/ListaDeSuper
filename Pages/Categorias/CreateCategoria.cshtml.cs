using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Categorias
{
    public class CreateCategoriaModel : PageModel
    {
        public void OnGet() {
        }

        [BindProperty]
        public Categoria Categoria { get; set; }

   
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Categoria.Id = DatosCompartidos.ObtenerNuevoId();
            DatosCompartidos.Categorias.Add(Categoria);
            return RedirectToPage("IndexCategoria");

        }
    }
}

