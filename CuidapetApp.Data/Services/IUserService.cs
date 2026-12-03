using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> LoginAsync(LoginRequestDto dto);
        Task LogoutAsync();
        Task<UserResponseDto?> GetCurrentUserAsync();
        Task<bool> IsActiveAsync(int userId);
    }
}
