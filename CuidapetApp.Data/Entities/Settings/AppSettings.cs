namespace CuidapetApp.Data.Entities.Settings
{
    public class AppSettings
    {
        public int SessionMinutes { get; set; } = 60;
        public string ClinicaInicialNombre { get; set; } = "Clínica Veterinaria Cuidapet";
        public string? ClinicaInicialTelefono { get; set; }
        public string? ClinicaInicialDireccion { get; set; }
        public string? AdminInicialEmail { get; set; }
        public string? AdminInicialPassword { get; set; }
        public bool SeedDatosDemo { get; set; }

        /// <summary>HU-003: usuario veterinario que se crea con los datos de demo (solo en desarrollo).</summary>
        public string? VeterinarioDemoEmail { get; set; }
        public string? VeterinarioDemoPassword { get; set; }

        //HU-001: Renovación de tratamiento continuo desde WhatsApp

        /// <summary>Dirección pública del sitio, para armar los enlaces de renovación que se envían por WhatsApp.</summary>
        public string UrlPublica { get; set; } = "https://localhost:7013";

        /// <summary>Días antes de la fecha de reposición en que se envía el primer recordatorio (RF-01).</summary>
        public int DiasAntesPrimerRecordatorio { get; set; } = 3;

        /// <summary>Días después de la fecha de reposición para avisar a la clínica si no se renovó (RF-08).</summary>
        public int DiasGraciaRenovacion { get; set; } = 2;

        /// <summary>Cada cuántos minutos revisa la tarea en segundo plano si hay recordatorios por enviar.</summary>
        public int IntervaloRecordatoriosMinutos { get; set; } = 60;

        /// <summary>Máximo de días hacia adelante que el tutor puede programar la entrega o el retiro.</summary>
        public int DiasMaximosProgramarEntrega { get; set; } = 30;
    }
}
