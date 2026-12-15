using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    /// <summary>
    /// Consultas de los reportes. Devuelven tablas con los nombres de columna listos para mostrar.
    /// Los reportes que listan proveedores, clientes o productos reciben "soloActivos" (baja lógica) y muestran la
    /// columna "Activo" para distinguirlos cuando se piden activos e inactivos.
    /// </summary>
    public class ReporteRepository
    {
        public DataTable ComprasPorProveedor(DateTime desde, DateTime hasta, bool soloActivos)
        {
            const string oc = "FROM ordenes_compra o WHERE o.id_proveedor = p.id_proveedor AND o.fecha_emision BETWEEN @desde AND @hasta "
                            + "AND o.estado NOT IN ('BORRADOR','RECHAZADA','ANULADA')";
            return Consultar(
                "SELECT p.codigo AS [Código], p.nombre AS [Proveedor], "
                + "(SELECT COUNT(*) " + oc + ") AS [Órdenes], "
                + "(SELECT ISNULL(SUM(o.total), 0) " + oc + ") AS [Total órdenes], "
                + "(SELECT ISNULL(SUM(r.importe), 0) FROM recepciones r JOIN ordenes_compra o ON o.id_orden_compra = r.id_orden_compra "
                + "  WHERE o.id_proveedor = p.id_proveedor AND r.fecha BETWEEN @desde AND @hasta) AS [Recibido], "
                + "(SELECT ISNULL(SUM(pg.importe), 0) FROM pagos_proveedor pg WHERE pg.id_proveedor = p.id_proveedor AND pg.fecha BETWEEN @desde AND @hasta) AS [Pagado], "
                + "ISNULL(c.saldo_actual, 0) AS [Saldo actual], " + Activo("p") + " "
                + "FROM proveedores p LEFT JOIN cuentas_corrientes_proveedor c ON c.id_proveedor = p.id_proveedor "
                + "WHERE (@soloActivos = 0 OR p.estado = 1) "
                + "ORDER BY [Total órdenes] DESC, p.nombre", desde, hasta, soloActivos);
        }

        public DataTable OrdenesDeCompra(DateTime desde, DateTime hasta)
        {
            return Consultar(
                "SELECT o.numero AS [Número], o.fecha_emision AS [Emisión], p.nombre AS [Proveedor], o.estado AS [Estado], "
                + "u.usuario AS [Emitida por], ISNULL(a.usuario, '') AS [Aprobada por], o.total AS [Total] "
                + "FROM ordenes_compra o JOIN proveedores p ON p.id_proveedor = o.id_proveedor "
                + "JOIN usuarios u ON u.id_usuario = o.id_usuario_emisor LEFT JOIN usuarios a ON a.id_usuario = o.id_usuario_aprobador "
                + "WHERE o.fecha_emision BETWEEN @desde AND @hasta ORDER BY o.fecha_emision DESC, o.numero DESC", desde, hasta, false);
        }

        public DataTable VentasPorCliente(DateTime desde, DateTime hasta, bool soloActivos)
        {
            return Consultar(
                "SELECT c.codigo AS [Código], c.nombre AS [Cliente], COUNT(v.id_venta) AS [Ventas], "
                + "ISNULL(SUM(v.importe_descuento), 0) AS [Descuentos], "
                + "ISNULL(SUM(v.total), 0) AS [Total vendido],ISNULL(SUM(v.importe_pagado), 0) AS [Cobrado], "
                + "ISNULL(SUM(v.total - v.importe_pagado), 0) AS [Pendiente], " + Activo("c") + " "
                + "FROM clientes c JOIN ventas v ON v.id_cliente = c.id_cliente AND v.estado <> 'ANULADA' AND v.fecha BETWEEN @desde AND @hasta "
                + "WHERE (@soloActivos = 0 OR c.estado = 1) "
                + "GROUP BY c.codigo, c.nombre, c.estado ORDER BY [Total vendido] DESC", desde, hasta, soloActivos);
        }

        /// <summary>Cada venta de un cliente en el período (las anuladas también, con pendiente cero).</summary>
        public DataTable VentasDeCliente(int idCliente, DateTime desde, DateTime hasta)
        {
            return ConsultarCliente(
                "SELECT v.numero AS [Número], v.fecha AS [Fecha], ISNULL(v.tipo_factura, '') AS [Factura], "
                + "v.forma_pago AS [Forma de pago], v.estado AS [Estado], "
                + "CAST(v.total + v.importe_descuento AS DECIMAL(12,2)) AS [Sin descuento], v.importe_descuento AS [Descuento], "
                + "v.total AS [Total], v.importe_pagado AS [Cobrado], "
                + "CAST(CASE WHEN v.estado = 'ANULADA' THEN 0 ELSE v.total - v.importe_pagado END AS DECIMAL(12,2)) AS [Pendiente] "
                + "FROM ventas v WHERE v.id_cliente = @cliente AND v.fecha BETWEEN @desde AND @hasta "
                + "ORDER BY v.fecha DESC, v.numero DESC", idCliente, desde, hasta);
        }

        /// <summary>Productos que compró un cliente en el período, del mayor importe al menor (sin las ventas anuladas).</summary>
        public DataTable ProductosDeCliente(int idCliente, DateTime desde, DateTime hasta)
        {
            return ConsultarCliente(
                "SELECT p.codigo AS [Código], p.nombre AS [Producto], r.nombre AS [Rubro], SUM(d.cantidad) AS [Unidades], "
                + "COUNT(DISTINCT v.id_venta) AS [Ventas], MAX(v.fecha) AS [Última compra], SUM(d.subtotal) AS [Importe] "
                + "FROM detalle_venta d JOIN ventas v ON v.id_venta = d.id_venta AND v.estado <> 'ANULADA' "
                + "AND v.id_cliente = @cliente AND v.fecha BETWEEN @desde AND @hasta "
                + "JOIN productos p ON p.id_producto = d.id_producto JOIN rubros r ON r.id_rubro = p.id_rubro "
                + "GROUP BY p.codigo, p.nombre, r.nombre ORDER BY [Importe] DESC, [Unidades] DESC", idCliente, desde, hasta);
        }

        public DataTable ProductosMasVendidos(DateTime desde, DateTime hasta, bool soloActivos)
        {
            return Consultar(
                "SELECT p.codigo AS [Código], p.nombre AS [Producto], r.nombre AS [Rubro], SUM(d.cantidad) AS [Unidades], "
                + "SUM(d.subtotal) AS [Importe], " + Activo("p") + " "
                + "FROM detalle_venta d JOIN ventas v ON v.id_venta = d.id_venta AND v.estado <> 'ANULADA' AND v.fecha BETWEEN @desde AND @hasta "
                + "JOIN productos p ON p.id_producto = d.id_producto JOIN rubros r ON r.id_rubro = p.id_rubro "
                + "WHERE (@soloActivos = 0 OR p.estado = 1) "
                + "GROUP BY p.codigo, p.nombre, r.nombre, p.estado ORDER BY [Unidades] DESC, [Importe] DESC", desde, hasta, soloActivos);
        }

        public DataTable StockValorizado(bool soloActivos)
        {
            return Consultar(
                "SELECT p.codigo AS [Código], p.nombre AS [Producto], r.nombre AS [Rubro], p.stock_actual AS [Stock], "
                + "p.stock_minimo AS [Mínimo], p.precio AS [Precio], CAST(p.stock_actual * p.precio AS DECIMAL(14,2)) AS [Valorizado], "
                + "CASE WHEN p.stock_actual < p.stock_minimo THEN 'Bajo mínimo' ELSE 'OK' END AS [Situación], " + Activo("p") + " "
                + "FROM productos p JOIN rubros r ON r.id_rubro = p.id_rubro WHERE (@soloActivos = 0 OR p.estado = 1) "
                + "ORDER BY r.nombre, p.nombre", null, null, soloActivos);
        }

        public DataTable SaldosCuentasCorrientes(bool soloActivos)
        {
            return Consultar(
                "SELECT 'A cobrar' AS [Tipo], c.nombre AS [Cliente o proveedor], c.cuit AS [CUIT], cc.saldo_actual AS [Saldo], " + Activo("c") + " "
                + "FROM clientes c JOIN cuentas_corrientes cc ON cc.id_cliente = c.id_cliente "
                + "WHERE cc.saldo_actual <> 0 AND (@soloActivos = 0 OR c.estado = 1) "
                + "UNION ALL "
                + "SELECT 'A pagar', p.nombre, p.cuit, ccp.saldo_actual, " + Activo("p", false) + " "
                + "FROM proveedores p JOIN cuentas_corrientes_proveedor ccp ON ccp.id_proveedor = p.id_proveedor "
                + "WHERE ccp.saldo_actual <> 0 AND (@soloActivos = 0 OR p.estado = 1) "
                + "ORDER BY [Tipo], [Saldo] DESC", null, null, soloActivos);
        }

        // ------------------------------------------------------------ Procedimientos almacenados (BD/06_Reportes.sql y 03_Auditoria.sql)

        /// <summary>R1 – Compras y cumplimiento por proveedor (sp_reporte_compras_proveedor).</summary>
        public DataTable ComprasYCumplimiento(DateTime desde, DateTime hasta)
        {
            return Procedimiento("sp_reporte_compras_proveedor", "@desde", desde.Date, "@hasta", hasta.Date);
        }

        /// <summary>R2 – Antigüedad de la deuda con proveedores a una fecha de corte (sp_reporte_antiguedad_deuda).</summary>
        public DataTable AntiguedadDeuda(DateTime fechaCorte)
        {
            return Procedimiento("sp_reporte_antiguedad_deuda", "@fecha_corte", fechaCorte.Date);
        }

        /// <summary>R3 – Reposición sugerida (sp_reporte_reposicion).</summary>
        public DataTable ReposicionSugerida()
        {
            return Procedimiento("sp_reporte_reposicion");
        }

        /// <summary>A2 – Inicios y cierres de sesión (sp_reporte_sesiones): el detalle de las sesiones (primer resultado).</summary>
        public DataTable Sesiones(DateTime desde, DateTime hasta)
        {
            return Procedimiento("sp_reporte_sesiones", "@desde", desde.Date, "@hasta", hasta.Date);
        }

        /// <summary>A1 – Trazabilidad de una orden de compra (sp_reporte_trazabilidad_orden).</summary>
        public DataTable TrazabilidadOrden(string numero)
        {
            return Procedimiento("sp_reporte_trazabilidad_orden", "@numero", numero);
        }

        /// <summary>Ejecuta un procedimiento almacenado con pares nombre-valor de parámetros y devuelve su primer resultado.</summary>
        private static DataTable Procedimiento(string nombre, params object[] parametros)
        {
            DataTable tabla = new DataTable();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(nombre))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                for (int i = 0; i + 1 < parametros.Length; i += 2) cmd.Parametro((string)parametros[i], parametros[i + 1]);
                using (SqlDataReader r = cmd.ExecuteReader()) tabla.Load(r);
            }
            return tabla;
        }

        private static string Activo(string alias, bool conNombre = true)
        {
            return "CASE WHEN " + alias + ".estado = 1 THEN 'Sí' ELSE 'No' END" + (conNombre ? " AS [Activo]" : "");
        }

        private static DataTable ConsultarCliente(string sql, int idCliente, DateTime desde, DateTime hasta)
        {
            DataTable tabla = new DataTable();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@cliente", idCliente);
                cmd.Parametro("@desde", desde.Date);
                cmd.Parametro("@hasta", hasta.Date);
                using (SqlDataReader r = cmd.ExecuteReader()) tabla.Load(r);
            }
            return tabla;
        }

        private static DataTable Consultar(string sql, DateTime? desde, DateTime? hasta, bool soloActivos)
        {
            DataTable tabla = new DataTable();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                if (desde.HasValue) cmd.Parametro("@desde", desde.Value.Date);
                if (hasta.HasValue) cmd.Parametro("@hasta", hasta.Value.Date);
                cmd.Parametro("@soloActivos", soloActivos);
                using (SqlDataReader r = cmd.ExecuteReader()) tabla.Load(r);
            }
            return tabla;
        }
    }
}
