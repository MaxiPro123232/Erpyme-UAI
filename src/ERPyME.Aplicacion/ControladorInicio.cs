using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    public class IndicadoresInicio
    {
        public int OrdenesPendientesAprobacion { get; set; }
        public int OrdenesPorRecibir { get; set; }
        public int ProductosBajoMinimo { get; set; }
        public decimal DeudaProveedores { get; set; }
        public List<Auditoria> UltimasAcciones { get; set; }
    }

    public class ControladorInicio
    {
        public OrdenCompraRepository OrdenCompraRepository = new OrdenCompraRepository();
        public ProductoRepository ProductoRepository = new ProductoRepository();
        public CtaCteProveedorRepository CtaCteProveedorRepository = new CtaCteProveedorRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public IndicadoresInicio ObtenerIndicadores()
        {
            return new IndicadoresInicio
            {
                OrdenesPendientesAprobacion = OrdenCompraRepository.ContarPorEstados("PENDIENTE_APROBACION"),
                OrdenesPorRecibir = OrdenCompraRepository.ContarPorEstados("ENVIADA", "RECIBIDA_PARCIAL"),
                ProductosBajoMinimo = ProductoRepository.ContarBajoMinimo(),
                DeudaProveedores = CtaCteProveedorRepository.DeudaTotal(),
                UltimasAcciones = AuditoriaRepository.ListarRecientes(8)
            };
        }
    }
}
