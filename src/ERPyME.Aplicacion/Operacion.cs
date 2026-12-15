using System;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Ejecuta una operación de escritura dentro de una transacción (RNF16):
    /// si algo falla se revierte todo y se informa un mensaje claro a la pantalla.
    /// </summary>
    internal static class Operacion
    {
        public static T EnTransaccion<T>(string descripcion, Func<T> accion)
        {
            ConexionBD bd = ConexionBD.ObtenerInstancia();
            try
            {
                bd.IniciarTransaccion();
                T resultado = accion();
                bd.ConfirmarTransaccion();
                return resultado;
            }
            catch (ReglaNegocioException)
            {
                bd.RevertirTransaccion();
                throw;
            }
            catch (Exception ex)
            {
                bd.RevertirTransaccion();
                throw new ApplicationException("No se pudo " + descripcion + ". " + ex.Message, ex);
            }
        }

        public static void EnTransaccion(string descripcion, Action accion)
        {
            EnTransaccion<bool>(descripcion, () => { accion(); return true; });
        }
    }
}
