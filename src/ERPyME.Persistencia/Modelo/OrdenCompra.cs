using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla ordenes_compra.</summary>
    public class OrdenCompra
    {
        public int IdOrdenCompra { get; set; }
        public string Numero { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaEntregaEsperada { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string Motivo { get; set; }
        public string Observaciones { get; set; }
        public int IdProveedor { get; set; }
        public int IdUsuarioEmisor { get; set; }
        public int? IdUsuarioAprobador { get; set; }
        public DateTime? FechaAprobacion { get; set; }
    }
}
