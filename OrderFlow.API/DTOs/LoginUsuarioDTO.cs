
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.API.DTOs
{
    public class LoginUsuarioDTO
    {
        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
