using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class TutorRequestDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del tutor es obligatorio.")]
        [StringLength(Tutor.NombreMaxLength, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono de WhatsApp es obligatorio.")]
        [StringLength(25, ErrorMessage = "El teléfono es demasiado largo.")]
        [Display(Name = "Teléfono de WhatsApp")]
        public string TelefonoWhatsApp { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [StringLength(Tutor.EmailMaxLength, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string? Email { get; set; }

        public static TutorRequestDto FromPerfil(TutorPerfilDto tutor) => new()
        {
            Id = tutor.Id,
            Nombre = tutor.Nombre,
            TelefonoWhatsApp = tutor.TelefonoWhatsApp,
            Email = tutor.Email
        };
    }
}
