using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Registrar, consultar y anular ventas (descuenta stock y debita la cuenta corriente del cliente).</summary>
    public class ControladorVenta
    {
        public VentaRepository VentaRepository = new VentaRepository();
        public ClienteRepository ClienteRepository = new ClienteRepository();
        public ProductoRepository ProductoRepository = new ProductoRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();
        public ParametroRepository ParametroRepository = new ParametroRepository();

        /// <summary>Parámetro con la condición frente al IVA de la empresa que factura (define si emite A/B o C).</summary>
        public const string ClaveCondicionIvaEmpresa = "EMPRESA_CONDICION_IVA";

        /// <summary>Condición frente al IVA de la empresa (por defecto, Responsable Inscripto).</summary>
        public string CondicionIvaEmpresa()
        {
            string valor = ParametroRepository.ObtenerTexto(ClaveCondicionIvaEmpresa, Fiscal.ResponsableInscripto);
            return Fiscal.CondicionValida(valor) ? valor : Fiscal.ResponsableInscripto;
        }

        public List<Venta> Listar(DateTime? desde, DateTime? hasta, string estado, string texto)
        {
            return VentaRepository.Listar(desde, hasta, estado, texto);
        }

        public Venta Obtener(int idVenta)
        {
            return VentaRepository.ObtenerPorId(idVenta);
        }

        public List<Cliente> Clientes()
        {
            return ClienteRepository.Listar(null, true);
        }

        public List<Producto> Productos(string texto)
        {
            return ProductoRepository.ListarActivos(texto);
        }

        /// <summary>Registra la venta en una transacción: valida stock (RN01), lo descuenta y debita lo no pagado al cliente.</summary>
        public Venta Registrar(Venta venta, decimal entrega)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.VentasRegistrar);
            venta.Usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            venta.Confirmar(entrega);
            return Operacion.EnTransaccion("registrar la venta", () =>
            {
                Cliente cliente = ClienteRepository.ObtenerPorId(venta.Cliente.IdCliente);
                if (!cliente.EstaActivo()) throw new ReglaNegocioException("El cliente está inactivo.");
                if (cliente.PorcentajeDescuento != venta.PorcentajeDescuento)                // RN22
                    throw new ReglaNegocioException("El descuento de " + cliente.Nombre + " cambió mientras se cargaba la venta; volvé a cargarla.");
                venta.Cliente = cliente;
                foreach (DetalleVenta d in venta.Detalles)
                {
                    Producto actual = ProductoRepository.ObtenerPorId(d.Producto.IdProducto);
                    actual.DescontarStock(d.Cantidad);                                   // RN01
                    ProductoRepository.Actualizar(actual);
                    d.Producto = actual;
                    d.AlicuotaIva = actual.AlicuotaIva;
                }
                venta.CalcularImpuestos(CondicionIvaEmpresa());                          // tipo de factura, neto e IVA
                VentaRepository.Guardar(venta);
                if (venta.SaldoPendiente > 0)
                {
                    cliente.CuentaCorriente.RegistrarDebito(venta.SaldoPendiente);
                    ClienteRepository.ActualizarCuenta(cliente.CuentaCorriente);
                }
                AuditoriaRepository.Guardar(new Auditoria("Registrar venta",
                    venta.Numero + " (factura " + venta.TipoFactura + ") a " + cliente.Nombre + " por " + venta.Total.ToString("N2")
                    + (venta.PorcentajeDescuento > 0 ? " con " + venta.PorcentajeDescuento.ToString("0.##") + " % de descuento" : ""), venta.Usuario) { Venta = venta });
                return venta;
            });
        }

        /// <summary>Anula la venta: devuelve el stock y quita de la cuenta corriente el saldo que quedaba pendiente.</summary>
        public void Anular(int idVenta, string motivo)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.VentasAnular);
            if (string.IsNullOrWhiteSpace(motivo)) throw new ReglaNegocioException("Indicá el motivo de la anulación.");
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            Operacion.EnTransaccion("anular la venta", () =>
            {
                Venta venta = VentaRepository.ObtenerPorId(idVenta);
                decimal pendiente = venta.SaldoPendiente;
                venta.Anular();
                foreach (DetalleVenta d in venta.Detalles)
                {
                    d.Producto.AumentarStock(d.Cantidad);
                    ProductoRepository.Actualizar(d.Producto);
                }
                if (pendiente > 0)
                {
                    Cliente cliente = ClienteRepository.ObtenerPorId(venta.Cliente.IdCliente);
                    cliente.CuentaCorriente.RevertirDebito(pendiente);
                    ClienteRepository.ActualizarCuenta(cliente.CuentaCorriente);
                }
                VentaRepository.ActualizarEstado(venta);
                AuditoriaRepository.Guardar(new Auditoria("Anular venta", venta.Numero + ": " + motivo.Trim(), usuario) { Venta = venta });
            });
        }
    }
}
