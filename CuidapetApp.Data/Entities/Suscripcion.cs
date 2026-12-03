namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Suscripción de una mascota a los recordatorios de un tratamiento.
    /// La crea el veterinario a partir de una receta; esta historia solo la
    /// consulta para mostrar en el perfil del tutor cuáles están activas.
    /// No copia el teléfono del tutor: al enviar un recordatorio se lee el número vigente del tutor,
    /// así cualquier corrección se aplica de inmediato a los próximos envíos.
    /// </summary>
    public class Suscripcion
    {
        public const int TratamientoMaxLength = 150;

        public int Id { get; set; }
        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }
        public string Tratamiento { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool Activa { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Vigente(DateTime ahora) =>
            Activa && FechaInicio <= ahora && (FechaFin is null || ahora < FechaFin);
    }
}
