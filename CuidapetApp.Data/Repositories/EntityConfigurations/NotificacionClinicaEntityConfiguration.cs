using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class NotificacionClinicaEntityConfiguration : IEntityTypeConfiguration<NotificacionClinica>
    {
        public void Configure(EntityTypeBuilder<NotificacionClinica> builder)
        {
            #region Configuracion basica
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(n => n.Tipo).IsRequired();
            builder.Property(n => n.Mensaje).IsRequired().HasMaxLength(NotificacionClinica.MensajeMaxLength);
            builder.Property(n => n.Leida).IsRequired();
            builder.Property(n => n.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(n => n.Clinica)
                   .WithMany()
                   .HasForeignKey(n => n.ClinicaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Suscripcion)
                   .WithMany()
                   .HasForeignKey(n => n.SuscripcionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Pedido)
                   .WithMany()
                   .HasForeignKey(n => n.PedidoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
