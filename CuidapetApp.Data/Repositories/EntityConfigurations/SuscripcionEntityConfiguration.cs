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
            builder.Property(s => s.Activa).IsRequired();
            builder.Property(s => s.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(s => s.Mascota)
                   .WithMany(m => m.Suscripciones)
                   .HasForeignKey(s => s.MascotaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
