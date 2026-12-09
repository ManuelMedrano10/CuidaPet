using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Context.Configurations
{
    public class ProductoInventarioConfiguration : IEntityTypeConfiguration<ProductoInventario>
    {
        public void Configure(EntityTypeBuilder<ProductoInventario> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Presentacion)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Precio)
                .HasPrecision(18, 2);

            builder.Ignore(p => p.TieneStockBajo);

            builder.HasIndex(p => new { p.ClinicaId, p.Nombre, p.Presentacion })
                .IsUnique();

            builder.HasOne(p => p.Clinica)
                .WithMany()
                .HasForeignKey(p => p.ClinicaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}