
using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class SeguimientoEntityConfiguration
        : IEntityTypeConfiguration<Seguimiento>
    {
        public void Configure(EntityTypeBuilder<Seguimiento> builder)
        {
            // Configuración básica
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .ValueGeneratedOnAdd();

            // Propiedades
            builder.Property(s => s.Fecha)
                .IsRequired();

            builder.Property(s => s.MedioContacto)
                .IsRequired();

            builder.Property(s => s.Resultado)
                .IsRequired();

            builder.Property(s => s.Observaciones)
                .HasMaxLength(Seguimiento.ObservacionesMaxLength);

            // Relación con Suscripcion
            builder.HasOne(s => s.Suscripcion)
                .WithMany()
                .HasForeignKey(s => s.SuscripcionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con User
            builder.HasOne(s => s.Usuario)
                .WithMany()
                .HasForeignKey(s => s.UsuarioId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Índices para consultas frecuentes
            builder.HasIndex(s => s.SuscripcionId);

            builder.HasIndex(s => s.UsuarioId);
        }
    }
}
