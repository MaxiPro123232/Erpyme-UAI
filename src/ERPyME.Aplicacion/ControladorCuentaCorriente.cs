using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>CU20 - Gestionar cuenta corriente de proveedor (consulta y pagos).</summary>
    public class ControladorCuentaCorriente
    {
        public ProveedorRepository ProveedorRepository = new ProveedorRepository();
        public CtaCteProveedorRepository CtaCteProveedorRepository = new CtaCteProveedorRepository();
        public PagoProveedorRepository PagoProveedorRepository = new PagoProveedorRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<Proveedor> Proveedores()
        {
            return ProveedorRepository.Listar(null, null);
        }

        public CuentaCorrienteProveedor Consultar(int idProveedor)
        {
            return CtaCteProveedorRepository.ObtenerPorProveedor(idProveedor, true);
        }

        public PagoProveedor RegistrarPago(int idProveedor, DateTime fecha, decimal importe, string formaPago,
                                           string referencia, string observaciones)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.CuentaCorrientePagar);
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            PagoProveedor pago = new PagoProveedor
            {
                Fecha = fecha,
                Importe = importe,
                FormaPago = formaPago,
                Referencia = string.IsNullOrWhiteSpace(referencia) ? null : referencia.Trim(),
                Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
                Proveedor = new Proveedor { IdProveedor = idProveedor },
                Usuario = usuario
            };
            pago.Validar();
            return Operacion.EnTransaccion("registrar el pago", () =>
            {
                CuentaCorrienteProveedor cuenta = CtaCteProveedorRepository.ObtenerPorProveedor(idProveedor);
                if (cuenta.SaldoActual <= 0)
                    throw new ReglaNegocioException("El proveedor no tiene deuda pendiente.");
                if (importe > cuenta.SaldoActual)                                            // RN19
                    throw new ReglaNegocioException("El importe supera el saldo adeudado (RN19).");
                PagoProveedorRepository.Guardar(pago);
                cuenta.RegistrarCredito(importe, pago);
                CtaCteProveedorRepository.Actualizar(cuenta);
                AuditoriaRepository.Guardar(new Auditoria("Registrar pago a proveedor",
                    pago.Numero + " por " + importe.ToString("N2") + " - " + formaPago, usuario) { Pago = pago });
                return pago;
            });
        }
    }
}
