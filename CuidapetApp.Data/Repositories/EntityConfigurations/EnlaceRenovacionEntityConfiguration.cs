using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class EnlaceRenovacionEntityConfiguration : IEntityTypeConfiguration<EnlaceRenovacion>
    {
        public void Configure(EntityTypeBuilder<EnlaceRenovacion> builder)
        {
            #region Configuracion basica
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.HasIndex(e => e.Token).IsUnique();
            #endregion

            #region Propiedades
            builder.Property(e => e.Token).IsRequired().HasMaxLength(EnlaceRenovacion.TokenMaxLength);
            builder.Property(e => e.FechaReposicion).IsRequired();
            builder.Property(e => e.CreatedAt).IsRequired();
            builder.Ignore(e => e.Usado);
            #endregion

            #region Relaciones
            builder.HasOne(e => e.Suscripcion)
                   .WithMany(s => s.Enlaces)
                   .HasForeignKey(e => e.SuscripcionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
