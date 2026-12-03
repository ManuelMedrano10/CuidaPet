using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    public interface IMascotaService
    {
        Task<MascotaListItemDto?> GetByIdAsync(int id);
        Task<MascotaResponseDto> CreateAsync(MascotaRequestDto dto);
        Task<MascotaResponseDto> UpdateAsync(MascotaRequestDto dto);
    }
}
