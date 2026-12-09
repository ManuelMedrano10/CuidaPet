using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class MensajeWhatsAppEntityConfiguration : IEntityTypeConfiguration<MensajeWhatsApp>
    {
        public void Configure(EntityTypeBuilder<MensajeWhatsApp> builder)
        {
            #region Configuracion basica
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            #endregion

            #region Propiedades
            builder.Property(m => m.Telefono).IsRequired().HasMaxLength(Tutor.TelefonoMaxLength);
            builder.Property(m => m.Texto).IsRequired().HasMaxLength(MensajeWhatsApp.TextoMaxLength);
            builder.Property(m => m.EnviadoAt).IsRequired();
            #endregion
        }
    }
}
