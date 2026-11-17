
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registrar(
            RegistroUsuarioDTO dto)
        {
            try
            {
                var usuario = await _authService.RegistrarAsync(dto);

                return CreatedAtAction(
                    nameof(Registrar),
                    new { id = usuario.Id },
                    usuario
                );
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> IniciarSesion(
            LoginUsuarioDTO dto)
        {
            var usuario = await _authService.IniciarSesionAsync(dto);

            if (usuario == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos."
                });
            }

            return Ok(usuario);
        }
    }
}
