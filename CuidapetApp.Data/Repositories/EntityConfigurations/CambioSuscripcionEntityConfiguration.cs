using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class CambioSuscripcionEntityConfiguration : IEntityTypeConfiguration<CambioSuscripcion>
    {
        public void Configure(EntityTypeBuilder<CambioSuscripcion> builder)
        {
            #region Configuracion basica
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(c => c.Accion).IsRequired();
            builder.Property(c => c.Fecha).IsRequired();
            builder.Property(c => c.Motivo).HasMaxLength(CambioSuscripcion.MotivoMaxLength);
            #endregion

            #region Relaciones
            builder.HasOne(c => c.Suscripcion)
                   .WithMany(s => s.Cambios)
                   .HasForeignKey(c => c.SuscripcionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Usuario)
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
