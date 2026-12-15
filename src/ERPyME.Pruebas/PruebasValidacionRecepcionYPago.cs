using ERPyME.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ERPyME.Pruebas
{
    /// <summary>
    /// Pruebas de validación de caja negra por partición equivalente y análisis de valores límite (Anexo I.3).
    /// Un método por regla y un conjunto de datos (DataRow) por caso.
    /// </summary>
    [TestClass]
    public class PruebasValidacionRecepcionYPago
    {
        /// <summary>CU19 – Cantidad recibida de un renglón con 20 unidades pendientes (RN15). Casos CR1 a CR7.</summary>
        [DataTestMethod]
        [DataRow("CR1", -1, false)]
        [DataRow("CR2", 0, false)]
        [DataRow("CR3", 1, true)]
        [DataRow("CR4", 10, true)]
        [DataRow("CR5", 19, true)]
        [DataRow("CR6", 20, true)]
        [DataRow("CR7", 21, false)]
        public void CantidadRecibida_RN15(string caso, int cantidad, bool acepta)
        {
            DetalleOrdenCompra detalle = new DetalleOrdenCompra
            {
                Producto = new Producto { IdProducto = 1, Nombre = "Teclado USB" },
                CantidadPedida = 20,
                PrecioUnitario = 7000m
            };
            Assert.AreEqual(20, detalle.ObtenerPendiente());

            if (acepta)
            {
                detalle.RegistrarRecibido(cantidad);
                Assert.AreEqual(cantidad, detalle.CantidadRecibida, caso);
                Assert.AreEqual(20 - cantidad, detalle.ObtenerPendiente(), caso);
            }
            else
            {
                Assert.ThrowsException<ReglaNegocioException>(() => detalle.RegistrarRecibido(cantidad), caso);
                Assert.AreEqual(0, detalle.CantidadRecibida, caso + ": no debe cambiar la cantidad recibida");
            }
        }

        /// <summary>CU20 – Importe de un pago a un proveedor con saldo de $ 132.500,00 (RN19 y RNF17). Casos IP1 a IP8.</summary>
        [DataTestMethod]
        [DataRow("IP1", "-1", false)]
        [DataRow("IP2", "0", false)]
        [DataRow("IP3", "0.01", true)]
        [DataRow("IP4", "100000", true)]
        [DataRow("IP5", "132499.99", true)]
        [DataRow("IP6", "132500.00", true)]
        [DataRow("IP7", "132500.01", false)]
        [DataRow("IP8", "100.005", false)]
        public void ImportePagoProveedor_RN19_RNF17(string caso, string texto, bool acepta)
        {
            // DataRow no admite decimal: el importe se pasa como texto con punto decimal
            decimal importe = decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture);
            Proveedor proveedor = new Proveedor { IdProveedor = 1, Nombre = "Distribuidora Litoral SA", Estado = true };
            CuentaCorrienteProveedor cuenta = new CuentaCorrienteProveedor { Proveedor = proveedor, SaldoAnterior = 132500m, SaldoActual = 132500m };
            PagoProveedor pago = new PagoProveedor { Numero = "PP-PRUEBA", Proveedor = proveedor, Importe = importe, FormaPago = "Efectivo" };

            if (acepta)
            {
                pago.Validar();
                cuenta.RegistrarCredito(importe, pago);
                Assert.AreEqual(132500m - importe, cuenta.SaldoActual, caso);
            }
            else
            {
                Assert.ThrowsException<ReglaNegocioException>(() =>
                {
                    pago.Validar();
                    cuenta.RegistrarCredito(importe, pago);
                }, caso);
                Assert.AreEqual(132500m, cuenta.SaldoActual, caso + ": el saldo no debe cambiar");
            }
        }
    }
}
