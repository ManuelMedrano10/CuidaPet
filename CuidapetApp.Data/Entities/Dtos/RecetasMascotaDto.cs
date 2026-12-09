using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Services;

namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Recetas y suscripciones de una mascota (RF-05 de la HU-003).</summary>
    public class RecetasMascotaDto
    {
        public int MascotaId { get; set; }
        public string MascotaNombre { get; set; } = string.Empty;
        public EspecieMascota Especie { get; set; }
        public int TutorId { get; set; }
        public string TutorNombre { get; set; } = string.Empty;
        public string TutorTelefono { get; set; } = string.Empty;
        public List<RecetaItemDto> Recetas { get; set; } = [];

        public static RecetasMascotaDto FromMascota(Mascota m) => new()
        {
            MascotaId = m.Id,
            MascotaNombre = m.Nombre,
            Especie = m.Especie,
            TutorId = m.TutorId,
            TutorNombre = m.Tutor?.Nombre ?? string.Empty,
            TutorTelefono = m.Tutor?.TelefonoWhatsApp ?? string.Empty,
            Recetas = m.Suscripciones
                .OrderBy(s => s.Estado)
                .ThenByDescending(s => s.CreatedAt)
                .Select(RecetaItemDto.FromSuscripcion)
                .ToList()
        };
    }

    public class RecetaItemDto
    {
        public int SuscripcionId { get; set; }
        public int? RecetaId { get; set; }
        public string Tratamiento { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Dosis { get; set; } = string.Empty;
        public string? CantidadPorEntrega { get; set; }
        public int? DiasPorEntrega { get; set; }
        public int? DuracionDias { get; set; }
        public DateOnly? FechaInicio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public DateOnly? PrimeraReposicion { get; set; }
        public DateOnly ProximaReposicion { get; set; }
        public decimal Precio { get; set; }
        public string? Indicaciones { get; set; }
        public string? VeterinarioNombre { get; set; }
        public DateTime CreatedAt { get; set; }
        public EstadoSuscripcion Estado { get; set; }
        public bool RenovacionPendiente { get; set; }
        public List<CambioSuscripcionDto> Cambios { get; set; } = [];

        public static RecetaItemDto FromSuscripcion(Suscripcion s)
        {
            var r = s.Receta;
            return new RecetaItemDto
            {
                SuscripcionId = s.Id,
                RecetaId = r?.Id,
                Tratamiento = s.Tratamiento,
                Producto = s.Producto,
                Dosis = s.Dosis,
                CantidadPorEntrega = r is null ? null : PosologiaReceta.TextoCantidad(r.CantidadPorEntrega, r.Unidad),
                DiasPorEntrega = r?.DiasPorEntrega,
                DuracionDias = r?.DuracionDias,
                FechaInicio = r?.FechaInicio,
                FechaFin = r?.FechaFin,
                PrimeraReposicion = r?.PrimeraReposicion,
                ProximaReposicion = s.FechaReposicion,
                Precio = s.Precio,
                Indicaciones = r?.Indicaciones,
                VeterinarioNombre = r?.Veterinario?.FullName,
                CreatedAt = r?.CreatedAt ?? s.CreatedAt,
                Estado = s.Estado,
                RenovacionPendiente = s.RenovacionPendiente,
                Cambios = s.Cambios
                    .OrderByDescending(c => c.Fecha)
                    .Select(c => new CambioSuscripcionDto
                    {
                        Accion = c.Accion,
                        UsuarioNombre = c.Usuario?.FullName ?? $"Usuario #{c.UserId}",
                        Fecha = c.Fecha,
                        Motivo = c.Motivo
                    })
                    .ToList()
            };
        }
    }

    public class CambioSuscripcionDto
    {
        public AccionSuscripcion Accion { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Motivo { get; set; }
    }
}
