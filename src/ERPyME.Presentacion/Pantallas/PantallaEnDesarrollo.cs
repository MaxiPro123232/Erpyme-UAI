namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Pantalla para los módulos que se incorporarán en próximas iteraciones.</summary>
    public partial class PantallaEnDesarrollo : VistaBase
    {
        public PantallaEnDesarrollo() : this("Módulo", Estilo.Iconos.Construccion, "una próxima iteración") { }

        public PantallaEnDesarrollo(string modulo, string icono, string iteracion)
        {
            InitializeComponent();
            Titulo = modulo;
            Subtitulo = "Módulo planificado para " + iteracion;
            lblIcono.Text = icono;
            lblTitulo.Text = modulo + " en desarrollo";
            lblDetalle.Text = "Este módulo forma parte del plan de iteraciones del proyecto y se incorporará en " + iteracion + ".\nLa base de datos ya contiene sus tablas.";
        }
    }
}
