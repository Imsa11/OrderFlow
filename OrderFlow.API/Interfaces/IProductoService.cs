
using OrderFlow.API.DTOs;

namespace OrderFlow.API.Interfaces
{
    public interface IProductoService
    {
        Task<List<ProductoAdministracionDTO>> ObtenerProductosAsync(
            string? busqueda,
            int? categoriaId
        );

        Task<bool> RegistrarProductoAsync(CrearProductoDTO modelo);

        Task<bool> ActualizarProductoAsync(int id, CrearProductoDTO modelo);

        Task<bool> CambiarEstadoProductoAsync(int id);
    }
}
