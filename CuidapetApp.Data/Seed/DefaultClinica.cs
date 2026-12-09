using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Seed
{
    public static class DefaultClinica
    {
        public static async Task SeedAsync(IGenericRepository<Clinica, int> clinicaRepository,
            IUserRepository userRepository, AppSettings settings, ILogger logger)
        {
            var email = settings.AdminInicialEmail?.Trim().ToLowerInvariant();
            var password = settings.AdminInicialPassword;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Seed: no se configuró AppSettings:AdminInicialEmail / AdminInicialPassword; " +
                                  "no se crea el administrador inicial.");
                return;
            }

            if (await userRepository.ExistsByEmailAsync(email))
            {
                logger.LogInformation("Seed: el administrador inicial ya existe, no se crea de nuevo.");
                return;
            }

            var clinica = await clinicaRepository.GetAllQuery().OrderBy(c => c.Id).FirstOrDefaultAsync()
                ?? await clinicaRepository.AddAsync(new Clinica
                {
                    Nombre = string.IsNullOrWhiteSpace(settings.ClinicaInicialNombre)
                        ? "Clínica Veterinaria Cuidapet"
                        : settings.ClinicaInicialNombre.Trim(),
                    Telefono = string.IsNullOrWhiteSpace(settings.ClinicaInicialTelefono) ? null : settings.ClinicaInicialTelefono.Trim(),
                    Direccion = string.IsNullOrWhiteSpace(settings.ClinicaInicialDireccion) ? null : settings.ClinicaInicialDireccion.Trim()
                });

            var admin = new User
            {
                ClinicaId = clinica!.Id,
                Name = "Administrador",
                LastName = "de la Clínica",
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = UserRole.Administrador,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(admin);

            logger.LogInformation("Seed: clínica {ClinicaId} y administrador inicial creados.", clinica.Id);
        }
    }
}
