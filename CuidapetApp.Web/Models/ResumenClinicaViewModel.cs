using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Web.Models
{
    public class ResumenClinicaViewModel
    {
        public DateOnly Hoy { get; set; }
        public int RenovacionesHoy { get; set; }
        public List<PedidoListItemDto> PedidosListosDespacho { get; set; } = [];
        public List<AlertaStockBajoDto> AlertasStockBajo { get; set; } = [];
        public List<RenovacionPendienteDto> ClientesAtraso { get; set; } = [];
    }
}
