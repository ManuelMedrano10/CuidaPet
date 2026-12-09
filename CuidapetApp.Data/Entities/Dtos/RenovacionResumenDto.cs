namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Lo que ve el tutor al abrir el enlace de renovación (RF-02) o, si no se puede usar, el contacto de la clínica (Criterio 5).</summary>
    public class RenovacionResumenDto
    {
        public bool Disponible { get; set; }
        public string? MotivoNoDisponible { get; set; }

        public string Token { get; set; } = string.Empty;
        public string TutorNombre { get; set; } = string.Empty;
        public string MascotaNombre { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Dosis { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateOnly FechaReposicion { get; set; }

        public string ClinicaNombre { get; set; } = string.Empty;
        public string? ClinicaTelefono { get; set; }
        public string? ClinicaDireccion { get; set; }

        public DateOnly FechaEntregaMinima { get; set; }
        public DateOnly FechaEntregaMaxima { get; set; }

        public static RenovacionResumenDto NoDisponible(string motivo, Clinica? clinica = null) => new()
        {
            Disponible = false,
            MotivoNoDisponible = motivo,
            ClinicaNombre = clinica?.Nombre ?? string.Empty,
            ClinicaTelefono = clinica?.Telefono,
            ClinicaDireccion = clinica?.Direccion
        };
    }
}
