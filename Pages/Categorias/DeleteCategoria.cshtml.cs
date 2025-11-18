using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Categorias
{
    public class DeleteCategoriasModel : PageModel
    {
        [BindProperty]
        public Categoria Categoria { get; set; }
        public void OnGet(int id)
        {
            foreach (var c in DatosCompartidos.Categorias)
            {
                if (c.Id == id)
                {
                    Categoria = c;
                    break;
                }

            }
        }
        public IActionResult OnPost()
        {
            Categoria categoriaAEliminar = null;

            foreach (var c in DatosCompartidos.Categorias)
            {
                if (c.Id == Categoria.Id)
                {
                    categoriaAEliminar = c;
                    break;
                }
            }
            if (categoriaAEliminar != null) {
                DatosCompartidos.Categorias.Remove(categoriaAEliminar);
            }
            return RedirectToPage("IndexCategoria");
        }
    }
}
