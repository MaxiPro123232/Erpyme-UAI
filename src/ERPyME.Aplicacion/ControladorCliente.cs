using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Gestionar clientes y su cuenta corriente (cobros).</summary>
    public class ControladorCliente
    {
        public ClienteRepository ClienteRepository = new ClienteRepository();
        public VentaRepository VentaRepository = new VentaRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<Cliente> Listar(string texto, bool? activos = null)
        {
            return ClienteRepository.Listar(texto, activos);
        }

        public List<Cliente> ListarActivos()
        {
            return ClienteRepository.Listar(null, true);
        }

        public Cliente Obtener(int idCliente)
        {
            return ClienteRepository.ObtenerPorId(idCliente);
        }

        public Cliente Nuevo()
        {
            return new Cliente { Codigo = ClienteRepository.ProximoCodigo(), Estado = true };
        }

        public List<Venta> VentasPendientes(int idCliente)
        {
            return VentaRepository.PendientesDeCliente(idCliente);
        }

        public List<PagoCliente> Cobros(Cliente cliente)
        {
            return ClienteRepository.Cobros(cliente.CuentaCorriente.IdCuenta);
        }

        public void Guardar(Cliente cliente)
        {
            cliente = ControlPermisos.Abm(cliente, cliente.IdCliente == 0, CatalogoPermisos.ClientesAgregar, CatalogoPermisos.ClientesModificar,
                CatalogoPermisos.ClientesDesactivar, () => ClienteRepository.ObtenerPorId(cliente.IdCliente), c => c.Estado, (c, e) => c.Estado = e);
            cliente.Validar();
            Operacion.EnTransaccion("guardar el cliente", () =>
            {
                if (ClienteRepository.Existe("codigo", cliente.Codigo, cliente.IdCliente))
                    throw new ReglaNegocioException("Ya existe un cliente con el código " + cliente.Codigo + ".");
                if (ClienteRepository.Existe("cuit", cliente.Cuit, cliente.IdCliente))
                    throw new ReglaNegocioException("Ya existe un cliente con el CUIT " + cliente.Cuit + ".");
                if (cliente.IdCliente != 0 && !cliente.Estado && ClienteRepository.ObtenerPorId(cliente.IdCliente).CuentaCorriente.SaldoActual > 0)
                    throw new ReglaNegocioException("El cliente tiene saldo pendiente en su cuenta corriente y no puede desactivarse.");
                bool esAlta = cliente.IdCliente == 0;
                ClienteRepository.Guardar(cliente);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de cliente" : "Modificar cliente",
                    cliente.Codigo + " - " + cliente.Nombre, Sesion.ObtenerInstancia().ObtenerUsuario()));
            });
        }

        /// <summary>Registra un cobro: se acredita en la cuenta corriente y se imputa a las ventas pendientes más antiguas.</summary>
        public PagoCliente RegistrarCobro(int idCliente, DateTime fecha, decimal importe, string formaPago, string observaciones)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ClientesCobrar);
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            return Operacion.EnTransaccion("registrar el cobro", () =>
            {
                Cliente cliente = ClienteRepository.ObtenerPorId(idCliente);
                PagoCliente pago = new PagoCliente
                {
                    Fecha = fecha,
                    Importe = importe,
                    FormaPago = formaPago,
                    Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
                    CuentaCorriente = cliente.CuentaCorriente
                };
                pago.Validar();
                cliente.CuentaCorriente.RegistrarCredito(importe);
                ClienteRepository.GuardarCobro(pago);
                ClienteRepository.ActualizarCuenta(cliente.CuentaCorriente);

                decimal disponible = importe;
                foreach (Venta v in VentaRepository.PendientesDeCliente(idCliente))
                {
                    if (disponible <= 0) break;
                    disponible -= v.AplicarCobro(disponible);
                    VentaRepository.ActualizarEstado(v);
                }
                AuditoriaRepository.Guardar(new Auditoria("Registrar cobro",
                    cliente.Nombre + ": " + importe.ToString("N2") + " (" + formaPago + ")", usuario));
                return pago;
            });
        }
    }
}
