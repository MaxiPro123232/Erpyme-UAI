using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla producto_proveedor.</summary>
    public class ProductoProveedor
    {
        public int IdProveedor { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProveedor { get; set; }
        public decimal PrecioCosto { get; set; }
        public int PlazoEntregaDias { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }
}
