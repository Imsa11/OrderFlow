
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
    }
}
