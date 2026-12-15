using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla pagos_proveedor.</summary>
    public class PagoProveedor
    {
        public int IdPagoProveedor { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string FormaPago { get; set; }
        public string Referencia { get; set; }
        public string Observaciones { get; set; }
        public int IdProveedor { get; set; }
        public int IdUsuario { get; set; }
    }
}
