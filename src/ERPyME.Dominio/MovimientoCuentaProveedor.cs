using System;

namespace ERPyME.Dominio
{
    public class MovimientoCuentaProveedor
    {
        public int IdMovimiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public decimal Importe { get; set; }
        public decimal SaldoResultante { get; set; }
        public string Descripcion { get; set; }
        public CuentaCorrienteProveedor CuentaCorriente { get; set; }
        public Recepcion Recepcion { get; set; }
        public PagoProveedor Pago { get; set; }

        public MovimientoCuentaProveedor() { }

        public MovimientoCuentaProveedor(CuentaCorrienteProveedor cuenta, string tipo, decimal importe,
                                         decimal saldoResultante, string descripcion)
        {
            CuentaCorriente = cuenta;
            Tipo = tipo;
            Importe = importe;
            SaldoResultante = saldoResultante;
            Descripcion = descripcion;
            Fecha = DateTime.Now;
        }

        public decimal Debito { get { return Tipo == "DEBITO" ? Importe : 0; } }
        public decimal Credito { get { return Tipo == "CREDITO" ? Importe : 0; } }
    }
}
