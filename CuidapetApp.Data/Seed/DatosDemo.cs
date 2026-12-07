using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Seed
{
    public static class DatosDemo
    {
        public static async Task SeedAsync(CuidapetContext context, AppSettings settings, ILogger logger)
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

            // HU-003: un médico veterinario de demo para registrar recetas (solo si está configurado).
            var veterinario = await CrearVeterinarioDemoAsync(context, clinica, settings, logger)
                ?? await context.Users.Where(u => u.ClinicaId == clinica.Id).OrderBy(u => u.Id).FirstOrDefaultAsync();

            if (veterinario is null)
            {
                logger.LogInformation("Seed demo: la clínica no tiene usuarios, se omite.");
                return;
            }

            var ahora = HoraLocal.Ahora;
            var hoy = HoraLocal.Hoy;

            // HU-001: Toby recibe el primer recordatorio hoy (faltan 3 días para la reposición).
            var toby = new Mascota
            {
                Nombre = "Toby",
                Especie = EspecieMascota.Perro,
                Raza = "Labrador",
                FechaNacimiento = hoy.AddYears(-4),
                PesoKg = 28.5m,
                Suscripciones =
                [
                    SuscripcionConReceta(veterinario.Id, ahora,
                        tratamiento: "Desparasitante mensual",
                        producto: "Desparasitante oral para perros de 20 a 40 kg",
                        dosis: 1m, unidad: "tableta", frecuenciaHoras: 720, cantidadPorEntrega: 1m,
                        duracionDias: 180, fechaInicio: hoy.AddDays(-27), precio: 1250.00m)
                ]
            };

            var tutor = new Tutor
            {
                ClinicaId = clinica.Id,
                Nombre = "María Fernández Peña",
                TelefonoWhatsApp = "+18095550101",
                Email = "maria.fernandez@example.com",
                Mascotas =
                [
                    toby,
                    // HU-003: Luna no tiene recetas; sirve para registrar una desde el panel.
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
                        FechaNacimiento = hoy.AddYears(-9),
                        PesoKg = 34m,
                        Suscripciones =
                        [
                            SuscripcionConReceta(veterinario.Id, ahora,
                                tratamiento: "Control de artritis",
                                producto: "Condroprotector articular (60 tabletas)",
                                dosis: 2m, unidad: "tableta", frecuenciaHoras: 24, cantidadPorEntrega: 60m,
                                duracionDias: 365, fechaInicio: hoy.AddDays(-30), precio: 2150.00m)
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

        private static async Task<User?> CrearVeterinarioDemoAsync(CuidapetContext context, Clinica clinica,
            AppSettings settings, ILogger logger)
        {
            var email = settings.VeterinarioDemoEmail?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(settings.VeterinarioDemoPassword))
                return null;

            var existente = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existente is not null) return existente;

            var veterinario = new User
            {
                ClinicaId = clinica.Id,
                Name = "Dra. Laura",
                LastName = "Méndez",
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(settings.VeterinarioDemoPassword),
                Role = UserRole.Veterinario,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(veterinario);
            await context.SaveChangesAsync();

            logger.LogInformation("Seed demo: veterinario de demo {UserId} creado.", veterinario.Id);
            return veterinario;
        }

        /// <summary>Receta y suscripción coherentes con el cálculo de la HU-003.</summary>
        private static Suscripcion SuscripcionConReceta(int veterinarioId, DateTime ahora, string tratamiento, string producto,
            decimal dosis, string unidad, int frecuenciaHoras, decimal cantidadPorEntrega, int duracionDias,
            DateOnly fechaInicio, decimal precio)
        {
            var dias = PosologiaReceta.DiasPorEntrega(dosis, frecuenciaHoras, cantidadPorEntrega);
            var receta = new Receta
            {
                VeterinarioId = veterinarioId,
                Tratamiento = tratamiento,
                Producto = producto,
                DosisCantidad = dosis,
                Unidad = unidad,
                FrecuenciaHoras = frecuenciaHoras,
                CantidadPorEntrega = cantidadPorEntrega,
                DuracionDias = duracionDias,
                FechaInicio = fechaInicio,
                DiasPorEntrega = dias,
                PrimeraReposicion = fechaInicio.AddDays(dias),
                PrecioPorEntrega = precio,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = veterinarioId
            };

            return new Suscripcion
            {
                Receta = receta,
                Tratamiento = tratamiento,
                Producto = producto,
                Dosis = PosologiaReceta.TextoDosis(dosis, unidad, frecuenciaHoras),
                Precio = precio,
                FrecuenciaDias = dias,
                FechaReposicion = receta.PrimeraReposicion,
                FechaInicio = fechaInicio.ToDateTime(TimeOnly.MinValue),
                FechaFin = receta.FechaFin.ToDateTime(TimeOnly.MinValue),
                Estado = EstadoSuscripcion.Activa,
                Cambios = [new CambioSuscripcion { Accion = AccionSuscripcion.Creada, UserId = veterinarioId, Fecha = DateTime.UtcNow }]
            };
        }
    }
}
