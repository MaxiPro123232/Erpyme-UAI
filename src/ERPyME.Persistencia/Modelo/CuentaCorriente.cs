namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla cuentas_corrientes de clientes (iteración 1).</summary>
    public class CuentaCorriente
    {
        public int IdCuentaCorriente { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debitos { get; set; }
        public decimal Creditos { get; set; }
        public decimal SaldoActual { get; set; }
        public string Estado { get; set; }
        public int IdCliente { get; set; }
    }
}
