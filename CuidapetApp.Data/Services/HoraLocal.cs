namespace CuidapetApp.Data.Services
{
    public static class HoraLocal
    {
        private static readonly TimeZoneInfo Zona = TimeZoneInfo.FindSystemTimeZoneById("America/Santo_Domingo");

        public static DateTime Ahora => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, Zona).DateTime;

        public static DateOnly Hoy => DateOnly.FromDateTime(Ahora);

        /// <summary>Convierte una fecha guardada en UTC a la hora de República Dominicana.</summary>
        public static DateTime DesdeUtc(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zona);
    }
}
