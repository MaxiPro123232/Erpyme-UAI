using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>CU17 - Gestionar órdenes de compra y CU18 - Aprobar orden de compra.</summary>
    public class ControladorOrdenCompra
    {
        public OrdenCompraRepository OrdenCompraRepository = new OrdenCompraRepository();
        public ProveedorRepository ProveedorRepository = new ProveedorRepository();
        public ParametroRepository ParametroRepository = new ParametroRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<OrdenCompra> Listar(string estado, string texto)
        {
            return OrdenCompraRepository.Listar(estado, texto);
        }

        public OrdenCompra Obtener(int idOrden)
        {
            return OrdenCompraRepository.ObtenerPorId(idOrden);
        }

        public List<Proveedor> ProveedoresActivos()
        {
            return ProveedorRepository.Listar(null, true);                            // RN10
        }

        public List<ProductoProveedor> ProductosDelProveedor(int idProveedor)
        {
            return ProveedorRepository.ProductosDelProveedor(idProveedor);            // RN11
        }

        public decimal ObtenerMontoLimite()
        {
            return ParametroRepository.ObtenerDecimal("MONTO_LIMITE_APROBACION", 500000m);
        }

        /// <summary>Registra la orden. Si confirmar es true pasa a Aprobada o a Pendiente de aprobación según el monto.</summary>
        public OrdenCompra Registrar(OrdenCompra oc, bool confirmar)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasCrear);
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            oc.Emisor = usuario;
            oc.FechaEmision = DateTime.Today;
            if (confirmar) oc.Estado.Confirmar(oc, ObtenerMontoLimite());
            return Operacion.EnTransaccion("registrar la orden de compra", () =>
            {
                OrdenCompraRepository.Guardar(oc);
                AuditoriaRepository.Guardar(new Auditoria(confirmar ? "Confirmar orden de compra" : "Guardar borrador de orden",
                    oc.Numero + " - " + oc.Proveedor.Nombre + " (" + oc.Estado.ObtenerNombre() + ")", usuario) { OrdenCompra = oc });
                return oc;
            });
        }

        /// <summary>Modifica una orden en borrador (proveedor, entrega, observaciones e ítems) y opcionalmente la confirma.</summary>
        public OrdenCompra Modificar(OrdenCompra oc, bool confirmar)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasCrear);
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            OrdenCompra actual = OrdenCompraRepository.ObtenerPorId(oc.IdOrdenCompra);
            if (actual.Estado.ObtenerNombre() != "BORRADOR")
                throw new ReglaNegocioException("La orden " + actual.Numero + " ya no está en borrador y no puede modificarse.");
            oc.Numero = actual.Numero;
            oc.Emisor = actual.Emisor;
            oc.FechaEmision = actual.FechaEmision;
            oc.Estado = actual.Estado;
            if (confirmar) oc.Estado.Confirmar(oc, ObtenerMontoLimite());
            return Operacion.EnTransaccion("modificar la orden de compra", () =>
            {
                OrdenCompraRepository.ReemplazarBorrador(oc);
                AuditoriaRepository.Guardar(new Auditoria(confirmar ? "Confirmar orden de compra" : "Modificar borrador de orden",
                    oc.Numero + " - " + oc.Proveedor.Nombre + " (" + oc.Estado.ObtenerNombre() + ")", usuario) { OrdenCompra = oc });
                return oc;
            });
        }

        public OrdenCompra Confirmar(int idOrden)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasCrear);
            return Cambiar(idOrden, "Confirmar orden de compra", oc => oc.Estado.Confirmar(oc, ObtenerMontoLimite()));
        }

        public OrdenCompra Aprobar(int idOrden)                                           // CU18
        {
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            if (!usuario.TienePermiso(CatalogoPermisos.ComprasAprobar))
                throw new ReglaNegocioException("No tenés permiso para aprobar órdenes de compra.");
            return Cambiar(idOrden, "Aprobar orden de compra", oc => oc.Estado.Aprobar(oc, usuario));
        }

        public OrdenCompra Rechazar(int idOrden, string motivo)                           // CU18
        {
            if (!Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.ComprasAprobar))
                throw new ReglaNegocioException("No tenés permiso para rechazar órdenes de compra.");
            return Cambiar(idOrden, "Rechazar orden de compra", oc => oc.Estado.Rechazar(oc, motivo));
        }

        public OrdenCompra Enviar(int idOrden)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasEnviar);
            return Cambiar(idOrden, "Enviar orden de compra", oc => oc.Estado.Enviar(oc));
        }

        public OrdenCompra Anular(int idOrden, string motivo)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasAnular);
            return Cambiar(idOrden, "Anular orden de compra", oc => oc.Estado.Anular(oc, motivo));
        }

        public OrdenCompra CerrarConFaltante(int idOrden, string motivo)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ComprasCerrar);
            return Cambiar(idOrden, "Cerrar orden con faltante", oc => oc.Estado.Cerrar(oc, motivo));
        }

        /// <summary>Aplica una transición del patrón State, la guarda y la audita.</summary>
        private OrdenCompra Cambiar(int idOrden, string accion, Action<OrdenCompra> transicion)
        {
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            return Operacion.EnTransaccion(accion.ToLower(), () =>
            {
                OrdenCompra oc = OrdenCompraRepository.ObtenerPorId(idOrden);
                transicion(oc);
                OrdenCompraRepository.Actualizar(oc);
                string detalle = oc.Numero + " → " + oc.Estado.ObtenerNombre() + (string.IsNullOrEmpty(oc.Motivo) ? "" : ": " + oc.Motivo);
                AuditoriaRepository.Guardar(new Auditoria(accion, detalle, usuario) { OrdenCompra = oc });
                return oc;
            });
        }
    }
}
