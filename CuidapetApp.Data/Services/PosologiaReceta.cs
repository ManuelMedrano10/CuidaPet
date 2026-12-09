namespace CuidapetApp.Data.Services
{
    /// <summary>
    /// Opciones de frecuencia y unidades de la receta, y el cálculo de cuántos días alcanza cada entrega (RF-04 de la HU-003).
    /// </summary>
    public static class PosologiaReceta
    {
        public record Opcion(int Horas, string Texto);

        /// <summary>Frecuencias permitidas, expresadas en horas entre una toma y la siguiente.</summary>
        public static readonly IReadOnlyList<Opcion> Frecuencias =
        [
            new(6, "cada 6 horas"),
            new(8, "cada 8 horas"),
            new(12, "cada 12 horas"),
            new(24, "una vez al día"),
            new(48, "cada 2 días"),
            new(72, "cada 3 días"),
            new(168, "una vez por semana"),
            new(336, "cada 14 días"),
            new(720, "una vez al mes (cada 30 días)"),
            new(2160, "cada 3 meses (90 días)")
        ];

        /// <summary>Unidades permitidas con su plural.</summary>
        public static readonly IReadOnlyDictionary<string, string> Unidades = new Dictionary<string, string>
        {
            ["tableta"] = "tabletas",
            ["cápsula"] = "cápsulas",
            ["ml"] = "ml",
            ["gota"] = "gotas",
            ["pipeta"] = "pipetas",
            ["aplicación"] = "aplicaciones",
            ["sobre"] = "sobres",
            ["inyección"] = "inyecciones"
        };

        public static bool FrecuenciaValida(int horas) => Frecuencias.Any(f => f.Horas == horas);

        public static string TextoFrecuencia(int horas) =>
            Frecuencias.FirstOrDefault(f => f.Horas == horas)?.Texto ?? $"cada {horas} horas";

        public static string TextoCantidad(decimal cantidad, string unidad)
        {
            var plural = cantidad == 1m ? unidad : Unidades.GetValueOrDefault(unidad, unidad);
            return $"{cantidad.ToString("0.##", FormatoLocal.Cultura)} {plural}";
        }

        /// <summary>Texto que ve el tutor en el enlace de renovación, por ejemplo "2 tabletas una vez al día".</summary>
        public static string TextoDosis(decimal dosis, string unidad, int frecuenciaHoras) =>
            $"{TextoCantidad(dosis, unidad)} {TextoFrecuencia(frecuenciaHoras)}";

        /// <summary>
        /// Días que alcanza una entrega: cantidad por entrega ÷ consumo diario,
        /// donde consumo diario = dosis × (24 ÷ horas entre tomas). Se redondea hacia abajo para no quedarse sin dosis.
        /// Ejemplos: 60 tabletas, 2 cada 24 h → 30 días; 1 tableta mensual (720 h) → 30 días.
        /// </summary>
        public static int DiasPorEntrega(decimal dosis, int frecuenciaHoras, decimal cantidadPorEntrega)
        {
            if (dosis <= 0 || frecuenciaHoras <= 0 || cantidadPorEntrega <= 0) return 0;
            return (int)Math.Floor(cantidadPorEntrega * frecuenciaHoras / (dosis * 24m));
        }
    }
}
