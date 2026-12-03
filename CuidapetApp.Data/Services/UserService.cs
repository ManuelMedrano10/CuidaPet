using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class UserService : IUserService
    {
        private const string CredencialesInvalidas = "Correo o contraseña incorrectos.";

        private readonly IUserRepository _userRepository;
        private readonly IUserSessionManager _sessionManager;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IUserSessionManager sessionManager,
            ICurrentUser currentUser, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _sessionManager = sessionManager;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<UserResponseDto> LoginAsync(LoginRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return UserResponseDto.Fail(CredencialesInvalidas);

            var user = await _userRepository.GetByEmailWithClinicaAsync(dto.Email);

            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Intento de inicio de sesión fallido.");
                return UserResponseDto.Fail(CredencialesInvalidas);
            }

            if (!user.IsActive)
                return UserResponseDto.Fail("Su usuario está desactivado. Contacte al administrador de la clínica.");

            if (user.Clinica is null || !user.Clinica.Activa)
                return UserResponseDto.Fail("La clínica asociada a su usuario no está activa.");

            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.SaveChangesAsync();

            await _sessionManager.SignInAsync(user);

            _logger.LogInformation("Usuario {UserId} inició sesión en la clínica {ClinicaId}.", user.Id, user.ClinicaId);

            return UserResponseDto.FromUser(user, $"Bienvenido(a), {user.Name}.");
        }

        public async Task LogoutAsync()
        {
            await _sessionManager.SignOutAsync();
        }

        public async Task<UserResponseDto?> GetCurrentUserAsync()
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId is not int userId) return null;

            var user = await _userRepository.GetByIdWithClinicaAsync(userId);
            return user is null ? null : UserResponseDto.FromUser(user);
        }

        public async Task<bool> IsActiveAsync(int userId)
        {
            return await _userRepository.IsActiveWithClinicaAsync(userId);
        }
    }
}
