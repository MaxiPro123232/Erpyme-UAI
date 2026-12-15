using System;
using System.Text.RegularExpressions;

namespace ERPyME.Dominio
{
    /// <summary>Datos de la empresa que usa el sistema: identifican al emisor de las facturas y encabezan los listados.</summary>
    public class Empresa
    {
        /// <summary>parametros.valor es VARCHAR(100).</summary>
        public const int LargoMaximo = 100;

        public string RazonSocial { get; set; }
        public string Cuit { get; set; }
        public string CondicionIva { get; set; } = Fiscal.ResponsableInscripto;
        public string IngresosBrutos { get; set; }
        public DateTime? InicioActividades { get; set; }
        public string Domicilio { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public int PuntoVenta { get; set; } = 1;

        /// <summary>Ya se cargaron los datos (razón social y CUIT).</summary>
        public bool EstaConfigurada
        {
            get { return !string.IsNullOrWhiteSpace(RazonSocial) && !string.IsNullOrWhiteSpace(Cuit); }
        }

        /// <summary>Tipos de factura que emite según su condición frente al IVA.</summary>
        public string TiposDeFactura
        {
            get { return CondicionIva == Fiscal.ResponsableInscripto ? "A y B" : "C"; }
        }

        public void Validar()
        {
            RazonSocial = Limpiar(RazonSocial);
            Cuit = Limpiar(Cuit);
            IngresosBrutos = Limpiar(IngresosBrutos);
            Domicilio = Limpiar(Domicilio);
            Telefono = Limpiar(Telefono);
            Email = Limpiar(Email);
            if (string.IsNullOrEmpty(RazonSocial)) throw new ReglaNegocioException("Ingresá la razón social de la empresa.");
            if (!Proveedor.CuitValido(Cuit)) throw new ReglaNegocioException("El CUIT de la empresa no es válido (dígito verificador).");
            if (!Fiscal.CondicionValida(CondicionIva) || CondicionIva == Fiscal.ConsumidorFinal)
                throw new ReglaNegocioException("La condición frente al IVA de la empresa debe ser Responsable Inscripto, Monotributo o Exento.");
            if (PuntoVenta < 1 || PuntoVenta > 99999) throw new ReglaNegocioException("El punto de venta debe estar entre 1 y 99999.");
            if (InicioActividades.HasValue && InicioActividades.Value.Date > DateTime.Today)
                throw new ReglaNegocioException("La fecha de inicio de actividades no puede ser futura.");
            if (!string.IsNullOrEmpty(Email) && !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ReglaNegocioException("El email no tiene un formato válido.");
            foreach (string valor in new[] { RazonSocial, Cuit, IngresosBrutos, Domicilio, Telefono, Email })
                if (valor != null && valor.Length > LargoMaximo)
                    throw new ReglaNegocioException("Ningún dato puede superar los " + LargoMaximo + " caracteres.");
        }

        private static string Limpiar(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }
    }
}
