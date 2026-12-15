using System;

namespace ERPyME.Dominio
{
    /// <summary>Cobro a un cliente (tabla pagos): se acredita en su cuenta corriente.</summary>
    public class PagoCliente
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public decimal Importe { get; set; }
        public string FormaPago { get; set; }
        public string Observaciones { get; set; }
        public CuentaCorrienteCliente CuentaCorriente { get; set; }

        public void Validar()
        {
            if (Importe <= 0) throw new ReglaNegocioException("El importe del cobro debe ser mayor que cero.");
            if (string.IsNullOrWhiteSpace(FormaPago)) throw new ReglaNegocioException("Seleccioná la forma de cobro.");
            if (Fecha.Date > DateTime.Today) throw new ReglaNegocioException("La fecha del cobro no puede ser futura.");
        }
    }
}
