using System;

namespace ERPyME.Dominio
{
    public class PagoProveedor
    {
        public int IdPagoProveedor { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public decimal Importe { get; set; }
        public string FormaPago { get; set; }
        public string Referencia { get; set; }
        public string Observaciones { get; set; }
        public Proveedor Proveedor { get; set; }
        public Usuario Usuario { get; set; }
        public MovimientoCuentaProveedor Movimiento { get; set; }

        public void Validar()
        {
            if (Importe <= 0) throw new ReglaNegocioException("El importe debe ser mayor que cero.");
            if (decimal.Round(Importe, 2) != Importe)                                // RNF17
                throw new ReglaNegocioException("El importe admite como máximo dos decimales (RNF17).");
            if (Fecha.Date > DateTime.Today) throw new ReglaNegocioException("La fecha del pago no puede ser futura.");
            if (string.IsNullOrWhiteSpace(FormaPago)) throw new ReglaNegocioException("Seleccione la forma de pago.");
            if (FormaPago != "Efectivo" && string.IsNullOrWhiteSpace(Referencia))
                throw new ReglaNegocioException("La referencia es obligatoria para transferencias y cheques.");
        }
    }
}
