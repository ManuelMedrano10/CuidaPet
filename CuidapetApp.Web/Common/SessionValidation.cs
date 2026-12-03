using System.Security.Claims;
using CuidapetApp.Data.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CuidapetApp.Web.Common
{
    public static class SessionValidation
    {
        public static async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            var rawId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(rawId, out var userId))
            {
                await RejectAsync(context);
                return;
            }

            var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();

            if (!await userService.IsActiveAsync(userId))
            {
                await RejectAsync(context);
            }
        }

        private static async Task RejectAsync(CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
