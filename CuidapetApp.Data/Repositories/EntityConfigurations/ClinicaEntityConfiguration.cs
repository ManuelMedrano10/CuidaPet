using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class ClinicaEntityConfiguration : IEntityTypeConfiguration<Clinica>
    {
        public void Configure(EntityTypeBuilder<Clinica> builder)
        {
            #region Configuracion basica
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(c => c.Nombre).IsRequired().HasMaxLength(Clinica.NombreMaxLength);
            builder.Property(c => c.Telefono).HasMaxLength(Clinica.TelefonoMaxLength);
            builder.Property(c => c.Direccion).HasMaxLength(Clinica.DireccionMaxLength);
            builder.Property(c => c.Activa).IsRequired();
            builder.Property(c => c.CreatedAt).IsRequired();
            #endregion
        }
    }
}
