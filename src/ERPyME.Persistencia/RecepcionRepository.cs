using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class RecepcionRepository
    {
        public Recepcion Guardar(Recepcion rec)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            rec.Numero = Utilidades.ProximoNumero("recepciones", "REC");
            string sql = "INSERT INTO recepciones (numero, fecha, numero_remito, tipo_comprobante, numero_comprobante, importe, "
                       + "observaciones, id_orden_compra, id_usuario) OUTPUT INSERTED.id_recepcion "
                       + "VALUES (@numero, @fecha, @remito, @tipo, @comprobante, @importe, @obs, @oc, @usuario)";
            using (SqlCommand cmd = bd.CrearComando(sql))
            {
                cmd.Parametro("@numero", rec.Numero);
                cmd.Parametro("@fecha", rec.Fecha.Date);
                cmd.Parametro("@remito", rec.NumeroRemito);
                cmd.Parametro("@tipo", rec.TieneComprobante() ? rec.TipoComprobante : null);
                cmd.Parametro("@comprobante", rec.TieneComprobante() ? rec.NumeroComprobante : null);
                cmd.Parametro("@importe", rec.Importe);
                cmd.Parametro("@obs", rec.Observaciones);
                cmd.Parametro("@oc", rec.OrdenCompra.IdOrdenCompra);
                cmd.Parametro("@usuario", rec.Usuario.IdUsuario);
                rec.IdRecepcion = cmd.Escalar();
            }
            foreach (DetalleRecepcion det in rec.Detalles)
            {
                string sqlDet = "INSERT INTO detalle_recepcion (id_recepcion, id_detalle_orden, cantidad_recibida, subtotal) "
                              + "OUTPUT INSERTED.id_detalle_recepcion VALUES (@rec, @det, @cant, @sub)";
                using (SqlCommand cmd = bd.CrearComando(sqlDet))
                {
                    cmd.Parametro("@rec", rec.IdRecepcion);
                    cmd.Parametro("@det", det.DetalleOrden.IdDetalle);
                    cmd.Parametro("@cant", det.CantidadRecibida);
                    cmd.Parametro("@sub", det.Subtotal);
                    det.IdDetalleRecepcion = cmd.Escalar();
                }
            }
            return rec;
        }

        /// <summary>Recepciones registradas sin factura: su importe todavía no se debitó en la cuenta del proveedor.</summary>
        public List<Recepcion> ListarSinComprobante()
        {
            List<Recepcion> lista = new List<Recepcion>();
            string sql = "SELECT r.id_recepcion, r.numero, r.fecha, r.numero_remito, r.importe, r.observaciones, "
                       + "oc.id_orden_compra, oc.numero AS oc_numero, p.id_proveedor, p.nombre AS proveedor "
                       + "FROM recepciones r JOIN ordenes_compra oc ON oc.id_orden_compra = r.id_orden_compra "
                       + "JOIN proveedores p ON p.id_proveedor = oc.id_proveedor "
                       + "WHERE r.numero_comprobante IS NULL OR LTRIM(r.numero_comprobante) = '' ORDER BY r.fecha, r.numero";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                {
                    OrdenCompra oc = new OrdenCompra
                    {
                        IdOrdenCompra = r.Entero("id_orden_compra"),
                        Numero = r.Texto("oc_numero"),
                        Proveedor = new Proveedor { IdProveedor = r.Entero("id_proveedor"), Nombre = r.Texto("proveedor") }
                    };
                    lista.Add(new Recepcion(oc, r.Texto("numero_remito"), null, null, r.Fecha("fecha"), null)
                    {
                        IdRecepcion = r.Entero("id_recepcion"),
                        Numero = r.Texto("numero"),
                        Importe = r.Decimal("importe"),
                        Observaciones = r.Texto("observaciones")
                    });
                }
            return lista;
        }

        public void RegistrarComprobante(Recepcion rec)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "UPDATE recepciones SET tipo_comprobante = @tipo, numero_comprobante = @num WHERE id_recepcion = @id "
                + "AND (numero_comprobante IS NULL OR LTRIM(numero_comprobante) = '')"))
            {
                cmd.Parametro("@tipo", rec.TipoComprobante);
                cmd.Parametro("@num", rec.NumeroComprobante);
                cmd.Parametro("@id", rec.IdRecepcion);
                if (cmd.ExecuteNonQuery() == 0) throw new ReglaNegocioException("La recepción " + rec.Numero + " ya tiene comprobante cargado.");
            }
        }

        /// <summary>Un mismo comprobante no puede repetirse para el mismo proveedor.</summary>
        public bool ExisteComprobante(int idProveedor, string tipo, string numero)
        {
            string sql = "SELECT COUNT(*) FROM recepciones r JOIN ordenes_compra oc ON oc.id_orden_compra = r.id_orden_compra "
                       + "WHERE oc.id_proveedor = @prov AND r.tipo_comprobante = @tipo AND r.numero_comprobante = @num";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@prov", idProveedor);
                cmd.Parametro("@tipo", tipo);
                cmd.Parametro("@num", numero);
                return cmd.Escalar() > 0;
            }
        }
    }
}
