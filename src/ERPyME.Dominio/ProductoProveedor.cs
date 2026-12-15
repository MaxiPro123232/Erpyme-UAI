using System;

namespace ERPyME.Dominio
{
    public class ProductoProveedor
    {
        public Proveedor Proveedor { get; set; }
        public Producto Producto { get; set; }
        public string CodigoProveedor { get; set; }
        public decimal PrecioCosto { get; set; }
        public int PlazoEntregaDias { get; set; }
        public DateTime FechaActualizacion { get; set; } = DateTime.Today;

        public void Validar()
        {
            if (Producto == null) throw new ReglaNegocioException("Debe seleccionar el producto.");
            if (!Producto.Estado) throw new ReglaNegocioException("El producto " + Producto.Nombre + " está inactivo.");
            if (PrecioCosto <= 0) throw new ReglaNegocioException("El precio de costo de " + Producto.Nombre + " debe ser mayor que cero.");
            if (PlazoEntregaDias < 0) throw new ReglaNegocioException("El plazo de entrega no puede ser negativo.");
        }
    }
}
