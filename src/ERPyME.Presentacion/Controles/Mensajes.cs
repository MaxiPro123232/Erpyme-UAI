using System;
using System.Drawing;
using System.Windows.Forms;
using ERPyME.Dominio;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Mensajes al usuario: errores, confirmaciones y pedido de un texto (por ejemplo, un motivo).</summary>
    public static class Mensajes
    {
        public static void Error(IWin32Window dueno, Exception ex)
        {
            if (ex is ReglaNegocioException)
                MessageBox.Show(dueno, ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (ex is ApplicationException)
                MessageBox.Show(dueno, ex.Message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(dueno, "Ocurrió un error inesperado:\n\n" + ex.Message, "ERPyME", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmar(IWin32Window dueno, string mensaje, string titulo = "Confirmar")
        {
            return MessageBox.Show(dueno, mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Confirmación de una acción que no se puede deshacer: ícono de advertencia y "No" como opción por defecto.</summary>
        public static bool ConfirmarPeligro(IWin32Window dueno, string mensaje, string titulo)
        {
            return MessageBox.Show(dueno, mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                   MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Pide un texto obligatorio. Devuelve null si el usuario cancela.</summary>
        public static string PedirTexto(IWin32Window dueno, string titulo, string mensaje, string marcador)
        {
            using (DialogoTexto d = new DialogoTexto { Text = titulo, Titulo = titulo, Subtitulo = mensaje, Marcador = marcador })
            {
                return d.ShowDialog(dueno) == DialogResult.OK ? d.Respuesta : null;
            }
        }
    }
}
