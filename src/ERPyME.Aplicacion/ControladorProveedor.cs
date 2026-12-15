using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>CU12 - Gestionar proveedores (incluye los productos que provee cada proveedor).</summary>
    public class ControladorProveedor
    {
        public ProveedorRepository ProveedorRepository = new ProveedorRepository();
        public ProductoRepository ProductoRepository = new ProductoRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<Proveedor> Listar(string texto, bool? activos = null)
        {
            return ProveedorRepository.Listar(texto, activos);
        }

        public Proveedor Obtener(int idProveedor)
        {
            return ProveedorRepository.ObtenerPorId(idProveedor);
        }

        public Proveedor Nuevo()
        {
            return new Proveedor { Codigo = ProveedorRepository.ProximoCodigo(), Estado = true, CondicionPago = "30 días", CondicionIva = "Responsable Inscripto" };
        }

        public List<Producto> ProductosDisponibles()
        {
            return ProductoRepository.ListarActivos(null);
        }

        public void Guardar(Proveedor proveedor)
        {
            proveedor = ControlPermisos.Abm(proveedor, proveedor.IdProveedor == 0, CatalogoPermisos.ProveedoresAgregar, CatalogoPermisos.ProveedoresModificar,
                CatalogoPermisos.ProveedoresDesactivar, () => ProveedorRepository.ObtenerPorId(proveedor.IdProveedor), p => p.Estado, (p, e) => p.Estado = e);
            proveedor.Validar();
            Operacion.EnTransaccion("guardar el proveedor", () =>
            {
                if (ProveedorRepository.Existe("codigo", proveedor.Codigo, proveedor.IdProveedor))
                    throw new ReglaNegocioException("Ya existe un proveedor con el código " + proveedor.Codigo + ".");
                if (ProveedorRepository.Existe("cuit", proveedor.Cuit, proveedor.IdProveedor))
                    throw new ReglaNegocioException("Ya existe un proveedor con el CUIT " + proveedor.Cuit + " (RN20).");
                if (proveedor.IdProveedor != 0 && !proveedor.Estado && ProveedorRepository.TieneOrdenesAbiertas(proveedor.IdProveedor))
                    throw new ReglaNegocioException("El proveedor tiene órdenes de compra abiertas y no puede desactivarse (RN21).");
                bool esAlta = proveedor.IdProveedor == 0;
                ProveedorRepository.Guardar(proveedor);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de proveedor" : "Modificar proveedor",
                    proveedor.Codigo + " - " + proveedor.Nombre, Sesion.ObtenerInstancia().ObtenerUsuario()));
            });
        }
    }
}
