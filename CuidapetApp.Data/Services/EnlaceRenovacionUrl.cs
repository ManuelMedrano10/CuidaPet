using CuidapetApp.Data.Entities.Settings;

namespace CuidapetApp.Data.Services
{
    public static class EnlaceRenovacionUrl
    {
        /// <summary>Ruta pública (sin iniciar sesión) que abre el tutor desde WhatsApp.</summary>
        public const string Ruta = "r";

        public static string Crear(AppSettings settings, string token) =>
            $"{settings.UrlPublica.TrimEnd('/')}/{Ruta}/{token}";
    }
}
