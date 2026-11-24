
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerProductos(
            [FromQuery] string? busqueda,
            [FromQuery] int? categoriaId)
        {
            var productos = await _productoService
                .ObtenerProductosAsync(busqueda, categoriaId);

            return Ok(productos);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarProducto(
            [FromBody] CrearProductoDTO modelo)
        {
            bool resultado = await _productoService
                .RegistrarProductoAsync(modelo);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo registrar el producto. Verifica los datos y que la subcategoría esté activa."
                });
            }

            return Ok(new
            {
                mensaje = "Producto registrado correctamente."
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(
            int id,
            [FromBody] CrearProductoDTO modelo)
        {
            bool resultado = await _productoService
                .ActualizarProductoAsync(id, modelo);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo actualizar el producto. Verifica los datos y la subcategoría."
                });
            }

            return Ok(new
            {
                mensaje = "Producto actualizado correctamente."
            });
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstadoProducto(int id)
        {
            bool resultado = await _productoService
                .CambiarEstadoProductoAsync(id);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo cambiar el estado del producto."
                });
            }

            return Ok(new
            {
                mensaje = "Estado del producto actualizado correctamente."
            });
        }
    }
}
