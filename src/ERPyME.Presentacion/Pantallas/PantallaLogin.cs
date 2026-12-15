using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Persistencia;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>CU01 - Iniciar sesión (prototipo 1).</summary>
    public partial class PantallaLogin : Form
    {
        private readonly ControladorSeguridad controlador = new ControladorSeguridad();

        public PantallaLogin()
        {
            InitializeComponent();
            Icon = Estilo.Tema.IconoApp;
            btnIngresar.Click += Ingresar;
            txtUsuario.TextoCambiado += (s, e) => LimpiarError();
            txtClave.TextoCambiado += (s, e) => LimpiarError();
            Shown += (s, e) => txtUsuario.Caja.Focus();
        }

        private void LimpiarError()
        {
            lblError.Text = "";
            txtUsuario.Error = false;
            txtClave.Error = false;
        }

        private void Ingresar(object sender, EventArgs e)
        {
            btnIngresar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                string error;
                if (!ConexionBD.ObtenerInstancia().ProbarConexion(out error))
                {
                    lblError.Text = "No se pudo conectar con la base de datos.";
                    MessageBox.Show(this, "Revisá que SQL Server esté iniciado y que la cadena de conexión sea correcta "
                        + "(la base ERPyME se crea sola la primera vez).\n\n"
                        + "Cadena de conexión:\n" + ConexionBD.CadenaConexion + "\n\nDetalle: " + error,
                        "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                controlador.IniciarSesion(txtUsuario.Text, txtClave.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                txtUsuario.Error = true;
                txtClave.Error = true;
                txtClave.Caja.SelectAll();
                txtClave.Caja.Focus();
            }
            finally
            {
                btnIngresar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
