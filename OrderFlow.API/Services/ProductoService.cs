
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.DTOs;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class ProductoService : IProductoService
    {
        private readonly OrderFlowDbContext _context;

        public ProductoService(OrderFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductoAdministracionDTO>> ObtenerProductosAsync(
            string? busqueda,
            int? categoriaId)
        {
            var consulta = _context.Productos
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                string termino = busqueda.Trim().ToLower();

                consulta = consulta.Where(p =>
                    p.Nombre.ToLower().Contains(termino));
            }

            if (categoriaId.HasValue)
            {
                consulta = consulta.Where(p =>
                    p.CategoriaId == categoriaId.Value ||
                    p.Categoria.CategoriaPadreId == categoriaId.Value);
            }

            return await consulta
                .OrderBy(p => p.Nombre)
                .Select(p => new ProductoAdministracionDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    CategoriaId = p.CategoriaId,
                    CategoriaNombre = p.Categoria.Nombre,
                    CategoriaPadreNombre = p.Categoria.CategoriaPadre!.Nombre,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion
                })
                .ToListAsync();
        }

        public async Task<bool> RegistrarProductoAsync(CrearProductoDTO modelo)
        {
            string nombre = modelo.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || modelo.Precio <= 0)
            {
                return false;
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == modelo.CategoriaId);

            if (categoria == null ||
                !categoria.Activa ||
                categoria.CategoriaPadreId == null)
            {
                return false;
            }

            bool padreActivo = await _context.Categorias
                .AnyAsync(c =>
                    c.Id == categoria.CategoriaPadreId &&
                    c.Activa);

            if (!padreActivo)
            {
                return false;
            }

            var producto = new Producto
            {
                Nombre = nombre,
                Descripcion = modelo.Descripcion?.Trim(),
                Precio = modelo.Precio,
                CategoriaId = modelo.CategoriaId,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Productos.Add(producto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarProductoAsync(
            int id,
            CrearProductoDTO modelo)
        {
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
            {
                return false;
            }

            string nombre = modelo.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || modelo.Precio <= 0)
            {
                return false;
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == modelo.CategoriaId);

            if (categoria == null ||
                !categoria.Activa ||
                categoria.CategoriaPadreId == null)
            {
                return false;
            }

            bool padreActivo = await _context.Categorias
                .AnyAsync(c =>
                    c.Id == categoria.CategoriaPadreId &&
                    c.Activa);

            if (!padreActivo)
            {
                return false;
            }

            producto.Nombre = nombre;
            producto.Descripcion = modelo.Descripcion?.Trim();
            producto.Precio = modelo.Precio;
            producto.CategoriaId = modelo.CategoriaId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CambiarEstadoProductoAsync(int id)
{
    var producto = await _context.Productos
        .FirstOrDefaultAsync(p => p.Id == id);

    if (producto == null)
    {
        return false;
    }

    if (!producto.Activo)
    {
        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(c => c.Id == producto.CategoriaId);

        if (categoria == null ||
            !categoria.Activa ||
            categoria.CategoriaPadreId == null)
        {
            return false;
        }

        bool padreActivo = await _context.Categorias
            .AnyAsync(c =>
                c.Id == categoria.CategoriaPadreId &&
                c.Activa);

        if (!padreActivo)
        {
            return false;
        }
    }

    producto.Activo = !producto.Activo;

    await _context.SaveChangesAsync();

    return true;
}
    }
}