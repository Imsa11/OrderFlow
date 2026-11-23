
using OrderFlow.API.DTOs;

namespace OrderFlow.API.Interfaces
{
    public interface IMesaService
    {
        Task<List<MesaAdministracionDTO>> ObtenerMesasAsync();

        Task<bool> RegistrarMesaAsync(CrearMesaDTO modelo);

        Task<bool> CambiarEstadoMesaAsync(int id);
    }
}
