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

        public Producto Producto { get; set; }
        public Venta Venta { get; set; }

        public decimal CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;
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
