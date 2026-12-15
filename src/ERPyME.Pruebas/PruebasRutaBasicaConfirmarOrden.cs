using System;
using ERPyME.Dominio;
using ERPyME.Dominio.Estados;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ERPyME.Pruebas
{
    /// <summary>
    /// Prueba de unidad de caja blanca por ruta básica sobre EstadoBorrador.Confirmar (Anexo I.2). La complejidad
    /// ciclomática del método es 10, por lo que se prueba una ruta independiente por caso (C01 a C10). Todas las órdenes
    /// se confirman con un monto límite de aprobación de $ 500.000.
    /// </summary>
    [TestClass]
    public class PruebasRutaBasicaConfirmarOrden
    {
        private const decimal MontoLimite = 500000m;
        private int proximoProducto = 1;

        private static OrdenCompra Orden(Proveedor proveedor)
        {
            return new OrdenCompra { Numero = "OC-PRUEBA", Proveedor = proveedor, FechaEmision = new DateTime(2026, 11, 2) };
        }

        private static Proveedor ProveedorActivo()
        {
            return new Proveedor { IdProveedor = 1, Nombre = "Distribuidora Litoral SA", Estado = true };
        }

        private void Item(OrdenCompra oc, int cantidad, decimal precio)
        {
            int id = proximoProducto++;
            oc.AgregarDetalle(new DetalleOrdenCompra
            {
                Producto = new Producto { IdProducto = id, Nombre = "Producto " + id },
                CantidadPedida = cantidad,
                PrecioUnitario = precio
            });
        }

        private static string Confirmar(OrdenCompra oc)
        {
            oc.Estado.Confirmar(oc, MontoLimite);
            return oc.Estado.ObtenerNombre();
        }

        private static ReglaNegocioException Rechazo(OrdenCompra oc)
        {
            return Assert.ThrowsException<ReglaNegocioException>(() => oc.Estado.Confirmar(oc, MontoLimite));
        }

        [TestMethod, Description("R1: 1-3-16")]
        public void C01_OrdenSinProveedor_RechazaPorRN10()
        {
            OrdenCompra oc = Orden(null);
            StringAssert.Contains(Rechazo(oc).Message, "RN10");
        }

        [TestMethod, Description("R2: 1-2-3-16")]
        public void C02_ProveedorInactivo_RechazaPorRN10()
        {
            Proveedor inactivo = ProveedorActivo();
            inactivo.Estado = false;
            OrdenCompra oc = Orden(inactivo);
            Item(oc, 10, 7000m);
            StringAssert.Contains(Rechazo(oc).Message, "RN10");
        }

        [TestMethod, Description("R3: 1-2-4-5-16")]
        public void C03_OrdenSinItems_Rechaza()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            StringAssert.Contains(Rechazo(oc).Message, "al menos un ítem");
        }

        [TestMethod, Description("R4: 1-2-4-6-7-9-16")]
        public void C04_ItemConCantidadCero_RechazaPorRN12()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            Item(oc, 0, 7000m);
            StringAssert.Contains(Rechazo(oc).Message, "RN12");
        }

        [TestMethod, Description("R5: 1-2-4-6-7-8-9-16")]
        public void C05_ItemConPrecioCero_RechazaPorRN12()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            Item(oc, 10, 0m);
            StringAssert.Contains(Rechazo(oc).Message, "RN12");
        }

        [TestMethod, Description("R6: 1-2-4-6-7-8-6-10-13-15-16")]
        public void C06_TotalMenorAlLimiteSinFecha_QuedaAprobada()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            Item(oc, 10, 7000m);
            Item(oc, 20, 4100m);
            Assert.AreEqual(152000m, oc.CalcularTotal());
            Assert.AreEqual("APROBADA", Confirmar(oc));
        }

        [TestMethod, Description("R7: 1-2-4-6-7-8-6-10-13-14-16")]
        public void C07_TotalMayorAlLimite_QuedaPendienteDeAprobacion()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            Item(oc, 8, 185000m);
            Assert.AreEqual(1480000m, oc.CalcularTotal());
            Assert.AreEqual("PENDIENTE_APROBACION", Confirmar(oc));
        }

        [TestMethod, Description("R8: 1-2-4-6-7-8-6-10-11-13-15-16")]
        public void C08_FechaDeEntregaPosterior_QuedaAprobada()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            oc.FechaEntregaEsperada = new DateTime(2026, 11, 12);
            Item(oc, 10, 7000m);
            Assert.AreEqual(70000m, oc.CalcularTotal());
            Assert.AreEqual("APROBADA", Confirmar(oc));
        }

        [TestMethod, Description("R9: 1-2-4-6-7-8-6-10-11-12-16")]
        public void C09_FechaDeEntregaAnteriorALaEmision_Rechaza()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            oc.FechaEntregaEsperada = new DateTime(2026, 10, 30);
            Item(oc, 10, 7000m);
            StringAssert.Contains(Rechazo(oc).Message, "fecha de entrega no puede ser anterior");
        }

        [TestMethod, Description("R10: 1-2-4-6-7-8-6-7-9-16")]
        public void C10_SegundoItemConCantidadCero_RechazaYQuedaEnBorrador()
        {
            OrdenCompra oc = Orden(ProveedorActivo());
            Item(oc, 10, 7000m);
            Item(oc, 0, 4100m);
            ReglaNegocioException ex = Rechazo(oc);
            StringAssert.Contains(ex.Message, "RN12");
            StringAssert.Contains(ex.Message, "Producto 2");
            Assert.IsInstanceOfType(oc.Estado, typeof(EstadoBorrador));
        }
    }
}
