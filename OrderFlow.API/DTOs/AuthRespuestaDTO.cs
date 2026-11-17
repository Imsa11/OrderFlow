
namespace OrderFlow.API.DTOs
{
    public class AuthRespuestaDTO
    {
        public string Token { get; set; } = string.Empty;

        public UsuarioRespuestaDTO Usuario { get; set; } = new();
    }
}
