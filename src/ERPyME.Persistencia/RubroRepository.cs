using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class RubroRepository
    {
        private const string Columnas = "id_rubro, codigo, nombre, descripcion, estado ";

        /// <summary>Rubros filtrados por texto (código o nombre) y estado (null = activos e inactivos).</summary>
        public List<Rubro> Listar(string texto, bool? activos)
        {
            List<Rubro> lista = new List<Rubro>();
            string sql = "SELECT " + Columnas + "FROM rubros "
                       + "WHERE (@texto IS NULL OR codigo LIKE @texto OR nombre LIKE @texto) "
                       + "AND (@estado IS NULL OR estado = @estado) "
                       + "ORDER BY estado DESC, nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                cmd.Parametro("@estado", activos);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public void Guardar(Rubro rubro)
        {
            string sql = rubro.IdRubro == 0
                ? "INSERT INTO rubros (codigo, nombre, descripcion, estado) OUTPUT INSERTED.id_rubro VALUES (@codigo, @nombre, @descripcion, @estado)"
                : "UPDATE rubros SET codigo = @codigo, nombre = @nombre, descripcion = @descripcion, estado = @estado WHERE id_rubro = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@codigo", rubro.Codigo);
                cmd.Parametro("@nombre", rubro.Nombre);
                cmd.Parametro("@descripcion", string.IsNullOrWhiteSpace(rubro.Descripcion) ? null : rubro.Descripcion.Trim());
                cmd.Parametro("@estado", rubro.Estado);
                cmd.Parametro("@id", rubro.IdRubro);
                if (rubro.IdRubro == 0) rubro.IdRubro = (int)cmd.ExecuteScalar();
                else cmd.ExecuteNonQuery();
            }
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT COUNT(*) FROM rubros WHERE codigo = @codigo AND id_rubro <> @id"))
            {
                cmd.Parametro("@codigo", codigo);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        private static Rubro Mapear(SqlDataReader r)
        {
            return new Rubro
            {
                IdRubro = r.Entero("id_rubro"),
                Codigo = r.Texto("codigo"),
                Nombre = r.Texto("nombre"),
                Descripcion = r.Texto("descripcion"),
                Estado = r.Booleano("estado")
            };
        }
    }
}
