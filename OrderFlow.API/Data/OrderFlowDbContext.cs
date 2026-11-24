
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Models;

namespace OrderFlow.API.Data
{
    public class OrderFlowDbContext : DbContext
    {
        public OrderFlowDbContext(DbContextOptions<OrderFlowDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Mesa> Mesas { get; set; }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Usuario>()
        .HasIndex(u => u.Correo)
        .IsUnique();

modelBuilder.Entity<Mesa>()
    .HasIndex(m => m.Numero)
    .IsUnique();

    modelBuilder.Entity<Categoria>()
    .HasOne(c => c.CategoriaPadre)
    .WithMany(c => c.Subcategorias)
    .HasForeignKey(c => c.CategoriaPadreId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Producto>()
    .HasOne(p => p.Categoria)
    .WithMany()
    .HasForeignKey(p => p.CategoriaId)
    .OnDelete(DeleteBehavior.Restrict);
  
}
    }
}
