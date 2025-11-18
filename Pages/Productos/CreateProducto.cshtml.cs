using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Productos
{
    public class CreateProductosModel : PageModel
    {
        public void OnGet()
        {
        }

        [BindProperty]
        public Producto Producto { get; set; }


        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Producto.Id = DatosCompartidos.ObtenerNuevoId();

            DatosCompartidos.Productos.Add(Producto);
            return RedirectToPage("IndexProducto");
        }
    }
}
