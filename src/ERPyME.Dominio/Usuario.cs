using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ERPyME.Dominio
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string ClaveHash { get; set; }
        public bool Estado { get; set; }
        public List<Grupo> Grupos { get; set; } = new List<Grupo>();

        /// <summary>Permisos asignados a este usuario en particular, además de los que le dan sus grupos.</summary>
        public List<Permiso> Permisos { get; set; } = new List<Permiso>();

        public string NombreCompleto
        {
            get { return (Nombre + " " + Apellido).Trim(); }
        }

        /// <summary>
        /// Lo que se le asignó al usuario como componentes del patrón Composite: sus grupos activos (compuestos) y sus
        /// permisos individuales (hojas). Los grupos inactivos no dan permisos.
        /// </summary>
        public IEnumerable<ComponentePermiso> Componentes
        {
            get { return Grupos.Where(g => g.Estado).Cast<ComponentePermiso>().Concat(Permisos); }
        }

        /// <summary>Códigos de todos los permisos que tiene: la unión de lo que devuelve cada componente.</summary>
        public IEnumerable<string> PermisosEfectivos
        {
            get { return Componentes.SelectMany(c => c.ObtenerPermisos()).Select(p => p.Codigo).Distinct(); }
        }

        /// <summary>
        /// Patrón Composite (Cliente). Con un código de acción ("COMPRAS.APROBAR") le pregunta a cada componente si lo
        /// contiene; el grupo delega la pregunta en sus permisos y subgrupos, sin importar cuántos niveles tenga.
        /// Con un código de módulo ("CLIENTES") indica si tiene alguna acción del módulo, es decir, si puede entrar a él.
        /// Los administradores tienen todo.
        /// </summary>
        public bool TienePermiso(string codigo)
        {
            if (EsAdministrador) return true;
            if (string.IsNullOrEmpty(codigo)) return false;
            if (codigo.Contains("."))
                return Componentes.Any(c => c.Contiene(codigo));
            string prefijo = codigo + ".";
            return PermisosEfectivos.Any(p => p == codigo || p.StartsWith(prefijo));
        }

        public bool EsAdministrador
        {
            get { return Grupos.Any(g => g.Estado && g.EsAdministrador); }
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(NombreUsuario)) throw new ReglaNegocioException("El nombre de usuario es obligatorio.");
            if (NombreUsuario.Contains(" ")) throw new ReglaNegocioException("El nombre de usuario no puede tener espacios.");
            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Apellido))
                throw new ReglaNegocioException("El nombre y el apellido son obligatorios.");
            if (string.IsNullOrWhiteSpace(Email) || !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ReglaNegocioException("El email no tiene un formato válido.");
        }

        /// <summary>El usuario tiene que poder hacer algo: pertenecer a un grupo o tener algún permiso individual.</summary>
        public void ValidarAccesos()
        {
            if (Grupos.Count == 0 && Permisos.Count == 0)
                throw new ReglaNegocioException("El usuario debe pertenecer al menos a un grupo o tener algún permiso asignado.");
        }

        /// <summary>Largo mínimo de la clave (RNF15).</summary>
        public const int LargoMinimoClave = 8;

        /// <summary>
        /// RNF15: la clave debe tener al menos 8 caracteres e incluir letras y números. Que sea distinta de la anterior lo
        /// controla ControladorUsuario, que conoce la clave guardada.
        /// </summary>
        public static void ValidarClave(string clave)
        {
            if (string.IsNullOrEmpty(clave) || clave.Length < LargoMinimoClave || !clave.Any(char.IsLetter) || !clave.Any(char.IsDigit))
                throw new ReglaNegocioException("La clave debe tener al menos " + LargoMinimoClave + " caracteres, con letras y números.");
        }
    }
}
