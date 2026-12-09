namespace CuidapetApp.Data.Entities
{
    public class Clinica
    {
        public const int NombreMaxLength = 120;
        public const int TelefonoMaxLength = 30;
        public const int DireccionMaxLength = 250;

        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public bool Activa { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Navigation Properties
        public List<User> Personal { get; set; } = [];
        public List<Tutor> Tutores { get; set; } = [];
    }
}
