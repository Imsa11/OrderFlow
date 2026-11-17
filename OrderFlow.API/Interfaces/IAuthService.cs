
using OrderFlow.API.DTOs;

namespace OrderFlow.API.Interfaces
{
    public interface IAuthService
    {
        Task<UsuarioRespuestaDTO> RegistrarAsync(RegistroUsuarioDTO dto);

        Task<AuthRespuestaDTO?> IniciarSesionAsync(LoginUsuarioDTO dto);
    }
}
