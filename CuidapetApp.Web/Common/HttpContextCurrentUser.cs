using System.Security.Claims;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;

namespace CuidapetApp.Web.Common
{
    public class HttpContextCurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public HttpContextCurrentUser(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

        public int? UserId => ParseInt(Principal?.FindFirstValue(ClaimTypes.NameIdentifier));

        public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

        public UserRole? Role => AppRoles.Parse(Principal?.FindFirstValue(ClaimTypes.Role));

        public int? ClinicaId => IsAuthenticated ? ParseInt(Principal?.FindFirstValue(CuidapetClaimTypes.ClinicaId)) : null;

        private static int? ParseInt(string? value) => int.TryParse(value, out var id) && id > 0 ? id : null;
    }
}
