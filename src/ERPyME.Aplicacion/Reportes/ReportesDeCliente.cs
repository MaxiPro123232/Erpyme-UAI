using System;
using System.Data;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Reporte que se pide para un cliente en particular: además del período, quien lo genera elige el cliente.
    /// Lo pueden ver quienes tienen el permiso de "Ventas por cliente".
    /// </summary>
    public abstract class ReporteDeCliente : Reporte
    {
        protected ReporteDeCliente(ReporteRepository repositorio) : base(repositorio) { }

        /// <summary>Cliente elegido en la pantalla (lo asigna <see cref="ControladorReporte.Generar"/>).</summary>
        public Cliente Cliente { get; set; }

        public override bool UsaCliente
        {
            get { return true; }
        }

        public override string Permiso
        {
            get { return CatalogoPermisos.ReportesVentasCliente; }
        }

        public sealed override DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos)
        {
            if (Cliente == null) throw new ReglaNegocioException("Elegí el cliente del reporte.");
            return GenerarPara(Cliente.IdCliente, desde, hasta);
        }

        protected abstract DataTable GenerarPara(int idCliente, DateTime desde, DateTime hasta);
    }

    public class ReporteVentasDeUnCliente : ReporteDeCliente
    {
        public ReporteVentasDeUnCliente(ReporteRepository repositorio) : base(repositorio) { }

        public override TipoReporte Tipo { get { return TipoReporte.VentasDeUnCliente; } }
        public override string Nombre { get { return "Ventas de un cliente"; } }
        public override string Descripcion { get { return "Cada venta del cliente con su descuento, lo cobrado y lo pendiente"; } }
        protected override DataTable GenerarPara(int idCliente, DateTime desde, DateTime hasta) { return Repositorio.VentasDeCliente(idCliente, desde, hasta); }
    }

    public class ReporteProductosDeUnCliente : ReporteDeCliente
    {
        public ReporteProductosDeUnCliente(ReporteRepository repositorio) : base(repositorio) { }

        public override TipoReporte Tipo { get { return TipoReporte.ProductosDeUnCliente; } }
        public override string Nombre { get { return "Productos comprados por un cliente"; } }
        public override string Descripcion { get { return "Qué compró el cliente: unidades, importe y fecha de la última compra de cada producto"; } }
        protected override DataTable GenerarPara(int idCliente, DateTime desde, DateTime hasta) { return Repositorio.ProductosDeCliente(idCliente, desde, hasta); }
    }
}
