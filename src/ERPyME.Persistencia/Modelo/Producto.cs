namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla productos.</summary>
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool Estado { get; set; } = true;
        public decimal AlicuotaIva { get; set; } = 21m;
        public int IdRubro { get; set; }
    }
}
