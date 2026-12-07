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
                            // HU-001: recibe el primer recordatorio hoy (faltan 3 días para la reposición).
                            new Suscripcion
                            {
                                Tratamiento = "Desparasitante mensual",
                                Producto = "Desparasitante oral para perros de 20 a 40 kg",
                                Dosis = "1 tableta cada 30 días",
                                Precio = 1250.00m,
                                FrecuenciaDias = 30,
                                FechaReposicion = HoraLocal.Hoy.AddDays(3),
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

            // HU-001: segundo caso, hoy es la fecha de reposición y no ha renovado (segundo recordatorio).
            var tutor2 = new Tutor
            {
                ClinicaId = clinica.Id,
                Nombre = "José Ramírez Castillo",
                TelefonoWhatsApp = "+18295550202",
                Mascotas =
                [
                    new Mascota
                    {
                        Nombre = "Max",
                        Especie = EspecieMascota.Perro,
                        Raza = "Pastor Alemán",
                        FechaNacimiento = HoraLocal.Hoy.AddYears(-9),
                        PesoKg = 34m,
                        Suscripciones =
                        [
                            new Suscripcion
                            {
                                Tratamiento = "Control de artritis",
                                Producto = "Condroprotector articular (60 tabletas)",
                                Dosis = "2 tabletas diarias con la comida",
                                Precio = 2150.00m,
                                FrecuenciaDias = 30,
                                FechaReposicion = HoraLocal.Hoy,
                                FechaInicio = ahora.Date.AddMonths(-2),
                                FechaFin = ahora.Date.AddMonths(10)
                            }
                        ]
                    }
                ]
            };

            if (string.IsNullOrWhiteSpace(clinica.Telefono)) clinica.Telefono = "809-555-0100";
            if (string.IsNullOrWhiteSpace(clinica.Direccion)) clinica.Direccion = "Av. Abraham Lincoln 123, Santo Domingo";

            context.Tutores.AddRange(tutor, tutor2);
            await context.SaveChangesAsync();

            logger.LogInformation("Seed demo: tutores de ejemplo {TutorId} y {TutorId2} creados en la clínica {ClinicaId}.", tutor.Id, tutor2.Id, clinica.Id);
        }
    }
}
