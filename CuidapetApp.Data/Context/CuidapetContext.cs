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

        //HU-001: Renovación de tratamiento continuo desde WhatsApp
        public DbSet<EnlaceRenovacion> EnlacesRenovacion => Set<EnlaceRenovacion>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<RecordatorioEnviado> RecordatoriosEnviados => Set<RecordatorioEnviado>();
        public DbSet<NotificacionClinica> NotificacionesClinica => Set<NotificacionClinica>();
        public DbSet<MensajeWhatsApp> MensajesWhatsApp => Set<MensajeWhatsApp>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CuidapetContext).Assembly);
        }
    }
}
