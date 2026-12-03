namespace CuidapetApp.Data.Entities.Settings
{
    public class AppSettings
    {
        public int SessionMinutes { get; set; } = 60;
        public string ClinicaInicialNombre { get; set; } = "Clínica Veterinaria Cuidapet";
        public string? AdminInicialEmail { get; set; }
        public string? AdminInicialPassword { get; set; }
        public bool SeedDatosDemo { get; set; }
    }
}
