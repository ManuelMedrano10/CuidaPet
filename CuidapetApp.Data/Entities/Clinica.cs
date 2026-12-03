namespace CuidapetApp.Data.Entities
{
    public class Clinica
    {
        public const int NombreMaxLength = 120;
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Navigation Properties
        public List<User> Personal { get; set; } = [];
        public List<Tutor> Tutores { get; set; } = [];
    }
}
