using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla auditorias.</summary>
    public class Auditoria
    {
        public int IdAuditoria { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        public string Detalle { get; set; }
        public int IdUsuario { get; set; }
        public int? IdVenta { get; set; }
        public int? IdOrdenCompra { get; set; }
        public int? IdRecepcion { get; set; }
        public int? IdPagoProveedor { get; set; }
    }
}
