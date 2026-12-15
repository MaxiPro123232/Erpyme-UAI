using System.Windows.Forms;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Pide un texto obligatorio (por ejemplo, el motivo de una anulación). Lo usa <see cref="Mensajes.PedirTexto"/>.</summary>
    public partial class DialogoTexto : DialogoBase
    {
        public DialogoTexto()
        {
            InitializeComponent();
            btnAceptar.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTexto.Text)) { txtTexto.Error = true; lblError.Text = "Este dato es obligatorio."; return; }
                DialogResult = DialogResult.OK;
            };
            Shown += (s, e) => txtTexto.Caja.Focus();
        }

        public string Marcador
        {
            get { return txtTexto.Marcador; }
            set { txtTexto.Marcador = value; }
        }

        /// <summary>Texto ingresado, sin espacios al principio ni al final.</summary>
        public string Respuesta
        {
            get { return txtTexto.Text.Trim(); }
        }
    }
}
