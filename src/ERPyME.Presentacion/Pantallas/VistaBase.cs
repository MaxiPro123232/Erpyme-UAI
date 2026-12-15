using System;
using System.Windows.Forms;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Base de las pantallas que se muestran dentro de la ventana principal.</summary>
    public class VistaBase : UserControl
    {
        public string Titulo { get; protected set; }
        public string Subtitulo { get; protected set; }

        public VistaBase()
        {
            BackColor = Tema.Fondo;
            Font = Tema.Fuente;
            Dock = DockStyle.Fill;
            Padding = new Padding(24, 18, 24, 24);
            DoubleBuffered = true;
        }

        /// <summary>Se llama cada vez que la vista se muestra; recarga los datos.</summary>
        public virtual void Cargar() { }

        protected PantallaPrincipal Principal
        {
            get { return FindForm() as PantallaPrincipal; }
        }

        protected void Ejecutar(Action accion)
        {
            Cursor = Cursors.WaitCursor;
            try { accion(); }
            catch (Exception ex) { Mensajes.Error(FindForm(), ex); }
            finally { Cursor = Cursors.Default; }
        }

        protected void Notificar(string mensaje, TipoNotificacion tipo = TipoNotificacion.Exito)
        {
            Notificador.Mostrar(FindForm(), mensaje, tipo);
        }
    }
}
