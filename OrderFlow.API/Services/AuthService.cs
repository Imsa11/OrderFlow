
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly OrderFlowDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;

        public AuthService(
            OrderFlowDbContext context,
            IPasswordService passwordService,
            IJwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<UsuarioRespuestaDTO> RegistrarAsync(
            RegistroUsuarioDTO dto)
        {
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo);

            if (correoExiste)
            {
                throw new InvalidOperationException(
                    "El correo electrónico ya está registrado.");
            }

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Apellido = dto.Apellido.Trim(),
                Correo = correo,
                PasswordHash = _passwordService.HashPassword(dto.Password),
                Rol = RolUsuario.Mesero,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            return ConvertirARespuesta(usuario);
        }

        public async Task<AuthRespuestaDTO?> IniciarSesionAsync(
            LoginUsuarioDTO dto)
        {
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null || !usuario.Activo)
            {
                return null;
            }

            var passwordValida = _passwordService.VerifyPassword(
                usuario.PasswordHash,
                dto.Password
            );

            if (!passwordValida)
            {
                return null;
            }

            var token = _jwtService.GenerarToken(usuario);

            return new AuthRespuestaDTO
            {
                Token = token,
                Usuario = ConvertirARespuesta(usuario)
            };
        }

        private static UsuarioRespuestaDTO ConvertirARespuesta(
            Usuario usuario)
        {
            return new UsuarioRespuestaDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Rol = usuario.Rol.ToString(),
                Activo = usuario.Activo,
                FechaCreacion = usuario.FechaCreacion
            };
        }
    }
}
