using OrderFlow.API.DTOs;

namespace OrderFlow.API.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioAdministracionDTO>> ObtenerUsuariosAsync();

        Task<bool> RegistrarMeseroAsync(CrearMeseroDTO modelo);
    }
}