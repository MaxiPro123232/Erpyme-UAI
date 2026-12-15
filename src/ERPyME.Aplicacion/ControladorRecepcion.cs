using System;
using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Caso de uso core CU19 - Registrar recepción de mercadería.</summary>
    public class ControladorRecepcion
    {
        public OrdenCompraRepository OrdenCompraRepository = new OrdenCompraRepository();
        public RecepcionRepository RecepcionRepository = new RecepcionRepository();
        public ProductoRepository ProductoRepository = new ProductoRepository();
        public CtaCteProveedorRepository CtaCteProveedorRepository = new CtaCteProveedorRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<OrdenCompra> ListarOrdenesPendientes()
        {
            return OrdenCompraRepository.ObtenerPorEstados(new List<string> { "ENVIADA", "RECIBIDA_PARCIAL" });
        }

        public List<DetalleOrdenCompra> ObtenerDetallePendiente(int idOrden)
        {
            return OrdenCompraRepository.ObtenerPorId(idOrden).ObtenerDetallesPendientes();
        }

        public Recepcion RegistrarRecepcion(int idOrden, string remito, string tipoComprobante,
                                            string numeroComprobante, DateTime fecha, List<ItemRecepcion> items,
                                            string observaciones = null)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.RecepcionRegistrar);
            ValidarDatos(remito, fecha, items);
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            try
            {
                bd.IniciarTransaccion();                                                       // RNF16
                OrdenCompra oc = OrdenCompraRepository.ObtenerPorId(idOrden);
                if (!oc.PuedeRecibir())                                                        // RN14
                    throw new ReglaNegocioException("La orden " + oc.Numero + " no admite recepciones (RN14).");
                foreach (ItemRecepcion item in items)                                          // RN15
                {
                    DetalleOrdenCompra det = oc.BuscarDetalle(item.IdDetalleOrden);
                    if (item.CantidadRecibida > det.ObtenerPendiente())
                        throw new ReglaNegocioException("Cantidad mayor a la pendiente para " + det.Producto.Nombre + " (RN15).");
                }
                if (!string.IsNullOrWhiteSpace(numeroComprobante)
                    && RecepcionRepository.ExisteComprobante(oc.Proveedor.IdProveedor, tipoComprobante, numeroComprobante.Trim()))
                    throw new ReglaNegocioException("El comprobante " + tipoComprobante + " " + numeroComprobante + " ya fue registrado para este proveedor.");
                Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
                Recepcion rec = new Recepcion(oc, remito.Trim(), tipoComprobante,
                    string.IsNullOrWhiteSpace(numeroComprobante) ? null : numeroComprobante.Trim(), fecha, usuario);
                foreach (ItemRecepcion item in items.Where(i => i.CantidadRecibida > 0))
                {
                    DetalleOrdenCompra det = oc.BuscarDetalle(item.IdDetalleOrden);
                    rec.AgregarDetalle(det, item.CantidadRecibida);
                    det.RegistrarRecibido(item.CantidadRecibida);
                    Producto pro = ProductoRepository.ObtenerPorId(det.Producto.IdProducto);
                    pro.AumentarStock(item.CantidadRecibida);                                  // RN02
                    ProductoRepository.Actualizar(pro);
                    det.Producto = pro;
                }
                rec.Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
                rec.CalcularImporte();
                RecepcionRepository.Guardar(rec);
                oc.Recepciones.Add(rec);
                if (rec.TieneComprobante())                                                    // RN18
                {
                    CuentaCorrienteProveedor ccp = CtaCteProveedorRepository.ObtenerPorProveedor(oc.Proveedor.IdProveedor);
                    ccp.RegistrarDebito(rec.Importe, rec);
                    CtaCteProveedorRepository.Actualizar(ccp);
                }
                oc.ActualizarEstadoPorRecepcion();                                             // RN16 (State)
                OrdenCompraRepository.Actualizar(oc);
                Auditoria aud = new Auditoria("Registrar recepción", rec.Numero + " de la orden " + oc.Numero, usuario);
                aud.OrdenCompra = oc;
                aud.Recepcion = rec;
                AuditoriaRepository.Guardar(aud);
                bd.ConfirmarTransaccion();
                return rec;
            }
            catch (ReglaNegocioException)
            {
                bd.RevertirTransaccion();
                throw;
            }
            catch (Exception ex)
            {
                bd.RevertirTransaccion();                                                      // RNF16
                throw new ApplicationException("No se registró la recepción: " + ex.Message, ex);
            }
        }

        public List<Recepcion> ListarSinComprobante()
        {
            return RecepcionRepository.ListarSinComprobante();
        }

        /// <summary>Carga la factura de una recepción registrada sin comprobante y debita su importe al proveedor (RN18).</summary>
        public void CargarComprobante(Recepcion rec, string tipoComprobante, string numeroComprobante)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.CuentaCorrienteComprobantes);
            if (string.IsNullOrWhiteSpace(tipoComprobante) || string.IsNullOrWhiteSpace(numeroComprobante))
                throw new ReglaNegocioException("Indicá el tipo y el número del comprobante.");
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            Operacion.EnTransaccion("cargar el comprobante", () =>
            {
                int idProveedor = rec.OrdenCompra.Proveedor.IdProveedor;
                if (RecepcionRepository.ExisteComprobante(idProveedor, tipoComprobante, numeroComprobante.Trim()))
                    throw new ReglaNegocioException("El comprobante " + tipoComprobante + " " + numeroComprobante + " ya fue registrado para este proveedor.");
                rec.TipoComprobante = tipoComprobante;
                rec.NumeroComprobante = numeroComprobante.Trim();
                RecepcionRepository.RegistrarComprobante(rec);
                CuentaCorrienteProveedor ccp = CtaCteProveedorRepository.ObtenerPorProveedor(idProveedor);
                ccp.RegistrarDebito(rec.Importe, rec);                                          // RN18
                CtaCteProveedorRepository.Actualizar(ccp);
                AuditoriaRepository.Guardar(new Auditoria("Cargar comprobante de recepción",
                    rec.Numero + " - " + rec.ComprobanteCompleto + " por " + rec.Importe.ToString("N2"), usuario) { Recepcion = rec, OrdenCompra = rec.OrdenCompra });
            });
        }

        private void ValidarDatos(string remito, DateTime fecha, List<ItemRecepcion> items)
        {
            if (string.IsNullOrWhiteSpace(remito))
                throw new ReglaNegocioException("El número de remito es obligatorio.");
            if (fecha.Date > DateTime.Today)
                throw new ReglaNegocioException("La fecha de recepción no puede ser posterior a hoy.");
            if (items.Any(i => i.CantidadRecibida < 0))
                throw new ReglaNegocioException("Las cantidades recibidas no pueden ser negativas.");
            if (!items.Any(i => i.CantidadRecibida > 0))
                throw new ReglaNegocioException("Debe recibir al menos un producto.");
        }
    }
}
