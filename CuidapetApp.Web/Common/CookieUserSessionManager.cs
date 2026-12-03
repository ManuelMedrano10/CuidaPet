using System.Security.Claims;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CuidapetApp.Web.Common
{
    public class CookieUserSessionManager : IUserSessionManager
    {
        private readonly IHttpContextAccessor _accessor;

        public CookieUserSessionManager(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public async Task SignInAsync(User user)
        {
            var httpContext = _accessor.HttpContext
                ?? throw new InvalidOperationException("No hay una petición HTTP activa.");

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.GivenName, user.Name),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString()),
                new(CuidapetClaimTypes.ClinicaId, user.ClinicaId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false });
        }

        public async Task SignOutAsync()
        {
            var httpContext = _accessor.HttpContext;

            if (httpContext is not null)
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }
    }
}
