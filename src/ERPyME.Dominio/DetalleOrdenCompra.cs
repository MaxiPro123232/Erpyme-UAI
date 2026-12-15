using System;

namespace ERPyME.Dominio
{
    public class DetalleOrdenCompra
    {
        public int IdDetalle { get; set; }
        public int CantidadPedida { get; set; }
        public int CantidadRecibida { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public OrdenCompra OrdenCompra { get; set; }
        public Producto Producto { get; set; }

        public int ObtenerPendiente()
        {
            return CantidadPedida - CantidadRecibida;
        }

        public void RegistrarRecibido(int cantidad)                               // RN15
        {
            if (cantidad <= 0 || cantidad > ObtenerPendiente())
                throw new ReglaNegocioException("Cantidad recibida inválida para " + Producto.Nombre
                    + ": quedan " + ObtenerPendiente() + " unidades pendientes.");
            CantidadRecibida += cantidad;
        }

        public decimal CalcularSubtotal()                                         // RNF17
        {
            Subtotal = Math.Round(PrecioUnitario * CantidadPedida, 2, MidpointRounding.AwayFromZero);
            return Subtotal;
        }
    }
}
