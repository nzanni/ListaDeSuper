using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Categorias
{
    public class EditCategoriasModel : PageModel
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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (var c in DatosCompartidos.Categorias)
            {
                if (c.Id == Categoria.Id)
                {
                    c.CategoriaNombre = Categoria.CategoriaNombre;
                    break;
                }
            }
            return RedirectToPage("IndexCategoria");
        }
            }
        }
   
