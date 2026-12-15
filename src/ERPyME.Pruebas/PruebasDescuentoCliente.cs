using System.Collections.Generic;
using System.Globalization;
using ERPyME.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ERPyME.Pruebas
{
    /// <summary>Descuento por cliente (RN22): valores límite del porcentaje y su efecto en el total y el IVA de la venta.</summary>
    [TestClass]
    public class PruebasDescuentoCliente
    {
        private static Cliente ClienteValido(decimal descuento)
        {
            return new Cliente
            {
                Codigo = "CLI001",
                Nombre = "Comercial Centro SRL",
                Cuit = "30-70444555-1",
                CondicionIva = Fiscal.ResponsableInscripto,
                PorcentajeDescuento = descuento
            };
        }

        /// <summary>Porcentaje de descuento del cliente (RN22). Casos DC1 a DC6.</summary>
        [DataTestMethod]
        [DataRow("DC1", "-0.01", false)]
        [DataRow("DC2", "0", true)]
        [DataRow("DC3", "0.01", true)]
        [DataRow("DC4", "15", true)]
        [DataRow("DC5", "99.99", true)]
        [DataRow("DC6", "100", false)]
        public void PorcentajeDescuento_RN22(string caso, string texto, bool acepta)
        {
            Cliente cliente = ClienteValido(decimal.Parse(texto, CultureInfo.InvariantCulture));
            if (acepta) cliente.Validar();
            else Assert.ThrowsException<ReglaNegocioException>(() => cliente.Validar(), caso);
        }

        [TestMethod]
        public void VentaAplicaElDescuentoDelClienteEnCadaItem()
        {
            Venta venta = new Venta
            {
                Cliente = ClienteValido(10m),
                FormaPago = "Efectivo",
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { Producto = new Producto { IdProducto = 1, Nombre = "Teclado" }, Cantidad = 2, PrecioUnitario = 12100m },
                    new DetalleVenta { Producto = new Producto { IdProducto = 2, Nombre = "Libro" }, Cantidad = 1, PrecioUnitario = 1105m, AlicuotaIva = 10.5m }
                }
            };

            venta.Confirmar(0);

            Assert.AreEqual(10m, venta.PorcentajeDescuento);
            Assert.AreEqual(25305m, venta.TotalSinDescuento);
            Assert.AreEqual(2530.5m, venta.ImporteDescuento);
            Assert.AreEqual(22774.5m, venta.Total);
            Assert.AreEqual(22774.5m, venta.ImportePagado);

            // El IVA se calcula sobre los importes ya descontados: 21.780 al 21 % y 994,50 al 10,5 %
            venta.CalcularImpuestos(Fiscal.ResponsableInscripto);
            Assert.AreEqual(18000m + 900m, venta.ImporteNeto);
            Assert.AreEqual(3780m + 94.5m, venta.ImporteIva);
        }

        [TestMethod]
        public void ClienteSinDescuentoNoCambiaElTotal()
        {
            Venta venta = new Venta
            {
                Cliente = ClienteValido(0m),
                FormaPago = "Efectivo",
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { Producto = new Producto { IdProducto = 1, Nombre = "Mouse" }, Cantidad = 3, PrecioUnitario = 3333.33m }
                }
            };

            venta.Confirmar(0);

            Assert.AreEqual(0m, venta.ImporteDescuento);
            Assert.AreEqual(9999.99m, venta.Total);
        }
    }
}
