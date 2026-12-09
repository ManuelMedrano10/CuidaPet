namespace CuidapetApp.Data.Services
{
    /// <summary>
    /// Fecha y hora de República Dominicana. Se inyecta (en lugar de usar <see cref="HoraLocal"/> directamente)
    /// para que las pruebas puedan simular cualquier día.
    /// </summary>
    public interface IFechaActual
    {
        DateTime Ahora { get; }
        DateOnly Hoy { get; }
    }

    public class FechaActualLocal : IFechaActual
    {
        public DateTime Ahora => HoraLocal.Ahora;
        public DateOnly Hoy => HoraLocal.Hoy;
    }
}
