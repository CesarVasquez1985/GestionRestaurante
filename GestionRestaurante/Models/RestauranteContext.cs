using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Models
{
    public class RestauranteContext : DbContext
    {
        public RestauranteContext(DbContextOptions<RestauranteContext> options) : base(options) { }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<OrdenMenu> OrdenesMenus { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Menu>().HasData(
                new Menu { MenuId = 1, Nombre = "Pizza Margarita", Descripcion = "Pizza con salsa de tomate, mozzarella y albahaca", Precio = 8.99m, Disponible = true },
                new Menu { MenuId = 2, Nombre = "Hamburguesa Clásica", Descripcion = "Carne de res, lechuga, tomate, queso y pan artesanal", Precio = 7.50m, Disponible = true },
                new Menu { MenuId = 3, Nombre = "Ensalada César", Descripcion = "Lechuga romana, pollo, crutones y aderezo César", Precio = 6.00m, Disponible = true }
            );

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { ClienteId = 1, Nombre = "Juan", Apellido = "Pérez", Email = "juan.perez@email.com", Telefono = "123456789" },
                new Cliente { ClienteId = 2, Nombre = "Ana", Apellido = "García", Email = "ana.garcia@email.com", Telefono = "987654321" }
            );
        }
    }
}
