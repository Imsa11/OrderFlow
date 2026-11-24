
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var categorias = await _categoriaService.ObtenerCategoriasAsync();

            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarCategoria(
            [FromBody] CrearCategoriaDTO modelo)
        {
            bool resultado = await _categoriaService
                .RegistrarCategoriaAsync(modelo);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo registrar la categoría. Verifica que los datos sean correctos y que no exista otra categoría con el mismo nombre."
                });
            }

            return Ok(new
            {
                mensaje = "Categoría registrada correctamente."
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCategoria(
            int id,
            [FromBody] CrearCategoriaDTO modelo)
        {
            bool resultado = await _categoriaService
                .ActualizarCategoriaAsync(id, modelo);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo actualizar la categoría. Verifica los datos y las restricciones."
                });
            }

            return Ok(new
            {
                mensaje = "Categoría actualizada correctamente."
            });
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstadoCategoria(int id)
        {
            bool resultado = await _categoriaService
                .CambiarEstadoCategoriaAsync(id);

            if (!resultado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo cambiar el estado de la categoría. Verifica que no tenga elementos activos asociados."
                });
            }

            return Ok(new
            {
                mensaje = "Estado de la categoría actualizado correctamente."
            });
        }
    }
}