using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class RecordatorioEnviadoEntityConfiguration : IEntityTypeConfiguration<RecordatorioEnviado>
    {
        public void Configure(EntityTypeBuilder<RecordatorioEnviado> builder)
        {
            #region Configuracion basica
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedOnAdd();
            builder.HasIndex(r => new { r.SuscripcionId, r.FechaReposicion, r.Tipo }).IsUnique();
            #endregion

            #region Propiedades
            builder.Property(r => r.FechaReposicion).IsRequired();
            builder.Property(r => r.Tipo).IsRequired();
            builder.Property(r => r.EnviadoAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(r => r.Suscripcion)
                   .WithMany(s => s.Recordatorios)
                   .HasForeignKey(r => r.SuscripcionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
