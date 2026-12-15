using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class ProductoRepository
    {
        private const string Columnas = "p.id_producto, p.codigo, p.nombre, p.descripcion, p.precio, p.stock_actual, "
                                      + "p.stock_minimo, p.estado, p.alicuota_iva, r.id_rubro, r.codigo AS rubro_codigo, r.nombre AS rubro_nombre ";

        public List<Producto> ListarActivos(string texto)
        {
            List<Producto> lista = new List<Producto>();
            string sql = "SELECT " + Columnas + "FROM productos p JOIN rubros r ON r.id_rubro = p.id_rubro "
                       + "WHERE p.estado = 1 AND (@texto IS NULL OR p.nombre LIKE @texto OR p.codigo LIKE @texto OR r.nombre LIKE @texto) "
                       + "ORDER BY CASE WHEN p.stock_actual < p.stock_minimo THEN 0 ELSE 1 END, p.nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        /// <summary>ABM de productos: filtro por texto, rubro (0 = todos) y estado (null = activos e inactivos).</summary>
        public List<Producto> Listar(string texto, int idRubro, bool? activos)
        {
            List<Producto> lista = new List<Producto>();
            string sql = "SELECT " + Columnas + "FROM productos p JOIN rubros r ON r.id_rubro = p.id_rubro "
                       + "WHERE (@texto IS NULL OR p.nombre LIKE @texto OR p.codigo LIKE @texto OR p.descripcion LIKE @texto) "
                       + "AND (@rubro = 0 OR p.id_rubro = @rubro) AND (@estado IS NULL OR p.estado = @estado) "
                       + "ORDER BY p.estado DESC, p.nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                cmd.Parametro("@rubro", idRubro);
                cmd.Parametro("@estado", activos);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        /// <summary>Alta o modificación. El stock actual solo se carga en el alta; después lo mueven recepciones y ventas.</summary>
        public void Guardar(Producto p)
        {
            string sql = p.IdProducto == 0
                ? "INSERT INTO productos (codigo, nombre, descripcion, precio, stock_actual, stock_minimo, estado, alicuota_iva, id_rubro) "
                  + "OUTPUT INSERTED.id_producto VALUES (@codigo, @nombre, @descripcion, @precio, @stock, @minimo, @estado, @alicuota, @rubro)"
                : "UPDATE productos SET codigo = @codigo, nombre = @nombre, descripcion = @descripcion, precio = @precio, "
                  + "stock_minimo = @minimo, estado = @estado, alicuota_iva = @alicuota, id_rubro = @rubro WHERE id_producto = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@codigo", p.Codigo);
                cmd.Parametro("@nombre", p.Nombre);
                cmd.Parametro("@descripcion", string.IsNullOrWhiteSpace(p.Descripcion) ? null : p.Descripcion.Trim());
                cmd.Parametro("@precio", p.Precio);
                cmd.Parametro("@stock", p.StockActual);
                cmd.Parametro("@minimo", p.StockMinimo);
                cmd.Parametro("@estado", p.Estado);
                cmd.Parametro("@alicuota", p.AlicuotaIva);
                cmd.Parametro("@rubro", p.Rubro.IdRubro);
                cmd.Parametro("@id", p.IdProducto);
                if (p.IdProducto == 0) p.IdProducto = (int)cmd.ExecuteScalar();
                else cmd.ExecuteNonQuery();
            }
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT COUNT(*) FROM productos WHERE codigo = @codigo AND id_producto <> @id"))
            {
                cmd.Parametro("@codigo", codigo);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        public string ProximoCodigo()
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(codigo, 2, 10) AS INT)), 0) + 1 FROM productos WHERE codigo LIKE 'P%'"))
                return "P" + cmd.Escalar().ToString("0000");
        }

        /// <summary>Cantidad de productos activos del rubro (un rubro con productos activos no se puede desactivar).</summary>
        public int ActivosDelRubro(int idRubro)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT COUNT(*) FROM productos WHERE id_rubro = @id AND estado = 1"))
            {
                cmd.Parametro("@id", idRubro);
                return cmd.Escalar();
            }
        }

        public Producto ObtenerPorId(int id)
        {
            string sql = "SELECT " + Columnas + "FROM productos p JOIN rubros r ON r.id_rubro = p.id_rubro WHERE p.id_producto = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe el producto " + id + ".");
                    return Mapear(r);
                }
            }
        }

        public void Actualizar(Producto producto)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "UPDATE productos SET stock_actual = @stock WHERE id_producto = @id"))
            {
                cmd.Parametro("@stock", producto.StockActual);
                cmd.Parametro("@id", producto.IdProducto);
                cmd.ExecuteNonQuery();
            }
        }

        public int ContarBajoMinimo()
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM productos WHERE estado = 1 AND stock_actual < stock_minimo"))
                return cmd.Escalar();
        }

        internal static Producto Mapear(SqlDataReader r)
        {
            return new Producto
            {
                IdProducto = r.Entero("id_producto"),
                Codigo = r.Texto("codigo"),
                Nombre = r.Texto("nombre"),
                Descripcion = r.Texto("descripcion"),
                Precio = r.Decimal("precio"),
                StockActual = r.Entero("stock_actual"),
                StockMinimo = r.Entero("stock_minimo"),
                Estado = r.Booleano("estado"),
                AlicuotaIva = r.TieneColumna("alicuota_iva") ? r.Decimal("alicuota_iva") : Fiscal.AlicuotaGeneral,
                Rubro = new Rubro { IdRubro = r.Entero("id_rubro"), Codigo = r.Texto("rubro_codigo"), Nombre = r.Texto("rubro_nombre") }
            };
        }
    }
}
