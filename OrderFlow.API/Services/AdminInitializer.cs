
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class AdminInitializer
    {
        private readonly OrderFlowDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IConfiguration _configuration;

        public AdminInitializer(
            OrderFlowDbContext context,
            IPasswordService passwordService,
            IConfiguration configuration)
        {
            _context = context;
            _passwordService = passwordService;
            _configuration = configuration;
        }

        public async Task InicializarAsync()
        {
            var nombre = _configuration["Admin:Nombre"];
            var correo = _configuration["Admin:Correo"];
            var password = _configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Faltan las credenciales del administrador inicial."
                );
            }

            var existeAdministrador = await _context.Usuarios
                .AnyAsync(u => u.Rol == RolUsuario.Administrador);

            if (existeAdministrador)
            {
                return;
            }

            var existeCorreo = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo.Trim().ToLower());

            if (existeCorreo)
            {
                throw new InvalidOperationException(
                    "El correo configurado para el administrador ya está registrado con otro rol."
                );
            }

            var administrador = new Usuario
            {
                Nombre = nombre.Trim(),
                Apellido = "Sistema",
                Correo = correo.Trim().ToLower(),
                PasswordHash = _passwordService.HashPassword(password),
                Rol = RolUsuario.Administrador,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(administrador);

            await _context.SaveChangesAsync();
        }
    }
}
