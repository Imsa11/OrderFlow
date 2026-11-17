
namespace OrderFlow.Web.Models
{
    public class AuthApiResponse
    {
        public string Token { get; set; } = string.Empty;

        public UsuarioApiResponse Usuario { get; set; } = new();
    }

    public class UsuarioApiResponse
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
