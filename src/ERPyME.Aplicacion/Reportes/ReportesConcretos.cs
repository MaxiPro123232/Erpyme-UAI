using System;
using System.Data;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    // Patrón Factory (Productos concretos): un reporte por clase. Los de compras (R1 a R3) y el de sesiones (A2) obtienen
    // sus datos con procedimientos almacenados (BD/06_Reportes.sql y BD/03_Auditoria.sql).

    public class ReporteComprasPorProveedor : Reporte
    {
        public ReporteComprasPorProveedor(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.ComprasPorProveedor; } }
        public override string Nombre { get { return "Compras por proveedor"; } }
        public override string Descripcion { get { return "Órdenes emitidas, mercadería recibida, pagos y saldo de cada proveedor"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesComprasProveedor; } }
        public override bool UsaActivos { get { return true; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.ComprasPorProveedor(desde, hasta, soloActivos); }
    }

    /// <summary>R1 – Compras y cumplimiento por proveedor (Anexo G.1).</summary>
    public class ReporteComprasYCumplimiento : Reporte
    {
        public ReporteComprasYCumplimiento(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.ComprasYCumplimiento; } }
        public override string Nombre { get { return "Compras y cumplimiento por proveedor"; } }
        public override string Descripcion { get { return "Participación de cada proveedor, entregas en término, órdenes cumplidas y plazo real frente al pactado"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesCumplimiento; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.ComprasYCumplimiento(desde, hasta); }
    }

    /// <summary>R2 – Antigüedad de la deuda con proveedores, a la fecha de hoy (Anexo G.2).</summary>
    public class ReporteAntiguedadDeuda : Reporte
    {
        public ReporteAntiguedadDeuda(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.AntiguedadDeuda; } }
        public override string Nombre { get { return "Antigüedad de la deuda con proveedores"; } }
        public override string Descripcion { get { return "Saldo de cada proveedor por antigüedad (0-30, 31-60, 61-90 y más de 90 días), vencido y a pagar en 30 días"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesDeuda; } }
        public override bool UsaPeriodo { get { return false; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.AntiguedadDeuda(DateTime.Today); }
    }

    /// <summary>R3 – Reposición sugerida (Anexo G.3).</summary>
    public class ReporteReposicionSugerida : Reporte
    {
        public ReporteReposicionSugerida(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.ReposicionSugerida; } }
        public override string Nombre { get { return "Reposición sugerida"; } }
        public override string Descripcion { get { return "Productos bajo el mínimo: si las órdenes abiertas los cubren o cuánto pedir y a qué proveedor"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesReposicion; } }
        public override bool UsaPeriodo { get { return false; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.ReposicionSugerida(); }
    }

    public class ReporteOrdenesDeCompra : Reporte
    {
        public ReporteOrdenesDeCompra(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.OrdenesDeCompra; } }
        public override string Nombre { get { return "Órdenes de compra"; } }
        public override string Descripcion { get { return "Detalle de las órdenes emitidas en el período"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesOrdenes; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.OrdenesDeCompra(desde, hasta); }
    }

    public class ReporteVentasPorCliente : Reporte
    {
        public ReporteVentasPorCliente(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.VentasPorCliente; } }
        public override string Nombre { get { return "Ventas por cliente"; } }
        public override string Descripcion { get { return "Total vendido, cobrado y pendiente por cliente"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesVentasCliente; } }
        public override bool UsaActivos { get { return true; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.VentasPorCliente(desde, hasta, soloActivos); }
    }

    public class ReporteProductosMasVendidos : Reporte
    {
        public ReporteProductosMasVendidos(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.ProductosMasVendidos; } }
        public override string Nombre { get { return "Productos más vendidos"; } }
        public override string Descripcion { get { return "Unidades e importe vendido por producto"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesProductos; } }
        public override bool UsaActivos { get { return true; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.ProductosMasVendidos(desde, hasta, soloActivos); }
    }

    public class ReporteStockValorizado : Reporte
    {
        public ReporteStockValorizado(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.StockValorizado; } }
        public override string Nombre { get { return "Stock valorizado"; } }
        public override string Descripcion { get { return "Existencias actuales valorizadas a precio de venta"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesStock; } }
        public override bool UsaPeriodo { get { return false; } }
        public override bool UsaActivos { get { return true; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.StockValorizado(soloActivos); }
    }

    public class ReporteSaldosCuentasCorrientes : Reporte
    {
        public ReporteSaldosCuentasCorrientes(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.SaldosCuentasCorrientes; } }
        public override string Nombre { get { return "Saldos de cuentas corrientes"; } }
        public override string Descripcion { get { return "Saldos a cobrar a clientes y a pagar a proveedores"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesSaldos; } }
        public override bool UsaPeriodo { get { return false; } }
        public override bool UsaActivos { get { return true; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.SaldosCuentasCorrientes(soloActivos); }
    }

    /// <summary>A2 – Inicios y cierres de sesión (Anexo F.7).</summary>
    public class ReporteSesiones : Reporte
    {
        public ReporteSesiones(ReporteRepository r) : base(r) { }
        public override TipoReporte Tipo { get { return TipoReporte.Sesiones; } }
        public override string Nombre { get { return "Inicios y cierres de sesión"; } }
        public override string Descripcion { get { return "Cada sesión con su equipo, duración y resultado, incluidos los intentos fallidos"; } }
        public override string Permiso { get { return CatalogoPermisos.ReportesSesiones; } }
        public override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos) { return Repositorio.Sesiones(desde, hasta); }
    }
}
