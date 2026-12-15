using System;

namespace ERPyME.Dominio
{
    public class DetalleRecepcion
    {
        public int IdDetalleRecepcion { get; set; }
        public int CantidadRecibida { get; set; }
        public decimal Subtotal { get; set; }
        public Recepcion Recepcion { get; set; }
        public DetalleOrdenCompra DetalleOrden { get; set; }

        public DetalleRecepcion(Recepcion recepcion, DetalleOrdenCompra detalleOrden, int cantidad)
        {
            Recepcion = recepcion;
            DetalleOrden = detalleOrden;
            CantidadRecibida = cantidad;
            CalcularSubtotal();
        }

        public decimal CalcularSubtotal()
        {
            Subtotal = Math.Round(DetalleOrden.PrecioUnitario * CantidadRecibida, 2, MidpointRounding.AwayFromZero);
            return Subtotal;
        }
    }
}
