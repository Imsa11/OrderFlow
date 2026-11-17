
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet("perfil")]
        public IActionResult ObtenerPerfil()
        {
            var id = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            var correo = User.FindFirstValue(
                ClaimTypes.Email
            );

            var rol = User.FindFirstValue(
                ClaimTypes.Role
            );

            return Ok(new
            {
                id,
                correo,
                rol,
                mensaje = "Autenticación correcta."
            });
        }

        [HttpGet("administracion")]
        [Authorize(Roles = "Administrador")]
        public IActionResult AccesoAdministracion()
        {
            return Ok(new
            {
                mensaje = "Acceso autorizado para Administradores."
            });
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<List<UsuarioAdministracionDTO>>> ObtenerUsuarios()
        {
            var usuarios = await _usuarioService.ObtenerUsuariosAsync();

            return Ok(usuarios);
        }
        [HttpPost("meseros")]
[Authorize(Roles = "Administrador")]
public async Task<IActionResult> RegistrarMesero(
    [FromBody] CrearMeseroDTO modelo)
{
    var registrado = await _usuarioService.RegistrarMeseroAsync(modelo);

    if (!registrado)
    {
        return Conflict(new
        {
            mensaje = "Ese PIN ya está asignado a otro mesero."
        });
    }

    return Ok(new
    {
        mensaje = "Mesero registrado correctamente."
    });
}

[HttpPut("{id}/estado")]
[Authorize(Roles = "Administrador")]
public async Task<IActionResult> CambiarEstadoUsuario(int id)
{
    var actualizado = await _usuarioService.CambiarEstadoUsuarioAsync(id);

    if (!actualizado)
    {
        return NotFound(new
        {
            mensaje = "Usuario no encontrado."
        });
    }

    return Ok(new
    {
        mensaje = "Estado del usuario actualizado correctamente."
    });
}

    }
}
