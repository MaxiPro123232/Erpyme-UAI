using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla pagos de clientes (iteración 1).</summary>
    public class Pago
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string FormaPago { get; set; }
        public string Observaciones { get; set; }
        public int IdCuentaCorriente { get; set; }
    }
}
