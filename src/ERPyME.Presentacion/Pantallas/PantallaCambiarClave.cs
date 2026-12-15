using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Cambio de clave del usuario que inició sesión.</summary>
    public partial class PantallaCambiarClave : DialogoBase
    {
        public PantallaCambiarClave()
        {
            InitializeComponent();
            btnAceptar.Click += (s, e) =>
            {
                try
                {
                    new ControladorUsuario().CambiarMiClave(txtActual.Text, txtNueva.Text, txtRepetir.Text);
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    Mensajes.Error(this, ex);
                }
            };
            Shown += (s, e) => txtActual.Caja.Focus();
        }
    }
}
