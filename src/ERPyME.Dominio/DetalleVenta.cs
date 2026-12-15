using System;

namespace ERPyME.Dominio
{
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        /// <summary>Alícuota de IVA con la que se vendió (se copia del producto al cargarlo en la venta).</summary>
        public decimal AlicuotaIva { get; set; } = Fiscal.AlicuotaGeneral;

        /// <summary>Descuento aplicado al ítem, en porcentaje: es el del cliente al momento de la venta (RN22).</summary>
        public decimal PorcentajeDescuento { get; set; }

        public Producto Producto { get; set; }
        public Venta Venta { get; set; }

        /// <summary>Importe del ítem antes del descuento.</summary>
        public decimal ImporteBruto
        {
            get { return Cantidad * PrecioUnitario; }
        }

        public decimal ImporteDescuento
        {
            get { return Math.Round(ImporteBruto * PorcentajeDescuento / 100m, 2, MidpointRounding.AwayFromZero); }
        }

        /// <summary>Subtotal con el descuento aplicado (precio final, con IVA incluido).</summary>
        public decimal CalcularSubtotal()
        {
            Subtotal = ImporteBruto - ImporteDescuento;
            return Subtotal;
        }

        public void Validar()
        {
            if (Producto == null) throw new ReglaNegocioException("Hay un ítem sin producto.");
            if (Cantidad <= 0) throw new ReglaNegocioException("La cantidad de " + Producto.Nombre + " debe ser mayor que cero.");
            if (PrecioUnitario <= 0) throw new ReglaNegocioException("El precio de " + Producto.Nombre + " debe ser mayor que cero.");
        }
    }
}
