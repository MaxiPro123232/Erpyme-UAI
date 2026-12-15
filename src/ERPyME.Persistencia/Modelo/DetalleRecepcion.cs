namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla detalle_recepcion.</summary>
    public class DetalleRecepcion
    {
        public int IdDetalleRecepcion { get; set; }
        public int CantidadRecibida { get; set; }
        public decimal Subtotal { get; set; }
        public int IdRecepcion { get; set; }
        public int IdDetalleOrden { get; set; }
    }
}
