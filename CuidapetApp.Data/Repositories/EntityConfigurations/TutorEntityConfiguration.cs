using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class TutorEntityConfiguration : IEntityTypeConfiguration<Tutor>
    {
        public void Configure(EntityTypeBuilder<Tutor> builder)
        {
            #region Configuracion basica
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedOnAdd();

            // Regla de negocio: el WhatsApp es único por clínica (otra clínica sí puede tener el mismo número).
            // InMemory no aplica índices únicos, por eso TutorService también valida esta regla.
            builder.HasIndex(t => new { t.ClinicaId, t.TelefonoWhatsApp }).IsUnique();
            #endregion

            #region Propiedades
            builder.Property(t => t.Nombre).IsRequired().HasMaxLength(Tutor.NombreMaxLength);
            builder.Property(t => t.TelefonoWhatsApp).IsRequired().HasMaxLength(Tutor.TelefonoMaxLength);
            builder.Property(t => t.Email).HasMaxLength(Tutor.EmailMaxLength);
            builder.Property(t => t.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(t => t.Clinica)
                   .WithMany(c => c.Tutores)
                   .HasForeignKey(t => t.ClinicaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
