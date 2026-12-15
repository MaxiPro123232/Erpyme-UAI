using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class ProveedorRepository
    {
        private const string Columnas = "p.id_proveedor, p.codigo, p.nombre, p.cuit, p.condicion_iva, p.condicion_pago, "
                                      + "p.telefono, p.email, p.direccion, p.estado, ISNULL(c.id_cuenta_proveedor, 0) AS id_cuenta, "
                                      + "ISNULL(c.saldo_actual, 0) AS saldo_actual ";

        public List<Proveedor> Listar(string texto, bool? activos)
        {
            List<Proveedor> lista = new List<Proveedor>();
            string sql = "SELECT " + Columnas + "FROM proveedores p "
                       + "LEFT JOIN cuentas_corrientes_proveedor c ON c.id_proveedor = p.id_proveedor "
                       + "WHERE (@texto IS NULL OR p.nombre LIKE @texto OR p.cuit LIKE @texto OR p.codigo LIKE @texto) "
                       + "AND (@estado IS NULL OR p.estado = @estado) "
                       + "ORDER BY p.estado DESC, p.nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                cmd.Parametro("@estado", activos);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public Proveedor ObtenerPorId(int id)
        {
            Proveedor p;
            string sql = "SELECT " + Columnas + "FROM proveedores p "
                       + "LEFT JOIN cuentas_corrientes_proveedor c ON c.id_proveedor = p.id_proveedor WHERE p.id_proveedor = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe el proveedor " + id + ".");
                    p = Mapear(r);
                }
            }
            p.Productos = ProductosDelProveedor(id);
            foreach (ProductoProveedor pp in p.Productos) pp.Proveedor = p;
            return p;
        }

        public List<ProductoProveedor> ProductosDelProveedor(int idProveedor)
        {
            List<ProductoProveedor> lista = new List<ProductoProveedor>();
            string sql = "SELECT pp.codigo_proveedor, pp.precio_costo, pp.plazo_entrega_dias, pp.fecha_actualizacion, "
                       + "p.id_producto, p.codigo, p.nombre, p.descripcion, p.precio, p.stock_actual, p.stock_minimo, p.estado, "
                       + "r.id_rubro, r.codigo AS rubro_codigo, r.nombre AS rubro_nombre "
                       + "FROM producto_proveedor pp JOIN productos p ON p.id_producto = pp.id_producto "
                       + "JOIN rubros r ON r.id_rubro = p.id_rubro WHERE pp.id_proveedor = @id ORDER BY p.nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", idProveedor);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ProductoProveedor
                        {
                            Producto = ProductoRepository.Mapear(r),
                            CodigoProveedor = r.Texto("codigo_proveedor"),
                            PrecioCosto = r.Decimal("precio_costo"),
                            PlazoEntregaDias = r.Entero("plazo_entrega_dias"),
                            FechaActualizacion = r.Fecha("fecha_actualizacion")
                        });
            }
            return lista;
        }

        /// <summary>Inserta o actualiza el proveedor, su catálogo de productos y crea su cuenta corriente en el alta.</summary>
        public void Guardar(Proveedor p)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            if (p.IdProveedor == 0)
            {
                string sql = "INSERT INTO proveedores (codigo, nombre, cuit, condicion_iva, condicion_pago, telefono, email, direccion, estado) "
                           + "OUTPUT INSERTED.id_proveedor VALUES (@codigo, @nombre, @cuit, @iva, @pago, @tel, @email, @dir, @estado)";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    CargarParametros(cmd, p);
                    p.IdProveedor = cmd.Escalar();
                }
                using (SqlCommand cmd = bd.CrearComando(
                    "INSERT INTO cuentas_corrientes_proveedor (id_proveedor) OUTPUT INSERTED.id_cuenta_proveedor VALUES (@id)"))
                {
                    cmd.Parametro("@id", p.IdProveedor);
                    p.CuentaCorriente = new CuentaCorrienteProveedor { IdCuenta = cmd.Escalar(), Proveedor = p };
                }
            }
            else
            {
                string sql = "UPDATE proveedores SET codigo = @codigo, nombre = @nombre, cuit = @cuit, condicion_iva = @iva, "
                           + "condicion_pago = @pago, telefono = @tel, email = @email, direccion = @dir, estado = @estado "
                           + "WHERE id_proveedor = @id";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    CargarParametros(cmd, p);
                    cmd.Parametro("@id", p.IdProveedor);
                    cmd.ExecuteNonQuery();
                }
            }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM producto_proveedor WHERE id_proveedor = @id"))
            {
                cmd.Parametro("@id", p.IdProveedor);
                cmd.ExecuteNonQuery();
            }
            foreach (ProductoProveedor pp in p.Productos)
            {
                string sql = "INSERT INTO producto_proveedor (id_proveedor, id_producto, codigo_proveedor, precio_costo, plazo_entrega_dias, fecha_actualizacion) "
                           + "VALUES (@prov, @prod, @cod, @costo, @plazo, @fecha)";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    cmd.Parametro("@prov", p.IdProveedor);
                    cmd.Parametro("@prod", pp.Producto.IdProducto);
                    cmd.Parametro("@cod", pp.CodigoProveedor);
                    cmd.Parametro("@costo", pp.PrecioCosto);
                    cmd.Parametro("@plazo", pp.PlazoEntregaDias);
                    cmd.Parametro("@fecha", pp.FechaActualizacion.Date);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Existe(string columna, string valor, int idExcluir)
        {
            if (columna != "cuit" && columna != "codigo") throw new ArgumentException("Columna no válida");
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM proveedores WHERE " + columna + " = @valor AND id_proveedor <> @id"))
            {
                cmd.Parametro("@valor", valor);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        public bool TieneOrdenesAbiertas(int idProveedor)                                   // RN21
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM ordenes_compra WHERE id_proveedor = @id "
                + "AND estado IN ('PENDIENTE_APROBACION','APROBADA','ENVIADA','RECIBIDA_PARCIAL')"))
            {
                cmd.Parametro("@id", idProveedor);
                return cmd.Escalar() > 0;
            }
        }

        public string ProximoCodigo()
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(codigo, 4, 10) AS INT)), 0) + 1 FROM proveedores WHERE codigo LIKE 'PRO%'"))
                return "PRO" + cmd.Escalar().ToString("000");
        }

        private void CargarParametros(SqlCommand cmd, Proveedor p)
        {
            cmd.Parametro("@codigo", p.Codigo);
            cmd.Parametro("@nombre", p.Nombre);
            cmd.Parametro("@cuit", p.Cuit);
            cmd.Parametro("@iva", p.CondicionIva);
            cmd.Parametro("@pago", p.CondicionPago);
            cmd.Parametro("@tel", p.Telefono);
            cmd.Parametro("@email", p.Email);
            cmd.Parametro("@dir", p.Direccion);
            cmd.Parametro("@estado", p.Estado);
        }

        internal static Proveedor Mapear(SqlDataReader r)
        {
            Proveedor p = new Proveedor
            {
                IdProveedor = r.Entero("id_proveedor"),
                Codigo = r.Texto("codigo"),
                Nombre = r.Texto("nombre"),
                Cuit = r.Texto("cuit"),
                CondicionIva = r.Texto("condicion_iva"),
                CondicionPago = r.Texto("condicion_pago"),
                Telefono = r.Texto("telefono"),
                Email = r.Texto("email"),
                Direccion = r.Texto("direccion"),
                Estado = r.Booleano("estado")
            };
            p.CuentaCorriente = new CuentaCorrienteProveedor { IdCuenta = r.Entero("id_cuenta"), SaldoActual = r.Decimal("saldo_actual"), Proveedor = p };
            return p;
        }
    }
}
