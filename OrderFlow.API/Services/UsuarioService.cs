
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly OrderFlowDbContext _context;
        private readonly IPasswordService _passwordService;

        public UsuarioService(
            OrderFlowDbContext context,
            IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<List<UsuarioAdministracionDTO>> ObtenerUsuariosAsync()
        {
            return await _context.Usuarios
                .OrderBy(u => u.Nombre)
                .Select(u => new UsuarioAdministracionDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Correo = u.Correo,
                    Rol = u.Rol.ToString(),
                    Activo = u.Activo,
                    FechaCreacion = u.FechaCreacion
                })
                .ToListAsync();
        }

        public async Task<bool> RegistrarMeseroAsync(CrearMeseroDTO modelo)
        {
            var usuarios = await _context.Usuarios
                .Where(u => u.Rol == RolUsuario.Mesero && u.Activo)
                .ToListAsync();

            foreach (var usuario in usuarios)
            {
                if (_passwordService.VerifyPassword(
                    usuario.PasswordHash,
                    modelo.Pin))
                {
                    return false;
                }
            }

            var nuevoMesero = new Usuario
            {
                Nombre = modelo.Nombre.Trim(),
                Apellido = null,
                Correo = null,
                PasswordHash = _passwordService.HashPassword(modelo.Pin),
                Rol = RolUsuario.Mesero,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(nuevoMesero);

            await _context.SaveChangesAsync();

            return true;
        }

            public async Task<bool> CambiarEstadoUsuarioAsync(int id)
            {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
            return false;
            }

            usuario.Activo = !usuario.Activo;

            await _context.SaveChangesAsync();

            return true;
        }
    }   
}
