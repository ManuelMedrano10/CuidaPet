using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    public interface ITutorService
    {
        Task<List<TutorListItemDto>> SearchAsync(TutorFilterDto filter);
        Task<TutorPerfilDto?> GetPerfilAsync(int id);
        Task<TutorResponseDto> CreateAsync(TutorRequestDto dto);
        Task<TutorResponseDto> UpdateAsync(TutorRequestDto dto);
    }
}
