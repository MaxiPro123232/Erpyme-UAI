using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPyME.Dominio
{
    public class Recepcion
    {
        public int IdRecepcion { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroRemito { get; set; }
        public string TipoComprobante { get; set; }
        public string NumeroComprobante { get; set; }
        public decimal Importe { get; set; }
        public string Observaciones { get; set; }
        public OrdenCompra OrdenCompra { get; set; }
        public Usuario Usuario { get; set; }
        public List<DetalleRecepcion> Detalles { get; set; } = new List<DetalleRecepcion>();
        public MovimientoCuentaProveedor Movimiento { get; set; }

        public Recepcion(OrdenCompra ordenCompra, string numeroRemito, string tipoComprobante,
                         string numeroComprobante, DateTime fecha, Usuario usuario)
        {
            OrdenCompra = ordenCompra;
            NumeroRemito = numeroRemito;
            TipoComprobante = tipoComprobante;
            NumeroComprobante = numeroComprobante;
            Fecha = fecha;
            Usuario = usuario;
        }

        public void AgregarDetalle(DetalleOrdenCompra detalleOrden, int cantidad)
        {
            Detalles.Add(new DetalleRecepcion(this, detalleOrden, cantidad));
        }

        public decimal CalcularImporte()
        {
            Importe = Detalles.Sum(d => d.CalcularSubtotal());
            return Importe;
        }

        public bool TieneComprobante()
        {
            return !string.IsNullOrWhiteSpace(NumeroComprobante);
        }

        public string ComprobanteCompleto
        {
            get { return TieneComprobante() ? (TipoComprobante + " " + NumeroComprobante).Trim() : "Sin comprobante"; }
        }
    }
}
