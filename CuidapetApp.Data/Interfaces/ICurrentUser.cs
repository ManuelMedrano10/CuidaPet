using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Interfaces
{
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }
        int? UserId { get; }
        string? Email { get; }
        UserRole? Role { get; }
        int? ClinicaId { get; }
    }
}
