using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class VentaRepository
    {
        private const string Columnas = "v.id_venta, v.numero, v.fecha, v.total, v.estado, v.forma_pago, v.importe_pagado, v.tipo_factura, v.importe_neto, v.importe_iva, "
                                      + "v.porcentaje_descuento, v.importe_descuento, "
                                      + "c.id_cliente, c.codigo AS cliente_codigo, c.nombre AS cliente_nombre, c.cuit AS cliente_cuit, c.estado AS cliente_estado, c.condicion_iva AS cliente_condicion_iva, "
                                      + "u.id_usuario, u.usuario, u.nombre AS usuario_nombre, u.apellido AS usuario_apellido ";
        private const string Origen = "FROM ventas v JOIN clientes c ON c.id_cliente = v.id_cliente JOIN usuarios u ON u.id_usuario = v.id_usuario ";

        public List<Venta> Listar(DateTime? desde, DateTime? hasta, string estado, string texto)
        {
            List<Venta> lista = new List<Venta>();
            string sql = "SELECT " + Columnas + Origen
                       + "WHERE (@desde IS NULL OR v.fecha >= @desde) AND (@hasta IS NULL OR v.fecha <= @hasta) "
                       + "AND (@estado IS NULL OR v.estado = @estado) "
                       + "AND (@texto IS NULL OR v.numero LIKE @texto OR c.nombre LIKE @texto OR c.cuit LIKE @texto) "
                       + "ORDER BY v.fecha DESC, v.id_venta DESC";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@desde", desde.HasValue ? desde.Value.Date : (object)null);
                cmd.Parametro("@hasta", hasta.HasValue ? hasta.Value.Date : (object)null);
                cmd.Parametro("@estado", estado);
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public Venta ObtenerPorId(int id)
        {
            Venta v;
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT " + Columnas + Origen + "WHERE v.id_venta = @id"))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe la venta " + id + ".");
                    v = Mapear(r);
                }
            }
            string sql = "SELECT d.id_detalle_venta, d.cantidad, d.precio_unitario, d.subtotal, d.alicuota_iva, "
                       + "p.id_producto, p.codigo, p.nombre, p.descripcion, p.precio, p.stock_actual, p.stock_minimo, p.estado, "
                       + "r.id_rubro, r.codigo AS rubro_codigo, r.nombre AS rubro_nombre "
                       + "FROM detalle_venta d JOIN productos p ON p.id_producto = d.id_producto "
                       + "JOIN rubros r ON r.id_rubro = p.id_rubro WHERE d.id_venta = @id ORDER BY d.id_detalle_venta";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        v.Detalles.Add(new DetalleVenta
                        {
                            IdDetalleVenta = r.Entero("id_detalle_venta"),
                            Cantidad = r.Entero("cantidad"),
                            PrecioUnitario = r.Decimal("precio_unitario"),
                            Subtotal = r.Decimal("subtotal"),
                            AlicuotaIva = r.Decimal("alicuota_iva"),
                            PorcentajeDescuento = v.PorcentajeDescuento,
                            Producto = ProductoRepository.Mapear(r),
                            Venta = v
                        });
            }
            return v;
        }

        /// <summary>Ventas con saldo pendiente de un cliente, de la más antigua a la más nueva (se cobran en ese orden).</summary>
        public List<Venta> PendientesDeCliente(int idCliente)
        {
            List<Venta> lista = new List<Venta>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT " + Columnas + Origen + "WHERE v.id_cliente = @id AND v.estado = 'PENDIENTE_PAGO' ORDER BY v.fecha, v.id_venta"))
            {
                cmd.Parametro("@id", idCliente);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public void Guardar(Venta v)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            v.Numero = Utilidades.ProximoNumero("ventas", "V");
            string sql = "INSERT INTO ventas (numero, fecha, total, estado, forma_pago, importe_pagado, id_cliente, id_usuario, tipo_factura, importe_neto, importe_iva, "
                       + "porcentaje_descuento, importe_descuento) "
                       + "OUTPUT INSERTED.id_venta VALUES (@numero, @fecha, @total, @estado, @forma, @pagado, @cliente, @usuario, @tipo, @neto, @iva, "
                       + "@descuento, @importeDescuento)";
            using (SqlCommand cmd = bd.CrearComando(sql))
            {
                cmd.Parametro("@numero", v.Numero);
                cmd.Parametro("@fecha", v.Fecha.Date);
                cmd.Parametro("@total", v.Total);
                cmd.Parametro("@estado", v.Estado);
                cmd.Parametro("@forma", v.FormaPago);
                cmd.Parametro("@pagado", v.ImportePagado);
                cmd.Parametro("@cliente", v.Cliente.IdCliente);
                cmd.Parametro("@usuario", v.Usuario.IdUsuario);
                cmd.Parametro("@tipo", v.TipoFactura);
                cmd.Parametro("@neto", v.ImporteNeto);
                cmd.Parametro("@iva", v.ImporteIva);
                cmd.Parametro("@descuento", v.PorcentajeDescuento);
                cmd.Parametro("@importeDescuento", v.ImporteDescuento);
                v.IdVenta = cmd.Escalar();
            }
            foreach (DetalleVenta d in v.Detalles)
            {
                using (SqlCommand cmd = bd.CrearComando(
                    "INSERT INTO detalle_venta (cantidad, precio_unitario, subtotal, alicuota_iva, id_venta, id_producto) "
                    + "OUTPUT INSERTED.id_detalle_venta VALUES (@cant, @precio, @subtotal, @alicuota, @venta, @producto)"))
                {
                    cmd.Parametro("@cant", d.Cantidad);
                    cmd.Parametro("@precio", d.PrecioUnitario);
                    cmd.Parametro("@subtotal", d.Subtotal);
                    cmd.Parametro("@alicuota", d.AlicuotaIva);
                    cmd.Parametro("@venta", v.IdVenta);
                    cmd.Parametro("@producto", d.Producto.IdProducto);
                    d.IdDetalleVenta = cmd.Escalar();
                }
            }
        }

        /// <summary>Actualiza el estado y el importe pagado (cobros y anulación).</summary>
        public void ActualizarEstado(Venta v)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "UPDATE ventas SET estado = @estado, importe_pagado = @pagado WHERE id_venta = @id"))
            {
                cmd.Parametro("@estado", v.Estado);
                cmd.Parametro("@pagado", v.ImportePagado);
                cmd.Parametro("@id", v.IdVenta);
                cmd.ExecuteNonQuery();
            }
        }

        public decimal TotalVendidoDesde(DateTime desde)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ISNULL(SUM(total), 0) FROM ventas WHERE estado <> 'ANULADA' AND fecha >= @desde"))
            {
                cmd.Parametro("@desde", desde.Date);
                object v = cmd.ExecuteScalar();
                return v == null || v == DBNull.Value ? 0 : Convert.ToDecimal(v);
            }
        }

        private static Venta Mapear(SqlDataReader r)
        {
            return new Venta
            {
                IdVenta = r.Entero("id_venta"),
                Numero = r.Texto("numero"),
                Fecha = r.Fecha("fecha"),
                Total = r.Decimal("total"),
                Estado = r.Texto("estado"),
                FormaPago = r.Texto("forma_pago"),
                ImportePagado = r.Decimal("importe_pagado"),
                TipoFactura = r.Texto("tipo_factura"),
                ImporteNeto = r.Decimal("importe_neto"),
                ImporteIva = r.Decimal("importe_iva"),
                PorcentajeDescuento = r.Decimal("porcentaje_descuento"),
                ImporteDescuento = r.Decimal("importe_descuento"),
                Cliente = new Cliente
                {
                    IdCliente = r.Entero("id_cliente"),
                    Codigo = r.Texto("cliente_codigo"),
                    Nombre = r.Texto("cliente_nombre"),
                    Cuit = r.Texto("cliente_cuit"),
                    Estado = r.Booleano("cliente_estado"),
                    CondicionIva = r.Texto("cliente_condicion_iva")
                },
                Usuario = new Usuario
                {
                    IdUsuario = r.Entero("id_usuario"),
                    NombreUsuario = r.Texto("usuario"),
                    Nombre = r.Texto("usuario_nombre"),
                    Apellido = r.Texto("usuario_apellido")
                }
            };
        }
    }
}
