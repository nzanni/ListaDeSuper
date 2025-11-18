using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Productos
{
    public class EditProductoModel : PageModel
    {

        [BindProperty]
        public Producto Producto { get; set; }
        public void OnGet(int id)
        {
            foreach (var p in DatosCompartidos.Productos)
            {
                if (p.Id == id)
                {
                    Producto = p;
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

            foreach (var p in DatosCompartidos.Productos)
            {
                if (p.Id == Producto.Id)
                {
                    p.MarcaNombre = Producto.MarcaNombre;
                    p.Tipo = Producto.Tipo;
                    p.Precio = Producto.Precio;
                    p.Cantidad = Producto.Cantidad;
                    break;
                }
            }
            return RedirectToPage("IndexProducto");
        }
    }
}
   
