using ListaDeSuper.Data;
using ListaDeSuper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography.X509Certificates;

namespace ListaDeSuper.Pages.Categorias
{
    public class IndexCategoriaModel : PageModel
    {
        public List<Categoria> Categoria { get; set; }

        public void OnGet()
        {
            Categoria = DatosCompartidos.Categorias;

        }
    }
}
