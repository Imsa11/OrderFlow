
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly OrderFlowDbContext _context;

        public CategoriaService(OrderFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaAdministracionDTO>> ObtenerCategoriasAsync()
        {
            return await _context.Categorias
                .OrderBy(c => c.CategoriaPadreId)
                .ThenBy(c => c.Nombre)
                .Select(c => new CategoriaAdministracionDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    CategoriaPadreId = c.CategoriaPadreId,
                    CategoriaPadreNombre = c.CategoriaPadre != null
                        ? c.CategoriaPadre.Nombre
                        : null,
                    Activa = c.Activa,
                    FechaCreacion = c.FechaCreacion
                })
                .ToListAsync();
        }

        public async Task<bool> RegistrarCategoriaAsync(CrearCategoriaDTO modelo)
        {
            string nombre = modelo.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            if (modelo.CategoriaPadreId.HasValue)
            {
                var padre = await _context.Categorias
                    .FirstOrDefaultAsync(c =>
                        c.Id == modelo.CategoriaPadreId.Value);

                if (padre == null ||
                    !padre.Activa ||
                    padre.CategoriaPadreId != null)
                {
                    return false;
                }
            }

            bool existe = await _context.Categorias
                .AnyAsync(c =>
                    c.CategoriaPadreId == modelo.CategoriaPadreId &&
                    c.Nombre.ToLower() == nombre.ToLower());

            if (existe)
            {
                return false;
            }

            var categoria = new Categoria
            {
                Nombre = nombre,
                CategoriaPadreId = modelo.CategoriaPadreId,
                Activa = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Categorias.Add(categoria);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarCategoriaAsync(
            int id,
            CrearCategoriaDTO modelo)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return false;
            }

            string nombre = modelo.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            if (modelo.CategoriaPadreId == id)
            {
                return false;
            }

            if (modelo.CategoriaPadreId.HasValue)
            {
                var padre = await _context.Categorias
                    .FirstOrDefaultAsync(c =>
                        c.Id == modelo.CategoriaPadreId.Value);

                if (padre == null ||
                    !padre.Activa ||
                    padre.CategoriaPadreId != null)
                {
                    return false;
                }

                bool tieneSubcategorias = await _context.Categorias
                    .AnyAsync(c => c.CategoriaPadreId == id);

                if (tieneSubcategorias)
                {
                    return false;
                }
            }
            else
            {
                bool tieneProductos = await _context.Productos
                    .AnyAsync(p => p.CategoriaId == id);

                if (tieneProductos)
                {
                    return false;
                }
            }

            bool existe = await _context.Categorias
                .AnyAsync(c =>
                    c.Id != id &&
                    c.CategoriaPadreId == modelo.CategoriaPadreId &&
                    c.Nombre.ToLower() == nombre.ToLower());

            if (existe)
            {
                return false;
            }

            categoria.Nombre = nombre;
            categoria.CategoriaPadreId = modelo.CategoriaPadreId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CambiarEstadoCategoriaAsync(int id)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return false;
            }

            if (!categoria.Activa)
            {
                if (categoria.CategoriaPadreId.HasValue)
                {
                    bool padreActivo = await _context.Categorias
                        .AnyAsync(c =>
                            c.Id == categoria.CategoriaPadreId &&
                            c.Activa);

                    if (!padreActivo)
                    {
                        return false;
                    }
                }
            }
            else
            {
                if (categoria.CategoriaPadreId == null)
                {
                    bool tieneSubcategoriasActivas = await _context.Categorias
                        .AnyAsync(c =>
                            c.CategoriaPadreId == id &&
                            c.Activa);

                    if (tieneSubcategoriasActivas)
                    {
                        return false;
                    }
                }
                else
                {
                    bool tieneProductosActivos = await _context.Productos
                        .AnyAsync(p =>
                            p.CategoriaId == id &&
                            p.Activo);

                    if (tieneProductosActivos)
                    {
                        return false;
                    }
                }
            }

            categoria.Activa = !categoria.Activa;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
