using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class RecetaEntityConfiguration : IEntityTypeConfiguration<Receta>
    {
        public void Configure(EntityTypeBuilder<Receta> builder)
        {
            #region Configuracion basica
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(r => r.Tratamiento).IsRequired().HasMaxLength(Receta.TratamientoMaxLength);
            builder.Property(r => r.Producto).IsRequired().HasMaxLength(Receta.ProductoMaxLength);
            builder.Property(r => r.DosisCantidad).IsRequired().HasPrecision(10, 2);
            builder.Property(r => r.Unidad).IsRequired().HasMaxLength(Receta.UnidadMaxLength);
            builder.Property(r => r.FrecuenciaHoras).IsRequired();
            builder.Property(r => r.CantidadPorEntrega).IsRequired().HasPrecision(10, 2);
            builder.Property(r => r.DuracionDias).IsRequired();
            builder.Property(r => r.FechaInicio).IsRequired();
            builder.Property(r => r.DiasPorEntrega).IsRequired();
            builder.Property(r => r.PrimeraReposicion).IsRequired();
            builder.Property(r => r.PrecioPorEntrega).IsRequired().HasPrecision(12, 2);
            builder.Property(r => r.Indicaciones).HasMaxLength(Receta.IndicacionesMaxLength);
            builder.Property(r => r.CreatedAt).IsRequired();
            builder.Property(r => r.CreatedByUserId).IsRequired();
            builder.Ignore(r => r.FechaFin);
            #endregion

            #region Relaciones
            builder.HasOne(r => r.Mascota)
                   .WithMany()
                   .HasForeignKey(r => r.MascotaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Veterinario)
                   .WithMany()
                   .HasForeignKey(r => r.VeterinarioId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
