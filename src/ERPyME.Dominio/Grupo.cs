using System.Collections.Generic;
using System.Linq;

namespace ERPyME.Dominio
{
    /// <summary>
    /// Patrón Composite (Compuesto): un grupo de permisos. Guarda una lista de componentes, que pueden ser permisos
    /// simples u otros grupos (por ejemplo "Gerencia" puede incluir el grupo "Compras" más algunos permisos propios).
    /// Responde <see cref="Contiene"/> preguntando a cada hijo, devuelve en <see cref="ObtenerPermisos"/> la unión sin
    /// repetidos de los permisos de sus hijos y, al agregar un componente, impide que el grupo se contenga a sí mismo
    /// directa o indirectamente.
    /// </summary>
    public class Grupo : ComponentePermiso
    {
        public const string CodigoAdministrador = "ADMIN";

        private readonly List<ComponentePermiso> componentes = new List<ComponentePermiso>();

        public int IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; } = true;

        public override string Titulo
        {
            get { return Nombre; }
        }

        public override bool EsCompuesto
        {
            get { return true; }
        }

        /// <summary>Componentes que el grupo contiene directamente (permisos y grupos).</summary>
        public IReadOnlyList<ComponentePermiso> Componentes
        {
            get { return componentes; }
        }

        /// <summary>Permisos simples asignados directamente al grupo. Al asignarlos se reemplazan los anteriores.</summary>
        public List<Permiso> Permisos
        {
            get { return componentes.OfType<Permiso>().ToList(); }
            set
            {
                componentes.RemoveAll(c => c is Permiso);
                foreach (Permiso p in value ?? new List<Permiso>()) Agregar(p);
            }
        }

        /// <summary>Grupos que este grupo incluye directamente. Al asignarlos se reemplazan los anteriores.</summary>
        public List<Grupo> Subgrupos
        {
            get { return componentes.OfType<Grupo>().ToList(); }
            set
            {
                componentes.RemoveAll(c => c is Grupo);
                foreach (Grupo g in value ?? new List<Grupo>()) Agregar(g);
            }
        }

        public override bool Contiene(string codigoPermiso)
        {
            return Contiene(codigoPermiso, new HashSet<Grupo>());
        }

        private bool Contiene(string codigoPermiso, HashSet<Grupo> visitados)
        {
            if (!visitados.Add(this)) return false;   // un mismo grupo puede aparecer por más de un camino
            foreach (ComponentePermiso c in componentes)
            {
                Grupo g = c as Grupo;
                if (g != null ? g.Contiene(codigoPermiso, visitados) : c.Contiene(codigoPermiso)) return true;
            }
            return false;
        }

        public override List<Permiso> ObtenerPermisos()
        {
            Dictionary<string, Permiso> unicos = new Dictionary<string, Permiso>();
            foreach (Grupo g in GruposIncluidos())
                foreach (Permiso p in g.componentes.OfType<Permiso>())
                    if (!string.IsNullOrEmpty(p.Codigo) && !unicos.ContainsKey(p.Codigo)) unicos[p.Codigo] = p;
            return unicos.Values.ToList();
        }

        public override void Agregar(ComponentePermiso componente)
        {
            Permiso permiso = componente as Permiso;
            if (permiso != null)
            {
                if (!componentes.OfType<Permiso>().Any(p => p.Codigo == permiso.Codigo)) componentes.Add(permiso);
                return;
            }
            Grupo grupo = (Grupo)componente;
            if (EsElMismo(grupo) || grupo.IncluyeGrupo(this))
                throw new ReglaNegocioException("El grupo " + grupo.Nombre + " no puede incluirse en " + Nombre
                    + ": se formaría un ciclo (un grupo no puede contenerse a sí mismo, ni directa ni indirectamente).");
            if (!componentes.OfType<Grupo>().Any(EsElMismoQue(grupo))) componentes.Add(grupo);
        }

        public override void Quitar(ComponentePermiso componente)
        {
            Permiso permiso = componente as Permiso;
            if (permiso != null) componentes.RemoveAll(c => c is Permiso && c.Codigo == permiso.Codigo);
            else componentes.RemoveAll(c => c is Grupo && ((Grupo)c).EsElMismo((Grupo)componente));
        }

        /// <summary>Indica si <paramref name="otro"/> está dentro de este grupo, directamente o en algún subgrupo.</summary>
        public bool IncluyeGrupo(Grupo otro)
        {
            return GruposIncluidos().Skip(1).Any(g => g.EsElMismo(otro));
        }

        /// <summary>Este grupo y todos los de su árbol, sin repetidos.</summary>
        public List<Grupo> GruposIncluidos()
        {
            List<Grupo> lista = new List<Grupo>();
            Recorrer(this, lista);
            return lista;
        }

        private static void Recorrer(Grupo g, List<Grupo> lista)
        {
            if (lista.Contains(g)) return;
            lista.Add(g);
            foreach (Grupo s in g.componentes.OfType<Grupo>()) Recorrer(s, lista);
        }

        private bool EsElMismo(Grupo otro)
        {
            return ReferenceEquals(this, otro) || (IdGrupo != 0 && IdGrupo == otro.IdGrupo);
        }

        private static System.Func<Grupo, bool> EsElMismoQue(Grupo otro)
        {
            return g => g.EsElMismo(otro);
        }

        /// <summary>Es el grupo Administradores o lo incluye: tiene acceso a todo.</summary>
        public bool EsAdministrador
        {
            get { return GruposIncluidos().Any(g => g.Codigo == CodigoAdministrador); }
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Codigo)) throw new ReglaNegocioException("El código del grupo es obligatorio.");
            if (string.IsNullOrWhiteSpace(Nombre)) throw new ReglaNegocioException("El nombre del grupo es obligatorio.");
            foreach (Grupo s in Subgrupos)
                if (EsElMismo(s) || s.IncluyeGrupo(this))
                    throw new ReglaNegocioException("El grupo " + s.Nombre + " no puede incluirse en " + Nombre
                        + ": se formaría un ciclo (un grupo no puede contenerse a sí mismo, ni directa ni indirectamente).");
        }
    }
}
