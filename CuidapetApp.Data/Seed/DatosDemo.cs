using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Seed
{
    public static class DatosDemo
    {
        public static async Task SeedAsync(CuidapetContext context, ILogger logger)
        {
            var clinica = await context.Clinicas.OrderBy(c => c.Id).FirstOrDefaultAsync();
            if (clinica is null)
            {
                logger.LogInformation("Seed demo: no hay clínica creada todavía, se omite.");
                return;
            }

            if (await context.Tutores.AnyAsync(t => t.ClinicaId == clinica.Id))
            {
                logger.LogInformation("Seed demo: la clínica ya tiene tutores, no se cargan los de ejemplo.");
                return;
            }

            var ahora = HoraLocal.Ahora;

            var tutor = new Tutor
            {
                ClinicaId = clinica.Id,
                Nombre = "María Fernández Peña",
                TelefonoWhatsApp = "+18095550101",
                Email = "maria.fernandez@example.com",
                Mascotas =
                [
                    new Mascota
                    {
                        Nombre = "Toby",
                        Especie = EspecieMascota.Perro,
                        Raza = "Labrador",
                        FechaNacimiento = HoraLocal.Hoy.AddYears(-4),
                        PesoKg = 28.5m,
                        Suscripciones =
                        [
                            new Suscripcion
                            {
                                Tratamiento = "Desparasitante mensual",
                                FechaInicio = ahora.Date.AddDays(-15),
                                FechaFin = ahora.Date.AddMonths(6)
                            }
                        ]
                    },
                    new Mascota
                    {
                        Nombre = "Luna",
                        Especie = EspecieMascota.Gato,
                        Raza = "Mestiza",
                        PesoKg = 3.8m
                    }
                ]
            };

            context.Tutores.Add(tutor);
            await context.SaveChangesAsync();

            logger.LogInformation("Seed demo: tutor de ejemplo {TutorId} creado en la clínica {ClinicaId}.", tutor.Id, clinica.Id);
        }
    }
}
