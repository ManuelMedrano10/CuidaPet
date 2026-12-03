using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class UserResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int ClinicaId { get; set; }
        public string ClinicaNombre { get; set; } = string.Empty;

        public static UserResponseDto Fail(string error) => new()
        {
            HasError = true,
            Error = error
        };

        public static UserResponseDto FromUser(User user, string? message = null) => new()
        {
            Message = message,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            RoleName = user.Role.ToString(),
            ClinicaId = user.ClinicaId,
            ClinicaNombre = user.Clinica?.Nombre ?? string.Empty
        };
    }
}
