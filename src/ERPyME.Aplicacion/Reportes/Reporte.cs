using System;
using System.Data;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Patrón Factory (Producto): un reporte del sistema. Cada reporte concreto sabe qué filtros usa, qué permiso exige y
    /// cómo obtener sus datos; quien lo usa (ControladorReporte y la pantalla de reportes) no conoce las clases concretas
    /// porque los pide a <see cref="FabricaReportes"/> según el tipo.
    /// </summary>
    public abstract class Reporte
    {
        protected readonly ReporteRepository Repositorio;

        protected Reporte(ReporteRepository repositorio)
        {
            Repositorio = repositorio;
        }

        public abstract TipoReporte Tipo { get; }
        public abstract string Nombre { get; }
        public abstract string Descripcion { get; }

        /// <summary>Código del permiso que hay que tener para ver el reporte.</summary>
        public abstract string Permiso { get; }

        /// <summary>El reporte se pide para un período (desde – hasta); si no, muestra la situación actual.</summary>
        public virtual bool UsaPeriodo
        {
            get { return true; }
        }

        /// <summary>El reporte lista proveedores, clientes o productos y se puede pedir solo con los activos o con todos.</summary>
        public virtual bool UsaActivos
        {
            get { return false; }
        }

        /// <summary>El reporte se pide para un cliente en particular (ver <see cref="ReporteDeCliente"/>).</summary>
        public virtual bool UsaCliente
        {
            get { return false; }
        }

        /// <summary>Obtiene los datos del reporte con los filtros elegidos.</summary>
        public abstract DataTable Generar(DateTime desde, DateTime hasta, bool soloActivos);

        public override string ToString()
        {
            return Nombre;
        }
    }
}
