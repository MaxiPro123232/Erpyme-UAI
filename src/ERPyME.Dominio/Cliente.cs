using System.Text.RegularExpressions;

namespace ERPyME.Dominio
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; } = true;

        /// <summary>Condición frente al IVA: define el tipo de factura que se le emite (ver <see cref="Fiscal"/>).</summary>
        public string CondicionIva { get; set; } = Fiscal.ConsumidorFinal;

        public CuentaCorrienteCliente CuentaCorriente { get; set; }

        public bool EstaActivo()
        {
            return Estado;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Codigo)) throw new ReglaNegocioException("El código es obligatorio.");
            if (string.IsNullOrWhiteSpace(Nombre)) throw new ReglaNegocioException("El nombre o razón social es obligatorio.");
            if (!Fiscal.CondicionValida(CondicionIva)) throw new ReglaNegocioException("Elegí la condición frente al IVA del cliente.");
            if (!Proveedor.CuitValido(Cuit)) throw new ReglaNegocioException("El CUIT/CUIL no tiene un formato válido.");
            if (!string.IsNullOrWhiteSpace(Email) && !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ReglaNegocioException("El email no tiene un formato válido.");
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
