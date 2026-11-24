
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.API.DTOs
{
    public class CrearProductoDTO
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La subcategoría es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una subcategoría válida.")]
        public int CategoriaId { get; set; }
    }
}
