namespace CuidapetApp.Data.Entities.Dtos
{
    public class ResumenRecordatoriosDto
    {
        public DateOnly Fecha { get; set; }
        public int PrimerosEnviados { get; set; }
        public int SegundosEnviados { get; set; }
        public int RenovacionesPendientes { get; set; }

        public override string ToString() =>
            $"Revisión del {Fecha:dd/MM/yyyy}: {PrimerosEnviados} primer(os) recordatorio(s), " +
            $"{SegundosEnviados} segundo(s) recordatorio(s) y {RenovacionesPendientes} renovación(es) marcada(s) como pendiente(s).";
    }
}
