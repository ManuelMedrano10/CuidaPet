using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class PedidoEntityConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            #region Configuracion basica
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedOnAdd();
            builder.HasIndex(p => p.Numero).IsUnique();
            #endregion

            #region Propiedades
            builder.Property(p => p.Numero).IsRequired().HasMaxLength(Pedido.NumeroMaxLength);
            builder.Property(p => p.MascotaNombre).IsRequired().HasMaxLength(Mascota.NombreMaxLength);
            builder.Property(p => p.TutorNombre).IsRequired().HasMaxLength(Tutor.NombreMaxLength);
            builder.Property(p => p.Producto).IsRequired().HasMaxLength(Suscripcion.ProductoMaxLength);
            builder.Property(p => p.Dosis).IsRequired().HasMaxLength(Suscripcion.DosisMaxLength);
            builder.Property(p => p.Precio).IsRequired().HasPrecision(12, 2);
            builder.Property(p => p.TipoEntrega).IsRequired();
            builder.Property(p => p.DireccionEntrega).HasMaxLength(Pedido.DireccionMaxLength);
            builder.Property(p => p.FechaEntrega).IsRequired();
            builder.Property(p => p.Estado).IsRequired();
            builder.Property(p => p.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(p => p.Clinica)
                   .WithMany()
                   .HasForeignKey(p => p.ClinicaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Suscripcion)
                   .WithMany()
                   .HasForeignKey(p => p.SuscripcionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.EnlaceRenovacion)
                   .WithMany()
                   .HasForeignKey(p => p.EnlaceRenovacionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
