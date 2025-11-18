using System.ComponentModel.DataAnnotations;

namespace ListaDeSuper.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "La categoria no puede estar vacia")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "La categoria debe tener entre 2 y 30 caracteres")]
        public string CategoriaNombre { get; set; }

    }
}
