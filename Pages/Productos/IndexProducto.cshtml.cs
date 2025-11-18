using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaDeSuper.Pages.Productos
{
    public class IndexProductoModel : PageModel
    {
        public List<Producto> Producto { get; set; } = new();

        public void OnGet()
        {
            Producto = DatosCompartidos.Productos;

        }
    }
    }
