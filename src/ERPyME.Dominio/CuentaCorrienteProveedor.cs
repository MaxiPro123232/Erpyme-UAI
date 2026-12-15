using System.Collections.Generic;

namespace ERPyME.Dominio
{
    public class CuentaCorrienteProveedor
    {
        public int IdCuenta { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debitos { get; set; }
        public decimal Creditos { get; set; }
        public decimal SaldoActual { get; set; }
        public string EstadoCuenta { get; set; } = "ACTIVA";
        public Proveedor Proveedor { get; set; }
        public List<MovimientoCuentaProveedor> Movimientos { get; set; } = new List<MovimientoCuentaProveedor>();

        public void RegistrarDebito(decimal importe, Recepcion recepcion)          // RN18
        {
            ValidarImporte(importe);
            Debitos += importe;
            SaldoActual += importe;
            string descripcion = "Recepción " + recepcion.Numero + " - " + recepcion.ComprobanteCompleto;
            MovimientoCuentaProveedor mov = new MovimientoCuentaProveedor(this, "DEBITO", importe, SaldoActual, descripcion);
            mov.Recepcion = recepcion;
            recepcion.Movimiento = mov;
            Movimientos.Add(mov);
        }

        public void RegistrarCredito(decimal importe, PagoProveedor pago)          // RN19
        {
            ValidarImporte(importe);
            if (importe > SaldoActual)
                throw new ReglaNegocioException("El pago supera el saldo adeudado al proveedor (RN19).");
            Creditos += importe;
            SaldoActual -= importe;
            MovimientoCuentaProveedor mov = new MovimientoCuentaProveedor(this, "CREDITO", importe, SaldoActual,
                "Pago " + pago.Numero + " - " + pago.FormaPago);
            mov.Pago = pago;
            pago.Movimiento = mov;
            Movimientos.Add(mov);
        }

        private void ValidarImporte(decimal importe)
        {
            if (importe <= 0) throw new ReglaNegocioException("El importe debe ser mayor que cero.");
            if (decimal.Round(importe, 2) != importe)                                // RNF17
                throw new ReglaNegocioException("El importe admite como máximo dos decimales (RNF17).");
        }
    }
}
