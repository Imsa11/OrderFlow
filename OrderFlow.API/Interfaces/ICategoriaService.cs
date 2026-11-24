
using OrderFlow.API.DTOs;

namespace OrderFlow.API.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaAdministracionDTO>> ObtenerCategoriasAsync();

        Task<bool> RegistrarCategoriaAsync(CrearCategoriaDTO modelo);

        Task<bool> ActualizarCategoriaAsync(int id, CrearCategoriaDTO modelo);

        Task<bool> CambiarEstadoCategoriaAsync(int id);
    }
}
