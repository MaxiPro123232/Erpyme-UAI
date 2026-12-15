using System;
using System.Collections.Generic;
using System.Linq;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Patrón Factory (Fábrica): centraliza la creación de los reportes de ventas, stock, compras y auditoría según el tipo
    /// solicitado y desacopla al código cliente de las clases concretas. Para agregar un reporte nuevo alcanza con crear
    /// su clase, sumar su tipo a <see cref="TipoReporte"/> y un caso en <see cref="Crear"/>.
    /// </summary>
    public static class FabricaReportes
    {
        public static Reporte Crear(TipoReporte tipo, ReporteRepository repositorio)
        {
            switch (tipo)
            {
                case TipoReporte.ComprasPorProveedor: return new ReporteComprasPorProveedor(repositorio);
                case TipoReporte.ComprasYCumplimiento: return new ReporteComprasYCumplimiento(repositorio);
                case TipoReporte.AntiguedadDeuda: return new ReporteAntiguedadDeuda(repositorio);
                case TipoReporte.ReposicionSugerida: return new ReporteReposicionSugerida(repositorio);
                case TipoReporte.OrdenesDeCompra: return new ReporteOrdenesDeCompra(repositorio);
                case TipoReporte.VentasPorCliente: return new ReporteVentasPorCliente(repositorio);
                case TipoReporte.VentasDeUnCliente: return new ReporteVentasDeUnCliente(repositorio);
                case TipoReporte.ProductosDeUnCliente: return new ReporteProductosDeUnCliente(repositorio);
                case TipoReporte.ProductosMasVendidos: return new ReporteProductosMasVendidos(repositorio);
                case TipoReporte.StockValorizado: return new ReporteStockValorizado(repositorio);
                case TipoReporte.SaldosCuentasCorrientes: return new ReporteSaldosCuentasCorrientes(repositorio);
                case TipoReporte.Sesiones: return new ReporteSesiones(repositorio);
                default: throw new ArgumentException("Tipo de reporte desconocido: " + tipo);
            }
        }

        /// <summary>Un reporte de cada tipo, en el orden en que se ofrecen.</summary>
        public static List<Reporte> CrearTodos(ReporteRepository repositorio)
        {
            return Enum.GetValues(typeof(TipoReporte)).Cast<TipoReporte>().Select(t => Crear(t, repositorio)).ToList();
        }
    }
}
