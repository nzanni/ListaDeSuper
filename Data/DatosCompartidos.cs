using ListaDeSuper.Models;

namespace ListaDeSuper.Data
{
    public class DatosCompartidos
    {
        public static List<Categoria> Categorias { get; set; } = new();

        public static List<Producto> Productos { get; set; } = new();


        private static int ultimoId = 0;
        public static int ObtenerNuevoId()
        {
            ultimoId++;
            return ultimoId;
        }
    }
}
