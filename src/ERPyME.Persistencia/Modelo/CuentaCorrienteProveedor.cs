namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla cuentas_corrientes_proveedor.</summary>
    public class CuentaCorrienteProveedor
    {
        public int IdCuentaProveedor { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debitos { get; set; }
        public decimal Creditos { get; set; }
        public decimal SaldoActual { get; set; }
        public string Estado { get; set; }
        public int IdProveedor { get; set; }
    }
}
