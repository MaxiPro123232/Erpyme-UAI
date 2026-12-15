using System.Collections.Generic;

namespace ERPyME.Dominio
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool Estado { get; set; }

        /// <summary>Alícuota de IVA del producto (21, 10,5, 27 o 0). El precio de venta es final, con IVA incluido.</summary>
        public decimal AlicuotaIva { get; set; } = Fiscal.AlicuotaGeneral;

        public Rubro Rubro { get; set; }
        public List<ProductoProveedor> Proveedores { get; set; } = new List<ProductoProveedor>();

        public void AumentarStock(int cantidad)                                   // RN02
        {
            if (cantidad <= 0)
                throw new ReglaNegocioException("La cantidad a ingresar debe ser mayor que cero.");
            StockActual += cantidad;
        }

        public bool HayStockSuficiente(int cantidad)
        {
            return StockActual >= cantidad;
        }

        public void DescontarStock(int cantidad)                                  // RN01 (iteración 1)
        {
            if (!HayStockSuficiente(cantidad))
                throw new ReglaNegocioException("Stock insuficiente para " + Nombre + ".");
            StockActual -= cantidad;
        }

        public bool EstaBajoMinimo()
        {
            return StockActual < StockMinimo;
        }

        public void Validar()
        {
            Codigo = (Codigo ?? "").Trim().ToUpper();
            Nombre = (Nombre ?? "").Trim();
            if (Codigo.Length == 0) throw new ReglaNegocioException("El código del producto es obligatorio.");
            if (Codigo.Length > 20) throw new ReglaNegocioException("El código no puede superar los 20 caracteres.");
            if (Nombre.Length == 0) throw new ReglaNegocioException("El nombre del producto es obligatorio.");
            if (Nombre.Length > 150) throw new ReglaNegocioException("El nombre no puede superar los 150 caracteres.");
            if (Descripcion != null && Descripcion.Length > 255) throw new ReglaNegocioException("La descripción no puede superar los 255 caracteres.");
            if (Rubro == null || Rubro.IdRubro == 0) throw new ReglaNegocioException("Elegí el rubro del producto.");
            if (Precio < 0) throw new ReglaNegocioException("El precio no puede ser negativo.");
            if (!Fiscal.AlicuotaValida(AlicuotaIva)) throw new ReglaNegocioException("Elegí una alícuota de IVA válida (21 %, 10,5 %, 27 % o 0 %).");
            if (StockActual < 0) throw new ReglaNegocioException("El stock no puede ser negativo.");
            if (StockMinimo < 0) throw new ReglaNegocioException("El stock mínimo no puede ser negativo.");
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
