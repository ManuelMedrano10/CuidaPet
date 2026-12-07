namespace CuidapetApp.Data.Entities.Enums
{
    public enum TipoRecordatorio
    {
        /// <summary>Se envía 3 días antes de la fecha de reposición (RF-01).</summary>
        Primero = 1,

        /// <summary>Se envía el día de la fecha de reposición si no ha renovado (RF-07).</summary>
        Segundo = 2
    }
}
