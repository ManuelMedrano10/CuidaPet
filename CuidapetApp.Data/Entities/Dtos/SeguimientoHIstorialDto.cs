
using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class SeguimientoHistorialDto
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public MedioContacto MedioContacto { get; set; }

        public ResultadoSeguimiento Resultado { get; set; }

        public string? Observaciones { get; set; }

        public string UsuarioNombre { get; set; } = string.Empty;
    }
}
