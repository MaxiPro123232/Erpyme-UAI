using System;
using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class UsuarioRepository
    {
        private const string Columnas = "SELECT id_usuario, usuario, nombre, apellido, email, clave_hash, estado FROM usuarios ";

        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            Usuario u = null;
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(Columnas + "WHERE usuario = @usuario"))
            {
                cmd.Parametro("@usuario", nombreUsuario);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    u = Mapear(r);
                }
            }
            CargarGrupos(u, true);
            CargarPermisos(u);
            return u;
        }

        public Usuario ObtenerPorId(int id)
        {
            Usuario u;
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(Columnas + "WHERE id_usuario = @id"))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe el usuario " + id + ".");
                    u = Mapear(r);
                }
            }
            CargarGrupos(u, false);
            CargarPermisos(u);
            return u;
        }

        public List<Usuario> Listar(string texto, bool? activos = null)
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(Columnas
                + "WHERE (@texto IS NULL OR usuario LIKE @texto OR nombre LIKE @texto OR apellido LIKE @texto OR email LIKE @texto) "
                + "AND (@estado IS NULL OR estado = @estado) "
                + "ORDER BY estado DESC, apellido, nombre"))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                cmd.Parametro("@estado", activos);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ug.id_usuario, g.id_grupo, g.codigo, g.nombre FROM usuario_grupo ug JOIN grupos g ON g.id_grupo = ug.id_grupo ORDER BY g.nombre"))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                {
                    Usuario u = lista.FirstOrDefault(x => x.IdUsuario == r.Entero("id_usuario"));
                    if (u != null) u.Grupos.Add(new Grupo { IdGrupo = r.Entero("id_grupo"), Codigo = r.Texto("codigo"), Nombre = r.Texto("nombre") });
                }
            return lista;
        }

        /// <summary>Inserta o actualiza el usuario y reemplaza sus grupos. La clave solo se actualiza si viene informada.</summary>
        public void Guardar(Usuario u)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            if (u.IdUsuario == 0)
            {
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO usuarios (usuario, nombre, apellido, email, clave_hash, estado) "
                    + "OUTPUT INSERTED.id_usuario VALUES (@usuario, @nombre, @apellido, @email, @clave, @estado)"))
                {
                    CargarParametros(cmd, u);
                    u.IdUsuario = cmd.Escalar();
                }
            }
            else
            {
                using (SqlCommand cmd = bd.CrearComando("UPDATE usuarios SET usuario = @usuario, nombre = @nombre, apellido = @apellido, "
                    + "email = @email, clave_hash = ISNULL(@clave, clave_hash), estado = @estado WHERE id_usuario = @id"))
                {
                    CargarParametros(cmd, u);
                    cmd.Parametro("@id", u.IdUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM usuario_grupo WHERE id_usuario = @id"))
            {
                cmd.Parametro("@id", u.IdUsuario);
                cmd.ExecuteNonQuery();
            }
            foreach (Grupo g in u.Grupos)
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO usuario_grupo (id_usuario, id_grupo) VALUES (@u, @g)"))
                {
                    cmd.Parametro("@u", u.IdUsuario);
                    cmd.Parametro("@g", g.IdGrupo);
                    cmd.ExecuteNonQuery();
                }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM usuario_permiso WHERE id_usuario = @id"))
            {
                cmd.Parametro("@id", u.IdUsuario);
                cmd.ExecuteNonQuery();
            }
            foreach (Permiso p in u.Permisos)
                using (SqlCommand cmd = bd.CrearComando("INSERT INTO usuario_permiso (id_usuario, id_permiso) VALUES (@u, @p)"))
                {
                    cmd.Parametro("@u", u.IdUsuario);
                    cmd.Parametro("@p", p.IdPermiso);
                    cmd.ExecuteNonQuery();
                }
        }

        /// <summary>Permisos individuales del usuario (los que no le da ningún grupo).</summary>
        private void CargarPermisos(Usuario u)
        {
            u.Permisos.Clear();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT p.id_permiso, p.codigo, p.descripcion FROM usuario_permiso up JOIN permisos p ON p.id_permiso = up.id_permiso "
                + "WHERE up.id_usuario = @id"))
            {
                cmd.Parametro("@id", u.IdUsuario);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        u.Permisos.Add(new Permiso { IdPermiso = r.Entero("id_permiso"), Codigo = r.Texto("codigo"), Descripcion = r.Texto("descripcion") });
            }
        }

        public void CambiarClave(int idUsuario, string claveHash)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("UPDATE usuarios SET clave_hash = @clave WHERE id_usuario = @id"))
            {
                cmd.Parametro("@clave", claveHash);
                cmd.Parametro("@id", idUsuario);
                cmd.ExecuteNonQuery();
            }
        }

        public bool Existe(string columna, string valor, int idExcluir)
        {
            if (columna != "usuario" && columna != "email") throw new ArgumentException("Columna no válida");
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM usuarios WHERE " + columna + " = @valor AND id_usuario <> @id"))
            {
                cmd.Parametro("@valor", valor);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        /// <summary>Cantidad de administradores activos sin contar al usuario indicado (para no dejar el sistema sin administrador).</summary>
        public int OtrosAdministradoresActivos(int idUsuario)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(DISTINCT u.id_usuario) FROM usuarios u JOIN usuario_grupo ug ON ug.id_usuario = u.id_usuario "
                + "JOIN grupos g ON g.id_grupo = ug.id_grupo WHERE g.codigo = 'ADMIN' AND u.estado = 1 AND u.id_usuario <> @id"))
            {
                cmd.Parametro("@id", idUsuario);
                return cmd.Escalar();
            }
        }

        /// <summary>
        /// Grupos del usuario, cada uno con su árbol completo (permisos y grupos que incluye, patrón Composite). Con
        /// <paramref name="soloActivos"/> (al iniciar sesión) los grupos inactivos no se cargan y no dan permisos.
        /// </summary>
        private void CargarGrupos(Usuario u, bool soloActivos)
        {
            Dictionary<int, Grupo> arbol = new GrupoRepository().CargarArbol(soloActivos);
            u.Grupos.Clear();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT id_grupo FROM usuario_grupo WHERE id_usuario = @id"))
            {
                cmd.Parametro("@id", u.IdUsuario);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        Grupo g;
                        if (arbol.TryGetValue(r.Entero("id_grupo"), out g)) u.Grupos.Add(g);
                    }
            }
            u.Grupos.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCulture));
        }

        private void CargarParametros(SqlCommand cmd, Usuario u)
        {
            cmd.Parametro("@usuario", u.NombreUsuario);
            cmd.Parametro("@nombre", u.Nombre);
            cmd.Parametro("@apellido", u.Apellido);
            cmd.Parametro("@email", u.Email);
            cmd.Parametro("@clave", u.ClaveHash);
            cmd.Parametro("@estado", u.Estado);
        }

        private static Usuario Mapear(SqlDataReader r)
        {
            return new Usuario
            {
                IdUsuario = r.Entero("id_usuario"),
                NombreUsuario = r.Texto("usuario"),
                Nombre = r.Texto("nombre"),
                Apellido = r.Texto("apellido"),
                Email = r.Texto("email"),
                ClaveHash = r.Texto("clave_hash"),
                Estado = r.Booleano("estado")
            };
        }
    }
}
