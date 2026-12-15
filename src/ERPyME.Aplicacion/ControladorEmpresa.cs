using System;
using System.Globalization;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Datos de la empresa (se guardan en la tabla parametros, claves EMPRESA_*).</summary>
    public class ControladorEmpresa
    {
        private const string Formato = "yyyy-MM-dd";
        private const string ClaveRazonSocial = "EMPRESA_RAZON_SOCIAL";
        private const string ClaveCuit = "EMPRESA_CUIT";
        private const string ClaveIibb = "EMPRESA_IIBB";
        private const string ClaveInicio = "EMPRESA_INICIO_ACTIVIDADES";
        private const string ClaveDomicilio = "EMPRESA_DOMICILIO";
        private const string ClaveTelefono = "EMPRESA_TELEFONO";
        private const string ClaveEmail = "EMPRESA_EMAIL";
        private const string ClavePuntoVenta = "EMPRESA_PUNTO_VENTA";

        public ParametroRepository ParametroRepository = new ParametroRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public Empresa Obtener()
        {
            Empresa e = new Empresa
            {
                RazonSocial = ParametroRepository.ObtenerTexto(ClaveRazonSocial, null),
                Cuit = ParametroRepository.ObtenerTexto(ClaveCuit, null),
                CondicionIva = new ControladorVenta { ParametroRepository = ParametroRepository }.CondicionIvaEmpresa(),
                IngresosBrutos = ParametroRepository.ObtenerTexto(ClaveIibb, null),
                Domicilio = ParametroRepository.ObtenerTexto(ClaveDomicilio, null),
                Telefono = ParametroRepository.ObtenerTexto(ClaveTelefono, null),
                Email = ParametroRepository.ObtenerTexto(ClaveEmail, null),
                PuntoVenta = (int)ParametroRepository.ObtenerDecimal(ClavePuntoVenta, 1)
            };
            DateTime inicio;
            if (DateTime.TryParseExact(ParametroRepository.ObtenerTexto(ClaveInicio, null), Formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out inicio))
                e.InicioActividades = inicio;
            return e;
        }

        public void Guardar(Empresa e)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.EmpresaModificar);
            e.Validar();
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            Operacion.EnTransaccion("guardar los datos de la empresa", () =>
            {
                ParametroRepository.Guardar(ClaveRazonSocial, e.RazonSocial, "Razón social de la empresa");
                ParametroRepository.Guardar(ClaveCuit, e.Cuit, "CUIT de la empresa");
                ParametroRepository.Guardar(ControladorVenta.ClaveCondicionIvaEmpresa, e.CondicionIva, "Condición frente al IVA de la empresa (define si factura A/B o C)");
                ParametroRepository.Guardar(ClaveIibb, e.IngresosBrutos ?? "", "Número de Ingresos Brutos");
                ParametroRepository.Guardar(ClaveInicio, e.InicioActividades.HasValue ? e.InicioActividades.Value.ToString(Formato, CultureInfo.InvariantCulture) : "", "Fecha de inicio de actividades");
                ParametroRepository.Guardar(ClaveDomicilio, e.Domicilio ?? "", "Domicilio comercial");
                ParametroRepository.Guardar(ClaveTelefono, e.Telefono ?? "", "Teléfono de la empresa");
                ParametroRepository.Guardar(ClaveEmail, e.Email ?? "", "Email de la empresa");
                ParametroRepository.Guardar(ClavePuntoVenta, e.PuntoVenta.ToString(CultureInfo.InvariantCulture), "Punto de venta de los comprobantes");
                AuditoriaRepository.Guardar(new Auditoria("Modificar datos de la empresa",
                    e.RazonSocial + " - CUIT " + e.Cuit + " - " + e.CondicionIva + " (emite facturas " + e.TiposDeFactura + ")", usuario));
            });
        }
    }
}
