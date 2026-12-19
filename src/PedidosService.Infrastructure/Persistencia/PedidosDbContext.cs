using Microsoft.EntityFrameworkCore;
using PedidosService.Domain.Entities;

namespace PedidosService.Infrastructure.Persistencia
{
    public class PedidosDbContext:DbContext
    {
        public PedidosDbContext(DbContextOptions<PedidosDbContext> options): base(options){}

        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var pedido = modelBuilder.Entity<Pedido>();

            pedido.ToTable("Pedidos", tabla =>
                tabla.HasCheckConstraint("CK_Pedidos_TotalPositivo", "[Total] > 0"));

            pedido.HasKey(p => p.Id);
            pedido.Property(p => p.Eliminado).HasDefaultValue(false);
            pedido.HasQueryFilter(p => !p.Eliminado);
            pedido.Property(p => p.NumeroPedido).HasMaxLength(50).IsRequired();
            pedido.HasIndex(p => p.NumeroPedido).IsUnique();

            pedido.Property(p => p.Cliente).HasMaxLength(150).IsRequired();
            pedido.Property(p => p.Fecha).HasColumnType("date");
            pedido.Property(p => p.Total).HasPrecision(10, 2);
            pedido.Property(p => p.Estado).HasMaxLength(50).IsRequired();

            var usuario = modelBuilder.Entity<Usuario>();

            usuario.ToTable("Usuarios");
            usuario.HasKey(u => u.Id);
            usuario.Property(u => u.Email).HasMaxLength(254).IsRequired();
            usuario.HasIndex(u => u.Email).IsUnique();
            usuario.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
        }
    }
}
