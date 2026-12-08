using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    public static class AppRoles
    {
        public const string Administrador = nameof(UserRole.Administrador);
        public const string Recepcionista = nameof(UserRole.Recepcionista);
        public const string Veterinario = nameof(UserRole.Veterinario);
        public const string PersonalClinica = Administrador + "," + Recepcionista + "," + Veterinario;

        public static UserRole? Parse(string? roleName) => Enum
            .TryParse<UserRole>(roleName?.Trim(), ignoreCase: true, out var role) 
            && Enum.IsDefined(role) ? role : null;
    }
}
