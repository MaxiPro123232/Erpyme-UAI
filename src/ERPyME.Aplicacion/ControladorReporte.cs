using System;
using System.Collections.Generic;
using System.Data;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Generar reportes de compras, ventas, stock y cuentas corrientes.</summary>
    public class ControladorReporte
    {
        public ReporteRepository ReporteRepository = new ReporteRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();
        public ClienteRepository ClienteRepository = new ClienteRepository();

        /// <summary>Reportes que puede ver el usuario de la sesión según sus permisos.</summary>
        public List<Reporte> Disponibles()
        {
            // Patrón Factory: el controlador no conoce las clases concretas de los reportes
            List<Reporte> todos = FabricaReportes.CrearTodos(ReporteRepository);
            Sesion sesion = Sesion.ObtenerInstancia();
            return todos.FindAll(r => sesion.TienePermiso(r.Permiso));
        }

        /// <summary>Clientes para elegir en los reportes de un cliente (activos e inactivos: los inactivos también tienen historia).</summary>
        public List<Cliente> Clientes()
        {
            return ClienteRepository.Listar(null, null);
        }

        public DataTable Generar(Reporte reporte, DateTime desde, DateTime hasta, bool soloActivos, Cliente cliente = null)
        {
            Sesion.ObtenerInstancia().Exigir(reporte.Permiso);
            ReporteDeCliente deCliente = reporte as ReporteDeCliente;
            if (deCliente != null) deCliente.Cliente = cliente;
            if (reporte.UsaPeriodo && desde.Date > hasta.Date)
                throw new ReglaNegocioException("La fecha desde no puede ser posterior a la fecha hasta.");
            DataTable tabla = reporte.Generar(desde.Date, hasta.Date, soloActivos);
            AuditoriaRepository.Guardar(new Auditoria("Generar reporte",
                reporte.Nombre + " - " + DescribirFiltros(reporte, desde, hasta, soloActivos), Sesion.ObtenerInstancia().ObtenerUsuario()));
            return tabla;
        }

        /// <summary>A1 – Trazabilidad de una orden de compra: cada cambio de la orden y sus renglones con el valor anterior y el nuevo.</summary>
        public DataTable TrazabilidadOrden(string numero)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.Auditoria);
            return ReporteRepository.TrazabilidadOrden(numero);
        }

        /// <summary>
        /// Texto con todos los filtros usados (se muestra en pantalla, se imprime en el encabezado y queda en la auditoría),
        /// por ejemplo "Período 01/01/2026 al 02/12/2026 · Solo activos".
        /// </summary>
        public static string DescribirFiltros(Reporte reporte, DateTime desde, DateTime hasta, bool soloActivos)
        {
            string texto = reporte.UsaPeriodo
                ? "Período " + desde.ToString("dd/MM/yyyy") + " al " + hasta.ToString("dd/MM/yyyy")
                : "Situación al " + DateTime.Today.ToString("dd/MM/yyyy");
            if (reporte.UsaActivos) texto += " · " + (soloActivos ? "Solo activos" : "Activos e inactivos");
            ReporteDeCliente deCliente = reporte as ReporteDeCliente;
            if (deCliente != null && deCliente.Cliente != null)
                texto = "Cliente " + deCliente.Cliente.Codigo + " - " + deCliente.Cliente.Nombre + " · " + texto;
            return texto;
        }
    }
}
