using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla movimientos_cuenta_proveedor.</summary>
    public class MovimientoCuentaProveedor
    {
        public int IdMovimiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public decimal Importe { get; set; }
        public decimal SaldoResultante { get; set; }
        public string Descripcion { get; set; }
        public int IdCuentaProveedor { get; set; }
        public int? IdRecepcion { get; set; }
        public int? IdPagoProveedor { get; set; }
    }
}
