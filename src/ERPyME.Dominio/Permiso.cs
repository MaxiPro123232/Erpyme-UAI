using System.Collections.Generic;

namespace ERPyME.Dominio
{
    /// <summary>
    /// Patrón Composite (Hoja): un permiso simple, una acción concreta del sistema (por ejemplo CLIENTES.AGREGAR o
    /// COMPRAS.APROBAR). Responde <see cref="Contiene"/> comparando su propio código y no admite hijos.
    /// </summary>
    public class Permiso : ComponentePermiso
    {
        public int IdPermiso { get; set; }
        public string Descripcion { get; set; }

        public override string Titulo
        {
            get { return string.IsNullOrEmpty(Descripcion) ? Codigo : Descripcion; }
        }

        public override bool EsCompuesto
        {
            get { return false; }
        }

        public override bool Contiene(string codigoPermiso)
        {
            return Codigo == codigoPermiso;
        }

        public override List<Permiso> ObtenerPermisos()
        {
            return new List<Permiso> { this };
        }
    }
}
