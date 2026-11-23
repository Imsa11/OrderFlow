
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Web.Models
{
    public class CrearMesaViewModel
    {
        [Required(ErrorMessage = "El número de mesa es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El número de mesa debe ser mayor que cero.")]
        public int Numero { get; set; }
    }
}
