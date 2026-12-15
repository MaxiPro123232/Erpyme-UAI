namespace ERPyME.Dominio
{
    /// <summary>Cuenta corriente de un cliente: los débitos son ventas a cuenta y los créditos, cobros.</summary>
    public class CuentaCorrienteCliente
    {
        public int IdCuenta { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debitos { get; set; }
        public decimal Creditos { get; set; }
        public decimal SaldoActual { get; set; }
        public string EstadoCuenta { get; set; } = "ACTIVA";
        public Cliente Cliente { get; set; }

        public void RegistrarDebito(decimal importe)                                // venta a cuenta corriente
        {
            if (importe <= 0) return;
            Debitos += importe;
            SaldoActual += importe;
        }

        public void RegistrarCredito(decimal importe)                               // cobro
        {
            if (importe <= 0) throw new ReglaNegocioException("El importe debe ser mayor que cero.");
            if (importe > SaldoActual)
                throw new ReglaNegocioException("El cobro supera el saldo adeudado por el cliente.");
            Creditos += importe;
            SaldoActual -= importe;
        }

        public void RevertirDebito(decimal importe)                                 // anulación de una venta a cuenta
        {
            if (importe <= 0) return;
            Debitos -= importe;
            SaldoActual -= importe;
        }
    }
}
