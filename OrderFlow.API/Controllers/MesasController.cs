
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MesasController : ControllerBase
    {
        private readonly IMesaService _mesaService;

        public MesasController(IMesaService mesaService)
        {
            _mesaService = mesaService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ObtenerMesas()
        {
            var mesas = await _mesaService.ObtenerMesasAsync();

            return Ok(mesas);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RegistrarMesa(
            [FromBody] CrearMesaDTO modelo)
        {
            bool registrada = await _mesaService.RegistrarMesaAsync(modelo);

            if (!registrada)
            {
                return Conflict(new
                {
                    mensaje = "Ya existe una mesa con ese número."
                });
            }

            return Ok(new
            {
                mensaje = "Mesa registrada correctamente."
            });
        }


[HttpPut("{id}/estado")]
[Authorize(Roles = "Administrador")]
public async Task<IActionResult> CambiarEstadoMesa(int id)
{
    bool actualizado = await _mesaService.CambiarEstadoMesaAsync(id);

    if (!actualizado)
    {
        return BadRequest(new
        {
            mensaje = "No fue posible cambiar el estado de la mesa. Verifica que exista y que esté disponible."
        });
    }

    return Ok(new
    {
        mensaje = "Estado de la mesa actualizado correctamente."
    });
}


    }
}
