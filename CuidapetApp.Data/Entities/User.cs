using System.ComponentModel.DataAnnotations.Schema;
using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int ClinicaId { get; set; }
        public Clinica? Clinica { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        [NotMapped]
        public string FullName => $"{Name} {LastName}".Trim();
    }
}
