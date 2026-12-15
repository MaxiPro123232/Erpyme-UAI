namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla detalle_venta (iteración 1).</summary>
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal AlicuotaIva { get; set; } = 21m;
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
    }
}
