using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class GrupoRepository
    {
        public List<Grupo> Listar()
        {
            return CargarArbol(false).Values.OrderByDescending(g => g.Estado).ThenBy(g => g.Nombre).ToList();
        }

        /// <summary>
        /// Carga todos los grupos con sus permisos y arma el árbol del patrón Composite: cada grupo queda enlazado con los
        /// grupos que incluye (las mismas instancias, así un subgrupo compartido se carga una sola vez). Con
        /// <paramref name="soloActivos"/> se dejan afuera los grupos inactivos, que no dan permisos.
        /// </summary>
        public Dictionary<int, Grupo> CargarArbol(bool soloActivos)
        {
            Dictionary<int, Grupo> grupos = new Dictionary<int, Grupo>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT id_grupo, codigo, nombre, descripcion, estado FROM grupos" + (soloActivos ? " WHERE estado = 1" : "")))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                {
                    Grupo g = new Grupo
                    {
                        IdGrupo = r.Entero("id_grupo"),
                        Codigo = r.Texto("codigo"),
                        Nombre = r.Texto("nombre"),
                        Descripcion = r.Texto("descripcion"),
                        Estado = r.Booleano("estado")
                    };
                    grupos[g.IdGrupo] = g;
                }
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT gp.id_grupo, p.id_permiso, p.codigo, p.descripcion FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso ORDER BY p.descripcion"))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                {
                    Grupo g;
                    if (grupos.TryGetValue(r.Entero("id_grupo"), out g))
                        g.Agregar(new Permiso { IdPermiso = r.Entero("id_permiso"), Codigo = r.Texto("codigo"), Descripcion = r.Texto("descripcion") });
                }
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT gs.id_grupo, gs.id_subgrupo FROM grupo_subgrupo gs JOIN grupos g ON g.id_grupo = gs.id_subgrupo ORDER BY g.nombre"))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                {
                    Grupo padre, hijo;
                    if (grupos.TryGetValue(r.Entero("id_grupo"), out padre) && grupos.TryGetValue(r.Entero("id_subgrupo"), out hijo))
                    {
                        try { padre.Agregar(hijo); }
                        catch (ReglaNegocioException) { /* un ciclo guardado por fuera del sistema: se ignora ese enlace */ }
                    }
                }
            return grupos;
        }

        public List<Permiso> ListarPermisos()
        {
            List<Permiso> lista = new List<Permiso>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT id_permiso, codigo, descripcion FROM permisos ORDER BY descripcion"))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                    lista.Add(new Permiso { IdPermiso = r.Entero("id_permiso"), Codigo = r.Texto("codigo"), Descripcion = r.Texto("descripcion") });
            return lista;
        }

        /// <summary>Inserta o actualiza el grupo y reemplaza sus permisos y los grupos que incluye.</summary>
        public void Guardar(Grupo g)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            if (g.IdGrupo == 0)
            {
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO grupos (codigo, nombre, descripcion, estado) OUTPUT INSERTED.id_grupo "
                    + "VALUES (@codigo, @nombre, @descripcion, @estado)"))
                {
                    CargarParametros(cmd, g);
                    g.IdGrupo = cmd.Escalar();
                }
            }
            else
            {
                using (SqlCommand cmd = bd.CrearComando("UPDATE grupos SET codigo = @codigo, nombre = @nombre, descripcion = @descripcion, "
                    + "estado = @estado WHERE id_grupo = @id"))
                {
                    CargarParametros(cmd, g);
                    cmd.Parametro("@id", g.IdGrupo);
                    cmd.ExecuteNonQuery();
                }
            }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM grupo_permiso WHERE id_grupo = @id"))
            {
                cmd.Parametro("@id", g.IdGrupo);
                cmd.ExecuteNonQuery();
            }
            foreach (Permiso p in g.Permisos)
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO grupo_permiso (id_grupo, id_permiso) VALUES (@g, @p)"))
                {
                    cmd.Parametro("@g", g.IdGrupo);
                    cmd.Parametro("@p", p.IdPermiso);
                    cmd.ExecuteNonQuery();
                }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM grupo_subgrupo WHERE id_grupo = @id"))
            {
                cmd.Parametro("@id", g.IdGrupo);
                cmd.ExecuteNonQuery();
            }
            foreach (Grupo s in g.Subgrupos)
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO grupo_subgrupo (id_grupo, id_subgrupo) VALUES (@g, @s)"))
                {
                    cmd.Parametro("@g", g.IdGrupo);
                    cmd.Parametro("@s", s.IdGrupo);
                    cmd.ExecuteNonQuery();
                }
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT COUNT(*) FROM grupos WHERE codigo = @codigo AND id_grupo <> @id"))
            {
                cmd.Parametro("@codigo", codigo);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        private void CargarParametros(SqlCommand cmd, Grupo g)
        {
            cmd.Parametro("@codigo", g.Codigo);
            cmd.Parametro("@nombre", g.Nombre);
            cmd.Parametro("@descripcion", g.Descripcion);
            cmd.Parametro("@estado", g.Estado);
        }
    }
}
