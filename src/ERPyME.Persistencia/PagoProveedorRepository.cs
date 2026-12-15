using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class PagoProveedorRepository
    {
        public PagoProveedor Guardar(PagoProveedor pago)
        {
            pago.Numero = Utilidades.ProximoNumero("pagos_proveedor", "PAG");
            string sql = "INSERT INTO pagos_proveedor (numero, fecha, importe, forma_pago, referencia, observaciones, id_proveedor, id_usuario) "
                       + "OUTPUT INSERTED.id_pago_proveedor VALUES (@numero, @fecha, @importe, @forma, @ref, @obs, @prov, @usuario)";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@numero", pago.Numero);
                cmd.Parametro("@fecha", pago.Fecha.Date);
                cmd.Parametro("@importe", pago.Importe);
                cmd.Parametro("@forma", pago.FormaPago);
                cmd.Parametro("@ref", pago.Referencia);
                cmd.Parametro("@obs", pago.Observaciones);
                cmd.Parametro("@prov", pago.Proveedor.IdProveedor);
                cmd.Parametro("@usuario", pago.Usuario.IdUsuario);
                pago.IdPagoProveedor = cmd.Escalar();
            }
            return pago;
        }
    }
}
