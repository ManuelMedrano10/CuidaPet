namespace CuidapetApp.Data.Entities.Enums
{
    public enum TipoNotificacionClinica
    {
        /// <summary>Un tutor pagó una renovación y el pedido está listo para despacho (RF-05).</summary>
        PedidoPagado = 1,

        /// <summary>Un tutor no renovó a tiempo y la clínica debe darle seguimiento (RF-08).</summary>
        RenovacionPendiente = 2
    }
}
