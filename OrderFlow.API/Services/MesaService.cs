
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class MesaService : IMesaService
    {
        private readonly OrderFlowDbContext _context;

        public MesaService(OrderFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<MesaAdministracionDTO>> ObtenerMesasAsync()
        {
            return await _context.Mesas
                .OrderBy(m => m.Numero)
                .Select(m => new MesaAdministracionDTO
                {
                    Id = m.Id,
                    Numero = m.Numero,
                    Estado = m.Estado.ToString(),
                    Activa = m.Activa,
                    FechaCreacion = m.FechaCreacion
                })
                .ToListAsync();
        }

        public async Task<bool> RegistrarMesaAsync(CrearMesaDTO modelo)
        {
            bool existe = await _context.Mesas
                .AnyAsync(m => m.Numero == modelo.Numero);

            if (existe)
            {
                return false;
            }

            var mesa = new Mesa
            {
                Numero = modelo.Numero,
                Estado = EstadoMesa.Disponible,
                Activa = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Mesas.Add(mesa);

            await _context.SaveChangesAsync();

            return true;
        }


public async Task<bool> CambiarEstadoMesaAsync(int id)
{
    var mesa = await _context.Mesas
        .FirstOrDefaultAsync(m => m.Id == id);

    if (mesa == null)
    {
        return false;
    }

    // No permitir desactivar una mesa ocupada o reservada.
    if (mesa.Activa && mesa.Estado != EstadoMesa.Disponible)
    {
        return false;
    }

    mesa.Activa = !mesa.Activa;

    await _context.SaveChangesAsync();

    return true;
}

    }
}
