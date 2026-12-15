using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class AuditoriaRepository
    {
        public void Guardar(Auditoria aud)
        {
            string sql = "INSERT INTO auditorias (fecha_hora, accion, detalle, id_usuario, id_venta, id_orden_compra, id_recepcion, id_pago_proveedor) "
                       + "VALUES (@fh, @accion, @detalle, @usuario, @venta, @oc, @rec, @pago)";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@fh", aud.FechaHora);
                cmd.Parametro("@accion", aud.Accion);
                cmd.Parametro("@detalle", aud.Detalle);
                cmd.Parametro("@usuario", aud.Usuario.IdUsuario);
                cmd.Parametro("@venta", aud.Venta == null ? (object)null : aud.Venta.IdVenta);
                cmd.Parametro("@oc", aud.OrdenCompra == null ? (object)null : aud.OrdenCompra.IdOrdenCompra);
                cmd.Parametro("@rec", aud.Recepcion == null ? (object)null : aud.Recepcion.IdRecepcion);
                cmd.Parametro("@pago", aud.Pago == null ? (object)null : aud.Pago.IdPagoProveedor);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Registra un inicio de sesión (EXITOSO) o un intento fallido (FALLIDO, con su motivo) en auditoria_sesiones y
        /// devuelve el identificador de la sesión (Anexo F).
        /// </summary>
        public int RegistrarInicioSesion(int? idUsuario, string usuario, string equipo, bool exitoso, string motivo)
        {
            string sql = "INSERT INTO auditoria_sesiones (id_usuario, usuario, equipo, resultado, motivo) OUTPUT INSERTED.id_sesion "
                       + "VALUES (@id, @usuario, @equipo, @resultado, @motivo)";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@id", idUsuario);
                cmd.Parametro("@usuario", Recortar(usuario, 50));
                cmd.Parametro("@equipo", Recortar(equipo, 100));
                cmd.Parametro("@resultado", exitoso ? "EXITOSO" : "FALLIDO");
                cmd.Parametro("@motivo", Recortar(motivo, 200));
                return cmd.Escalar();
            }
        }

        /// <summary>Registra la fecha y hora de salida de una sesión.</summary>
        public void RegistrarCierreSesion(int idSesion)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(
                "UPDATE auditoria_sesiones SET fecha_fin = SYSDATETIME() WHERE id_sesion = @id AND fecha_fin IS NULL"))
            {
                cmd.Parametro("@id", idSesion);
                cmd.ExecuteNonQuery();
            }
        }

        private static string Recortar(string texto, int largo)
        {
            return texto == null || texto.Length <= largo ? texto : texto.Substring(0, largo);
        }

        public List<Auditoria> ListarRecientes(int cantidad)
        {
            return Listar(null, null, 0, null, cantidad);
        }

        /// <summary>Consulta de auditoría con filtros opcionales por período, usuario y texto (acción o detalle).</summary>
        public List<Auditoria> Listar(DateTime? desde, DateTime? hasta, int idUsuario, string texto, int maximo)
        {
            List<Auditoria> lista = new List<Auditoria>();
            string sql = "SELECT TOP (@cant) a.id_auditoria, a.fecha_hora, a.accion, a.detalle, u.id_usuario, u.usuario, u.nombre, u.apellido "
                       + "FROM auditorias a JOIN usuarios u ON u.id_usuario = a.id_usuario "
                       + "WHERE (@desde IS NULL OR a.fecha_hora >= @desde) AND (@hasta IS NULL OR a.fecha_hora < @hasta) "
                       + "AND (@usuario = 0 OR a.id_usuario = @usuario) "
                       + "AND (@texto IS NULL OR a.accion LIKE @texto OR a.detalle LIKE @texto) "
                       + "ORDER BY a.fecha_hora DESC, a.id_auditoria DESC";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@cant", maximo);
                cmd.Parametro("@desde", desde.HasValue ? desde.Value.Date : (object)null);
                cmd.Parametro("@hasta", hasta.HasValue ? hasta.Value.Date.AddDays(1) : (object)null);
                cmd.Parametro("@usuario", idUsuario);
                cmd.Parametro("@texto", string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%");
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new Auditoria
                        {
                            IdAuditoria = r.Entero("id_auditoria"),
                            FechaHora = r.Fecha("fecha_hora"),
                            Accion = r.Texto("accion"),
                            Detalle = r.Texto("detalle"),
                            Usuario = new Usuario { IdUsuario = r.Entero("id_usuario"), NombreUsuario = r.Texto("usuario"), Nombre = r.Texto("nombre"), Apellido = r.Texto("apellido") }
                        });
            }
            return lista;
        }
    }
}
