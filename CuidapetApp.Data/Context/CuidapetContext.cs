using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Context
{
    public class CuidapetContext : DbContext
    {
        public CuidapetContext(DbContextOptions<CuidapetContext> options)
            : base(options)
        {
        }

        public DbSet<Clinica> Clinicas => Set<Clinica>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Tutor> Tutores => Set<Tutor>();
        public DbSet<Mascota> Mascotas => Set<Mascota>();
        public DbSet<Suscripcion> Suscripciones => Set<Suscripcion>();
        public DbSet<ProductoInventario> ProductosInventario => Set<ProductoInventario>();
        public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CuidapetContext).Assembly);
        }
    }
}
