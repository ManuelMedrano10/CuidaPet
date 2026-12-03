using CuidapetApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CuidapetApp.Data.Repositories.EntityConfigurations
{
    public class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            #region Configuracion basica
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).ValueGeneratedOnAdd();
            builder.HasIndex(u => u.Email).IsUnique();
            #endregion

            #region Propiedades
            builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
            builder.Property(u => u.Role).IsRequired().HasConversion<int>();
            builder.Property(u => u.IsActive).IsRequired();
            builder.Property(u => u.CreatedAt).IsRequired();
            #endregion

            #region Relaciones
            builder.HasOne(u => u.Clinica)
                   .WithMany(c => c.Personal)
                   .HasForeignKey(u => u.ClinicaId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
