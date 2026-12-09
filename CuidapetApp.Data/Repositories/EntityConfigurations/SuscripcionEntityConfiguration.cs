using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class SuscripcionEntityConfiguration : IEntityTypeConfiguration<Suscripcion>
    {
        public void Configure(EntityTypeBuilder<Suscripcion> builder)
        {
            #region Configuracion basica
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(s => s.Tratamiento).IsRequired().HasMaxLength(Suscripcion.TratamientoMaxLength);
            builder.Property(s => s.FechaInicio).IsRequired();
            builder.Property(s => s.Estado).IsRequired();
            builder.Ignore(s => s.Activa);
            builder.Property(s => s.CreatedAt).IsRequired();
            builder.Property(s => s.Producto).IsRequired().HasMaxLength(Suscripcion.ProductoMaxLength);
            builder.Property(s => s.Dosis).IsRequired().HasMaxLength(Suscripcion.DosisMaxLength);
            builder.Property(s => s.Precio).IsRequired().HasPrecision(12, 2);
            builder.Property(s => s.FrecuenciaDias).IsRequired();
            builder.Property(s => s.FechaReposicion).IsRequired();
            builder.Property(s => s.RenovacionPendiente).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(s => s.Mascota)
                   .WithMany(m => m.Suscripciones)
                   .HasForeignKey(s => s.MascotaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Receta)
                   .WithOne(r => r.Suscripcion)
                   .HasForeignKey<Suscripcion>(s => s.RecetaId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
