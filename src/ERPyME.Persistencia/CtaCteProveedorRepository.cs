using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class CtaCteProveedorRepository
    {
        public CuentaCorrienteProveedor ObtenerPorProveedor(int idProveedor)
        {
            return ObtenerPorProveedor(idProveedor, false);
        }

        public CuentaCorrienteProveedor ObtenerPorProveedor(int idProveedor, bool conMovimientos)
        {
            CuentaCorrienteProveedor c;
            string sql = "SELECT id_cuenta_proveedor, saldo_anterior, debitos, creditos, saldo_actual, estado "
                       + "FROM cuentas_corrientes_proveedor WHERE id_proveedor = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", idProveedor);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("El proveedor no tiene cuenta corriente.");
                    c = new CuentaCorrienteProveedor
                    {
                        IdCuenta = r.Entero("id_cuenta_proveedor"),
                        SaldoAnterior = r.Decimal("saldo_anterior"),
                        Debitos = r.Decimal("debitos"),
                        Creditos = r.Decimal("creditos"),
                        SaldoActual = r.Decimal("saldo_actual"),
                        EstadoCuenta = r.Texto("estado")
                    };
                }
            }
            if (conMovimientos)
            {
                string sqlMov = "SELECT id_movimiento, fecha, tipo, importe, saldo_resultante, descripcion "
                              + "FROM movimientos_cuenta_proveedor WHERE id_cuenta_proveedor = @id ORDER BY fecha, id_movimiento";
                using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sqlMov))
                {
                    cmd.Parametro("@id", c.IdCuenta);
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            c.Movimientos.Add(new MovimientoCuentaProveedor
                            {
                                IdMovimiento = r.Entero("id_movimiento"),
                                Fecha = r.Fecha("fecha"),
                                Tipo = r.Texto("tipo"),
                                Importe = r.Decimal("importe"),
                                SaldoResultante = r.Decimal("saldo_resultante"),
                                Descripcion = r.Texto("descripcion"),
                                CuentaCorriente = c
                            });
                }
            }
            return c;
        }

        /// <summary>Actualiza los totales de la cuenta e inserta los movimientos nuevos (los que todavía no tienen id).</summary>
        public void Actualizar(CuentaCorrienteProveedor c)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            using (SqlCommand cmd = bd.CrearComando("UPDATE cuentas_corrientes_proveedor SET debitos = @deb, creditos = @cre, "
                                                  + "saldo_actual = @saldo WHERE id_cuenta_proveedor = @id"))
            {
                cmd.Parametro("@deb", c.Debitos);
                cmd.Parametro("@cre", c.Creditos);
                cmd.Parametro("@saldo", c.SaldoActual);
                cmd.Parametro("@id", c.IdCuenta);
                cmd.ExecuteNonQuery();
            }
            foreach (MovimientoCuentaProveedor m in c.Movimientos)
            {
                if (m.IdMovimiento != 0) continue;
                string sql = "INSERT INTO movimientos_cuenta_proveedor (fecha, tipo, importe, saldo_resultante, descripcion, "
                           + "id_cuenta_proveedor, id_recepcion, id_pago_proveedor) OUTPUT INSERTED.id_movimiento "
                           + "VALUES (@fecha, @tipo, @importe, @saldo, @desc, @cuenta, @rec, @pago)";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    cmd.Parametro("@fecha", m.Fecha);
                    cmd.Parametro("@tipo", m.Tipo);
                    cmd.Parametro("@importe", m.Importe);
                    cmd.Parametro("@saldo", m.SaldoResultante);
                    cmd.Parametro("@desc", m.Descripcion);
                    cmd.Parametro("@cuenta", c.IdCuenta);
                    cmd.Parametro("@rec", m.Recepcion == null ? (object)null : m.Recepcion.IdRecepcion);
                    cmd.Parametro("@pago", m.Pago == null ? (object)null : m.Pago.IdPagoProveedor);
                    m.IdMovimiento = cmd.Escalar();
                }
            }
        }

        public decimal DeudaTotal()
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ISNULL(SUM(saldo_actual), 0) FROM cuentas_corrientes_proveedor"))
                return System.Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
