using System.ComponentModel.DataAnnotations;
using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class MascotaRequestDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La mascota debe estar asociada a un tutor registrado.")]
        public int TutorId { get; set; }

        [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
        [StringLength(Mascota.NombreMaxLength, ErrorMessage = "El nombre no puede superar los 60 caracteres.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione la especie.")]
        [Display(Name = "Especie")]
        public EspecieMascota? Especie { get; set; }

        [StringLength(Mascota.RazaMaxLength, ErrorMessage = "La raza no puede superar los 60 caracteres.")]
        [Display(Name = "Raza")]
        public string? Raza { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateOnly? FechaNacimiento { get; set; }

        [Range(Mascota.PesoMinimoKg, Mascota.PesoMaximoKg, ErrorMessage = "El peso debe estar entre 0.01 y 300 kg.")]
        [Display(Name = "Peso (kg)")]
        public decimal? PesoKg { get; set; }

        public static MascotaRequestDto FromListItem(MascotaListItemDto mascota) => new()
        {
            Id = mascota.Id,
            TutorId = mascota.TutorId,
            Nombre = mascota.Nombre,
            Especie = mascota.Especie,
            Raza = mascota.Raza,
            FechaNacimiento = mascota.FechaNacimiento,
            PesoKg = mascota.PesoKg
        };
    }
}
