
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Web.Models
{
    public class CrearMeseroViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El PIN es obligatorio.")]
        [RegularExpression(@"^\d{6}$",
            ErrorMessage = "El PIN debe contener exactamente 6 dígitos.")]
        public string Pin { get; set; } = string.Empty;
    }
}
