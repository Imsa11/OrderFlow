
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Web.Models
{
    public class CrearCategoriaViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        public int? CategoriaPadreId { get; set; }
    }
}
