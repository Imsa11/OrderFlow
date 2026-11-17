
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Usuario>()
        .HasIndex(u => u.Correo)
        .IsUnique();

  
}
    }
}
