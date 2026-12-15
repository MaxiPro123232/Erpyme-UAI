using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class ClienteRepository
    {
        private const string Columnas = "c.id_cliente, c.codigo, c.nombre, c.cuit, c.telefono, c.email, c.direccion, c.estado, c.condicion_iva, c.porcentaje_descuento, "
                                      + "ISNULL(cc.id_cuenta_corriente, 0) AS id_cuenta, ISNULL(cc.saldo_anterior, 0) AS saldo_anterior, "
                                      + "ISNULL(cc.debitos, 0) AS debitos, ISNULL(cc.creditos, 0) AS creditos, ISNULL(cc.saldo_actual, 0) AS saldo_actual ";

        public List<Cliente> Listar(string texto, bool? activos)
        {
            List<Cliente> lista = new List<Cliente>();
            string sql = "SELECT " + Columnas + "FROM clientes c "
                       + "LEFT JOIN cuentas_corrientes cc ON cc.id_cliente = c.id_cliente "
                       + "WHERE (@texto IS NULL OR c.nombre LIKE @texto OR c.cuit LIKE @texto OR c.codigo LIKE @texto) "
                       + "AND (@estado IS NULL OR c.estado = @estado) "
                       + "ORDER BY c.estado DESC, c.nombre";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                cmd.Parametro("@estado", activos);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public Cliente ObtenerPorId(int id)
        {
            string sql = "SELECT " + Columnas + "FROM clientes c "
                       + "LEFT JOIN cuentas_corrientes cc ON cc.id_cliente = c.id_cliente WHERE c.id_cliente = @id";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new ReglaNegocioException("No existe el cliente " + id + ".");
                    return Mapear(r);
                }
            }
        }

        /// <summary>Inserta o actualiza el cliente; en el alta crea también su cuenta corriente.</summary>
        public void Guardar(Cliente c)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            if (c.IdCliente == 0)
            {
                string sql = "INSERT INTO clientes (codigo, nombre, cuit, telefono, email, direccion, estado, condicion_iva, porcentaje_descuento) "
                           + "OUTPUT INSERTED.id_cliente VALUES (@codigo, @nombre, @cuit, @tel, @email, @dir, @estado, @condicion, @descuento)";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    CargarParametros(cmd, c);
                    c.IdCliente = cmd.Escalar();
                }
                using (SqlCommand cmd = bd.CrearComando(
                    "INSERT INTO cuentas_corrientes (id_cliente) OUTPUT INSERTED.id_cuenta_corriente VALUES (@id)"))
                {
                    cmd.Parametro("@id", c.IdCliente);
                    c.CuentaCorriente = new CuentaCorrienteCliente { IdCuenta = cmd.Escalar(), Cliente = c };
                }
            }
            else
            {
                string sql = "UPDATE clientes SET codigo = @codigo, nombre = @nombre, cuit = @cuit, telefono = @tel, "
                           + "email = @email, direccion = @dir, estado = @estado, condicion_iva = @condicion, "
                           + "porcentaje_descuento = @descuento WHERE id_cliente = @id";
                using (SqlCommand cmd = bd.CrearComando(sql))
                {
                    CargarParametros(cmd, c);
                    cmd.Parametro("@id", c.IdCliente);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarCuenta(CuentaCorrienteCliente cuenta)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "UPDATE cuentas_corrientes SET debitos = @deb, creditos = @cred, saldo_actual = @saldo WHERE id_cuenta_corriente = @id"))
            {
                cmd.Parametro("@deb", cuenta.Debitos);
                cmd.Parametro("@cred", cuenta.Creditos);
                cmd.Parametro("@saldo", cuenta.SaldoActual);
                cmd.Parametro("@id", cuenta.IdCuenta);
                cmd.ExecuteNonQuery();
            }
        }

        public void GuardarCobro(PagoCliente pago)
        {
            string sql = "INSERT INTO pagos (fecha, importe, forma_pago, observaciones, id_cuenta_corriente) "
                       + "OUTPUT INSERTED.id_pago VALUES (@fecha, @importe, @forma, @obs, @cuenta)";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@fecha", pago.Fecha.Date);
                cmd.Parametro("@importe", pago.Importe);
                cmd.Parametro("@forma", pago.FormaPago);
                cmd.Parametro("@obs", pago.Observaciones);
                cmd.Parametro("@cuenta", pago.CuentaCorriente.IdCuenta);
                pago.IdPago = cmd.Escalar();
            }
        }

        public List<PagoCliente> Cobros(int idCuenta)
        {
            List<PagoCliente> lista = new List<PagoCliente>();
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT id_pago, fecha, importe, forma_pago, observaciones FROM pagos WHERE id_cuenta_corriente = @id ORDER BY fecha DESC, id_pago DESC"))
            {
                cmd.Parametro("@id", idCuenta);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new PagoCliente
                        {
                            IdPago = r.Entero("id_pago"),
                            Fecha = r.Fecha("fecha"),
                            Importe = r.Decimal("importe"),
                            FormaPago = r.Texto("forma_pago"),
                            Observaciones = r.Texto("observaciones")
                        });
            }
            return lista;
        }

        public bool Existe(string columna, string valor, int idExcluir)
        {
            if (columna != "cuit" && columna != "codigo") throw new ArgumentException("Columna no válida");
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT COUNT(*) FROM clientes WHERE " + columna + " = @valor AND id_cliente <> @id"))
            {
                cmd.Parametro("@valor", valor);
                cmd.Parametro("@id", idExcluir);
                return cmd.Escalar() > 0;
            }
        }

        public string ProximoCodigo()
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(codigo, 4, 10) AS INT)), 0) + 1 FROM clientes WHERE codigo LIKE 'CLI%'"))
                return "CLI" + cmd.Escalar().ToString("000");
        }

        private void CargarParametros(SqlCommand cmd, Cliente c)
        {
            cmd.Parametro("@condicion", c.CondicionIva);
            cmd.Parametro("@codigo", c.Codigo);
            cmd.Parametro("@nombre", c.Nombre);
            cmd.Parametro("@cuit", c.Cuit);
            cmd.Parametro("@tel", c.Telefono);
            cmd.Parametro("@email", c.Email);
            cmd.Parametro("@dir", c.Direccion);
            cmd.Parametro("@estado", c.Estado);
            cmd.Parametro("@descuento", c.PorcentajeDescuento);
        }

        internal static Cliente Mapear(SqlDataReader r)
        {
            Cliente c = new Cliente
            {
                IdCliente = r.Entero("id_cliente"),
                Codigo = r.Texto("codigo"),
                Nombre = r.Texto("nombre"),
                Cuit = r.Texto("cuit"),
                Telefono = r.Texto("telefono"),
                Email = r.Texto("email"),
                Direccion = r.Texto("direccion"),
                Estado = r.Booleano("estado"),
                CondicionIva = r.TieneColumna("condicion_iva") ? r.Texto("condicion_iva") : Fiscal.ConsumidorFinal,
                PorcentajeDescuento = r.TieneColumna("porcentaje_descuento") ? r.Decimal("porcentaje_descuento") : 0
            };
            c.CuentaCorriente = new CuentaCorrienteCliente
            {
                IdCuenta = r.Entero("id_cuenta"),
                SaldoAnterior = r.Decimal("saldo_anterior"),
                Debitos = r.Decimal("debitos"),
                Creditos = r.Decimal("creditos"),
                SaldoActual = r.Decimal("saldo_actual"),
                Cliente = c
            };
            return c;
        }
    }
}
