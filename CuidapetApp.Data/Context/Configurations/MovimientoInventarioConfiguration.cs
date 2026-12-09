using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Context.Configurations
{
    public class MovimientoInventarioConfiguration : IEntityTypeConfiguration<MovimientoInventario>
    {
        public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Motivo)
                .HasMaxLength(250);

            builder.Property(m => m.PedidoReferencia)
                .HasMaxLength(50);

            builder.HasIndex(m => new { m.ClinicaId, m.ProductoInventarioId, m.Fecha });

            builder.HasOne(m => m.ProductoInventario)
                .WithMany(p => p.Movimientos)
                .HasForeignKey(m => m.ProductoInventarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}