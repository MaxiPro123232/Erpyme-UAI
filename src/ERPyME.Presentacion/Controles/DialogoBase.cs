using System;
using System.ComponentModel;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Formulario modal con encabezado, área de contenido y barra de botones.
    /// Los diálogos heredan de este formulario y agregan sus controles a <see cref="Contenido"/> y <see cref="Botonera"/> desde el diseñador.
    /// </summary>
    public partial class DialogoBase : Form
    {
        public DialogoBase()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            // Los rellenos de las zonas heredadas se fijan según los DPI al mostrar el diálogo:
            // el escalado automático de los diálogos hijos los volvería a escalar y quedarían más grandes.
            encabezado.Padding = new Padding(Tema.E(24), Tema.E(14), Tema.E(24), 0);
            Contenido.Padding = new Padding(Tema.E(24), Tema.E(16), Tema.E(24), Tema.E(8));
            Botonera.Padding = new Padding(Tema.E(18), Tema.E(14), Tema.E(18), 0);
            Icon = Tema.IconoApp;
            base.OnLoad(e);
        }

        /// <summary>Título que se muestra en el encabezado del diálogo.</summary>
        [Category("ERPyME"), DefaultValue("")]
        public string Titulo
        {
            get { return lblTitulo.Text; }
            set { lblTitulo.Text = value; }
        }

        /// <summary>Texto secundario debajo del título.</summary>
        [Category("ERPyME"), DefaultValue("")]
        public string Subtitulo
        {
            get { return lblSubtitulo.Text; }
            set { lblSubtitulo.Text = value; }
        }
    }
}
