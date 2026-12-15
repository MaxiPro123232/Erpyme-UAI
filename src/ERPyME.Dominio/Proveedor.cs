using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ERPyME.Dominio
{
    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string CondicionIva { get; set; }
        public string CondicionPago { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; } = true;
        public CuentaCorrienteProveedor CuentaCorriente { get; set; }
        public List<ProductoProveedor> Productos { get; set; } = new List<ProductoProveedor>();
        public List<OrdenCompra> OrdenesCompra { get; set; } = new List<OrdenCompra>();
        public List<PagoProveedor> Pagos { get; set; } = new List<PagoProveedor>();

        public bool EstaActivo()
        {
            return Estado;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Codigo)) throw new ReglaNegocioException("El código es obligatorio.");
            if (string.IsNullOrWhiteSpace(Nombre)) throw new ReglaNegocioException("El nombre o razón social es obligatorio.");
            if (!CuitValido(Cuit)) throw new ReglaNegocioException("El CUIT no tiene un formato válido (RN20).");
            if (!string.IsNullOrWhiteSpace(Email) && !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ReglaNegocioException("El email no tiene un formato válido.");
            if (Productos.GroupBy(p => p.Producto.IdProducto).Any(g => g.Count() > 1))
                throw new ReglaNegocioException("Hay productos repetidos en el catálogo del proveedor.");
            foreach (ProductoProveedor pp in Productos) pp.Validar();
        }

        /// <summary>RN20: CUIT de 11 dígitos con dígito verificador válido.</summary>
        public static bool CuitValido(string cuit)
        {
            if (string.IsNullOrWhiteSpace(cuit)) return false;
            string digitos = Regex.Replace(cuit, @"[^\d]", "");
            if (digitos.Length != 11) return false;
            int[] pesos = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            int suma = 0;
            for (int i = 0; i < 10; i++) suma += (digitos[i] - '0') * pesos[i];
            int verificador = 11 - (suma % 11);
            if (verificador == 11) verificador = 0;
            if (verificador == 10) verificador = 9;
            return verificador == digitos[10] - '0';
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
