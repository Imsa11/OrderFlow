
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.API.DTOs
{
    public class CrearCategoriaDTO
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        public int? CategoriaPadreId { get; set; }
    }
}
