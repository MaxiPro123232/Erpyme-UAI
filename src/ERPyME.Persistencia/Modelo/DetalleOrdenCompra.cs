namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla detalle_orden_compra.</summary>
    public class DetalleOrdenCompra
    {
        public int IdDetalleOrden { get; set; }
        public int CantidadPedida { get; set; }
        public int CantidadRecibida { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public int IdOrdenCompra { get; set; }
        public int IdProducto { get; set; }
    }
}
