using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class PagoEntityConfiguration : IEntityTypeConfiguration<Pago>
    {
        public void Configure(EntityTypeBuilder<Pago> builder)
        {
            #region Configuracion basica
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(p => p.Monto).IsRequired().HasPrecision(12, 2);
            builder.Property(p => p.Aprobado).IsRequired();
            builder.Property(p => p.Referencia).IsRequired().HasMaxLength(Pago.ReferenciaMaxLength);
            builder.Property(p => p.CodigoAutorizacion).HasMaxLength(Pago.CodigoAutorizacionMaxLength);
            builder.Property(p => p.MensajeRechazo).HasMaxLength(Pago.MensajeMaxLength);
            builder.Property(p => p.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(p => p.Pedido)
                   .WithMany(p => p.Pagos)
                   .HasForeignKey(p => p.PedidoId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
