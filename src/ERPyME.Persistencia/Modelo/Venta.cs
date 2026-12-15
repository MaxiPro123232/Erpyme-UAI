using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla ventas (iteración 1).</summary>
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string FormaPago { get; set; }
        public decimal ImportePagado { get; set; }
        public string TipoFactura { get; set; }
        public decimal? ImporteNeto { get; set; }
        public decimal? ImporteIva { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal ImporteDescuento { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
    }
}
