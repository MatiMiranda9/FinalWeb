using AppPruebaWeb1.Models;
using AppPruebaWeb1.Models.ViewModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppPruebaWeb1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Articulo> Articulo { get; set; }
        public DbSet<Venta> Venta { get; set; }
        public DbSet<Proveedor> Proveedor { get; set; }
        public DbSet<DetalleVenta> DetalleVenta { get; set; }

        public DbSet<VentaSPVM> VentasSP { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VentaSPVM>().HasNoKey().ToView(null);
        }
    }
}
