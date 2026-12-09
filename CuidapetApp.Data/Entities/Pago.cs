namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Intento de pago de un pedido en Azul/CardNET.
    /// Por regla de negocio NO se guardan datos de tarjeta: solo el resultado que devuelve la pasarela.
    /// </summary>
    public class Pago
    {
        public const int ReferenciaMaxLength = 64;
        public const int CodigoAutorizacionMaxLength = 20;
        public const int MensajeMaxLength = 250;

        public int Id { get; set; }
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        public decimal Monto { get; set; }
        public bool Aprobado { get; set; }
        public string Referencia { get; set; } = string.Empty;
        public string? CodigoAutorizacion { get; set; }
        public string? MensajeRechazo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
