using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class MascotaEntityConfiguration : IEntityTypeConfiguration<Mascota>
    {
        public void Configure(EntityTypeBuilder<Mascota> builder)
        {
            #region Configuracion basica
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(m => m.Nombre).IsRequired().HasMaxLength(Mascota.NombreMaxLength);
            builder.Property(m => m.Especie).IsRequired().HasConversion<int>();
            builder.Property(m => m.Raza).HasMaxLength(Mascota.RazaMaxLength);
            builder.Property(m => m.PesoKg).HasPrecision(6, 2);
            builder.Property(m => m.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            // Una mascota pertenece a un solo tutor y no puede existir sin él (FK obligatoria).
            builder.HasOne(m => m.Tutor)
                   .WithMany(t => t.Mascotas)
                   .HasForeignKey(m => m.TutorId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
