namespace ERPyME.Aplicacion
{
    /// <summary>Dato que la pantalla envía por cada línea recibida.</summary>
    public class ItemRecepcion
    {
        public int IdDetalleOrden { get; set; }
        public int CantidadRecibida { get; set; }

        public ItemRecepcion(int idDetalleOrden, int cantidadRecibida)
        {
            IdDetalleOrden = idDetalleOrden;
            CantidadRecibida = cantidadRecibida;
        }
    }
}
