using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    /// <summary>HU-003: recetas de tratamientos continuos y sus suscripciones.</summary>
    public interface IRecetaService
    {
        Task<List<MascotaRecetasListItemDto>> GetMascotasAsync(string? texto);
        Task<RecetasMascotaDto?> GetRecetasDeMascotaAsync(int mascotaId);

        /// <summary>Datos de la mascota para el formulario, o null si no está registrada en la clínica (Criterio 3).</summary>
        Task<MascotaRecetasListItemDto?> GetMascotaAsync(int mascotaId);

        /// <summary>RF-01 a RF-04: registra la receta, la asocia al veterinario y crea la suscripción activa.</summary>
        Task<RecetaResponseDto> CreateAsync(RecetaRequestDto dto);

        /// <summary>RF-06 / Criterio 4.</summary>
        Task<RecetaResponseDto> PausarAsync(int suscripcionId, string? motivo);
        Task<RecetaResponseDto> ReanudarAsync(int suscripcionId);

        /// <summary>RF-06 / Criterio 5.</summary>
        Task<RecetaResponseDto> CancelarAsync(int suscripcionId, string? motivo);
    }
}
