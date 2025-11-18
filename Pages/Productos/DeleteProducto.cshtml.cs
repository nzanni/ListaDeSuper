using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Productos
{
    public class DeleteProductoModel : PageModel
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
            Producto productoAEliminar = null;

            foreach (var p in DatosCompartidos.Productos)
            {
                if (p.Id == Producto.Id)
                {
                    productoAEliminar = p;
                    break;
                }
            }
            if (productoAEliminar != null)
            {
                DatosCompartidos.Productos.Remove(productoAEliminar);
            }
            return RedirectToPage("IndexProducto");
        }
    }
}
