using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio;
using ERPyME.Dominio.Estados;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class OrdenCompraRepository
    {
        private const string Cabecera =
            "SELECT oc.id_orden_compra, oc.numero, oc.fecha_emision, oc.fecha_entrega_esperada, oc.total, oc.estado, "
          + "oc.motivo, oc.observaciones, oc.fecha_aprobacion, "
          + "p.id_proveedor, p.codigo AS prov_codigo, p.nombre AS prov_nombre, p.cuit AS prov_cuit, p.estado AS prov_estado, p.condicion_pago, "
          + "ue.id_usuario AS emisor_id, ue.usuario AS emisor_usuario, ue.nombre AS emisor_nombre, ue.apellido AS emisor_apellido, "
          + "ua.id_usuario AS aprob_id, ua.usuario AS aprob_usuario, ua.nombre AS aprob_nombre, ua.apellido AS aprob_apellido "
          + "FROM ordenes_compra oc "
          + "JOIN proveedores p ON p.id_proveedor = oc.id_proveedor "
          + "JOIN usuarios ue ON ue.id_usuario = oc.id_usuario_emisor "
          + "LEFT JOIN usuarios ua ON ua.id_usuario = oc.id_usuario_aprobador ";

        public List<OrdenCompra> Listar(string estado, string texto)
        {
            string sql = Cabecera
                       + "WHERE (@estado IS NULL OR oc.estado = @estado) "
                       + "AND (@texto IS NULL OR oc.numero LIKE @texto OR p.nombre LIKE @texto) "
                       + "ORDER BY oc.fecha_emision DESC, oc.numero DESC";
            List<OrdenCompra> lista = new List<OrdenCompra>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@estado", estado);
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(MapearCabecera(r));
            }
            CargarDetalles(lista);
            return lista;
        }

        public List<OrdenCompra> ObtenerPorEstados(List<string> estados)
        {
            List<OrdenCompra> lista = new List<OrdenCompra>();
            List<string> marcas = new List<string>();
            for (int i = 0; i < estados.Count; i++) marcas.Add("@e" + i);
            string sql = Cabecera + "WHERE oc.estado IN (" + string.Join(", ", marcas) + ") ORDER BY oc.fecha_emision";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                for (int i = 0; i < estados.Count; i++) cmd.Parametro("@e" + i, estados[i]);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(MapearCabecera(r));
            }
            CargarDetalles(lista);
            return lista;
        }

        public OrdenCompra ObtenerPorId(int id)
        {
            OrdenCompra oc;
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(Cabecera + "WHERE oc.id_orden_compra = @id"))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe la orden de compra " + id + ".");
                    oc = MapearCabecera(r);
                }
            }
            CargarDetalles(new List<OrdenCompra> { oc });
            string sql = "SELECT id_recepcion, numero, fecha, numero_remito, tipo_comprobante, numero_comprobante, importe "
                       + "FROM recepciones WHERE id_orden_compra = @id ORDER BY fecha";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        oc.Recepciones.Add(new Recepcion(oc, r.Texto("numero_remito"), r.Texto("tipo_comprobante"),
                            r.Texto("numero_comprobante"), r.Fecha("fecha"), null)
                        {
                            IdRecepcion = r.Entero("id_recepcion"),
                            Numero = r.Texto("numero"),
                            Importe = r.Decimal("importe")
                        });
            }
            return oc;
        }

        /// <summary>Reemplaza la cabecera y los ítems de una orden en borrador (todavía no tiene recepciones).</summary>
        public void ReemplazarBorrador(OrdenCompra oc)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            string sql = "UPDATE ordenes_compra SET fecha_entrega_esperada = @entrega, total = @total, estado = @estado, "
                       + "observaciones = @obs, id_proveedor = @prov WHERE id_orden_compra = @id AND estado = 'BORRADOR'";
            using (SqlCommand cmd = bd.CrearComando(sql))
            {
                cmd.Parametro("@entrega", oc.FechaEntregaEsperada);
                cmd.Parametro("@total", oc.CalcularTotal());
                cmd.Parametro("@estado", oc.Estado.ObtenerNombre());
                cmd.Parametro("@obs", oc.Observaciones);
                cmd.Parametro("@prov", oc.Proveedor.IdProveedor);
                cmd.Parametro("@id", oc.IdOrdenCompra);
                if (cmd.ExecuteNonQuery() == 0) throw new ReglaNegocioException("Solo se pueden modificar órdenes en borrador.");
            }
            using (SqlCommand cmd = bd.CrearComando("DELETE FROM detalle_orden_compra WHERE id_orden_compra = @id"))
            {
                cmd.Parametro("@id", oc.IdOrdenCompra);
                cmd.ExecuteNonQuery();
            }
            InsertarDetalles(oc);
        }

        /// <summary>Inserta una orden nueva con sus detalles y le asigna número correlativo.</summary>
        public void Guardar(OrdenCompra oc)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            oc.Numero = Utilidades.ProximoNumero("ordenes_compra", "OC");
            string sql = "INSERT INTO ordenes_compra (numero, fecha_emision, fecha_entrega_esperada, total, estado, observaciones, "
                       + "id_proveedor, id_usuario_emisor) "
                       + "VALUES (@numero, @emision, @entrega, @total, @estado, @obs, @prov, @emisor); "
                       // la tabla tiene el trigger de auditoría (auditoria_cambios): SQL Server no admite OUTPUT sin INTO
                       + "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = bd.CrearComando(sql))
            {
                cmd.Parametro("@numero", oc.Numero);
                cmd.Parametro("@emision", oc.FechaEmision.Date);
                cmd.Parametro("@entrega", oc.FechaEntregaEsperada);
                cmd.Parametro("@total", oc.CalcularTotal());
                cmd.Parametro("@estado", oc.Estado.ObtenerNombre());
                cmd.Parametro("@obs", oc.Observaciones);
                cmd.Parametro("@prov", oc.Proveedor.IdProveedor);
                cmd.Parametro("@emisor", oc.Emisor.IdUsuario);
                oc.IdOrdenCompra = cmd.Escalar();
            }
            InsertarDetalles(oc);
        }

        private void InsertarDetalles(OrdenCompra oc)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            foreach (DetalleOrdenCompra d in oc.Detalles)
            {
                string sqlDet = "INSERT INTO detalle_orden_compra (id_orden_compra, id_producto, cantidad_pedida, cantidad_recibida, "
                              + "precio_unitario, subtotal) VALUES (@oc, @prod, @cant, 0, @precio, @sub); "
                              + "SELECT CAST(SCOPE_IDENTITY() AS INT);";   // tabla con trigger de auditoría: sin OUTPUT
                using (SqlCommand cmd = bd.CrearComando(sqlDet))
                {
                    cmd.Parametro("@oc", oc.IdOrdenCompra);
                    cmd.Parametro("@prod", d.Producto.IdProducto);
                    cmd.Parametro("@cant", d.CantidadPedida);
                    cmd.Parametro("@precio", d.PrecioUnitario);
                    cmd.Parametro("@sub", d.CalcularSubtotal());
                    d.IdDetalle = cmd.Escalar();
                }
            }
        }

        public void Actualizar(OrdenCompra oc)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            string sql = "UPDATE ordenes_compra SET estado = @estado, total = @total, motivo = @motivo, observaciones = @obs, "
                       + "fecha_entrega_esperada = @entrega, id_usuario_aprobador = @aprobador, fecha_aprobacion = @fechaAprob "
                       + "WHERE id_orden_compra = @id";
            using (SqlCommand cmd = bd.CrearComando(sql))
            {
                cmd.Parametro("@estado", oc.Estado.ObtenerNombre());
                cmd.Parametro("@total", oc.Total);
                cmd.Parametro("@motivo", oc.Motivo);
                cmd.Parametro("@obs", oc.Observaciones);
                cmd.Parametro("@entrega", oc.FechaEntregaEsperada);
                cmd.Parametro("@aprobador", oc.Aprobador == null ? (object)null : oc.Aprobador.IdUsuario);
                cmd.Parametro("@fechaAprob", oc.FechaAprobacion);
                cmd.Parametro("@id", oc.IdOrdenCompra);
                cmd.ExecuteNonQuery();
            }
            foreach (DetalleOrdenCompra d in oc.Detalles)
            {
                using (SqlCommand cmd = bd.CrearComando(
                    "UPDATE detalle_orden_compra SET cantidad_recibida = @rec WHERE id_detalle_orden = @id"))
                {
                    cmd.Parametro("@rec", d.CantidadRecibida);
                    cmd.Parametro("@id", d.IdDetalle);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int ContarPorEstados(params string[] estados)
        {
            List<string> marcas = new List<string>();
            for (int i = 0; i < estados.Length; i++) marcas.Add("@e" + i);
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM ordenes_compra WHERE estado IN (" + string.Join(", ", marcas) + ")"))
            {
                for (int i = 0; i < estados.Length; i++) cmd.Parametro("@e" + i, estados[i]);
                return cmd.Escalar();
            }
        }

        private void CargarDetalles(List<OrdenCompra> ordenes)
        {
            if (ordenes.Count == 0) return;
            Dictionary<int, OrdenCompra> porId = ordenes.ToDictionary(o => o.IdOrdenCompra);
            string ids = string.Join(",", porId.Keys);
            string sql = "SELECT d.id_detalle_orden, d.id_orden_compra, d.cantidad_pedida, d.cantidad_recibida, d.precio_unitario, "
                       + "p.id_producto, p.codigo, p.nombre, p.descripcion, p.precio, p.stock_actual, p.stock_minimo, p.estado, "
                       + "r.id_rubro, r.codigo AS rubro_codigo, r.nombre AS rubro_nombre "
                       + "FROM detalle_orden_compra d JOIN productos p ON p.id_producto = d.id_producto "
                       + "JOIN rubros r ON r.id_rubro = p.id_rubro "
                       + "WHERE d.id_orden_compra IN (" + ids + ") ORDER BY d.id_detalle_orden";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    OrdenCompra oc = porId[r.Entero("id_orden_compra")];
                    oc.AgregarDetalle(new DetalleOrdenCompra
                    {
                        IdDetalle = r.Entero("id_detalle_orden"),
                        CantidadPedida = r.Entero("cantidad_pedida"),
                        CantidadRecibida = r.Entero("cantidad_recibida"),
                        PrecioUnitario = r.Decimal("precio_unitario"),
                        Producto = ProductoRepository.Mapear(r)
                    });
                }
            }
        }

        private OrdenCompra MapearCabecera(SqlDataReader r)
        {
            OrdenCompra oc = new OrdenCompra
            {
                IdOrdenCompra = r.Entero("id_orden_compra"),
                Numero = r.Texto("numero"),
                FechaEmision = r.Fecha("fecha_emision"),
                FechaEntregaEsperada = r.FechaNula("fecha_entrega_esperada"),
                Total = r.Decimal("total"),
                Estado = EstadoOrdenCompra.DesdeNombre(r.Texto("estado")),
                Motivo = r.Texto("motivo"),
                Observaciones = r.Texto("observaciones"),
                FechaAprobacion = r.FechaNula("fecha_aprobacion"),
                Proveedor = new Proveedor
                {
                    IdProveedor = r.Entero("id_proveedor"),
                    Codigo = r.Texto("prov_codigo"),
                    Nombre = r.Texto("prov_nombre"),
                    Cuit = r.Texto("prov_cuit"),
                    Estado = r.Booleano("prov_estado"),
                    CondicionPago = r.Texto("condicion_pago")
                },
                Emisor = new Usuario
                {
                    IdUsuario = r.Entero("emisor_id"),
                    NombreUsuario = r.Texto("emisor_usuario"),
                    Nombre = r.Texto("emisor_nombre"),
                    Apellido = r.Texto("emisor_apellido")
                }
            };
            if (r.Texto("aprob_usuario") != null)
                oc.Aprobador = new Usuario
                {
                    IdUsuario = r.Entero("aprob_id"),
                    NombreUsuario = r.Texto("aprob_usuario"),
                    Nombre = r.Texto("aprob_nombre"),
                    Apellido = r.Texto("aprob_apellido")
                };
            return oc;
        }
    }
}
