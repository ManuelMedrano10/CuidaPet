namespace CuidapetApp.Data.Services
{
    /// <summary>
    /// InMemory no tiene transacciones ni aplica índices únicos. Este candado evita que la tarea de recordatorios
    /// y el pago de una renovación modifiquen la misma suscripción a la vez (válido con una sola instancia de la app),
    /// y garantiza que un enlace solo se use una vez.
    /// </summary>
    internal static class CandadoTratamientos
    {
        public static readonly SemaphoreSlim Escritura = new(1, 1);
    }
}
