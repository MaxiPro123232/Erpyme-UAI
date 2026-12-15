using System;
using System.Collections.Generic;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Consultar auditoría: acciones registradas por usuario y período, con exportación e impresión.</summary>
    public partial class PantallaAuditoria : VistaBase
    {
        private readonly ControladorAuditoria controlador = new ControladorAuditoria();

        public PantallaAuditoria()
        {
            InitializeComponent();
            Titulo = "Auditoría";
            Subtitulo = "Registro de las operaciones realizadas por cada usuario";

            dtpDesde.Value = DateTime.Today.AddMonths(-3);
            dtpHasta.Value = DateTime.Today;
            cboUsuario.Items.Add("Todos los usuarios");
            List<Usuario> usuarios = controlador.Usuarios();
            foreach (Usuario u in usuarios) cboUsuario.Items.Add(u.NombreUsuario + " - " + u.NombreCompleto);
            cboUsuario.Tag = usuarios;
            cboUsuario.SelectedIndex = 0;
            Grillas.Preparar(grilla);

            dtpDesde.ValueChanged += (s, e) => Cargar();
            dtpHasta.ValueChanged += (s, e) => Cargar();
            cboUsuario.SelectedIndexChanged += (s, e) => Cargar();
            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            btnExportar.Visible = btnImprimir.Visible = Accesos.Puede(CatalogoPermisos.AuditoriaExportar);
            btnExportar.Click += (s, e) => Ejecutar(() => { if (Grillas.ExportarCsv(grilla, FindForm(), "auditoria")) Notificar("Auditoría exportada"); });
            btnImprimir.Click += (s, e) => Ejecutar(() => ImpresionGrilla.VistaPrevia(grilla, FindForm(), "Auditoría del sistema", DescribirFiltros()));
        }

        /// <summary>Todos los filtros usados, para el encabezado de la impresión.</summary>
        private string DescribirFiltros()
        {
            string texto = "Período " + Tema.Fecha(dtpDesde.Value) + " al " + Tema.Fecha(dtpHasta.Value)
                         + " · Usuario: " + (cboUsuario.SelectedIndex <= 0 ? "todos" : cboUsuario.Text);
            if (!string.IsNullOrWhiteSpace(txtBuscar.Text)) texto += " · Texto: \"" + txtBuscar.Text.Trim() + "\"";
            return texto;
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                List<Usuario> usuarios = (List<Usuario>)cboUsuario.Tag;
                int idUsuario = cboUsuario.SelectedIndex <= 0 ? 0 : usuarios[cboUsuario.SelectedIndex - 1].IdUsuario;
                List<Auditoria> lista = controlador.Consultar(dtpDesde.Value, dtpHasta.Value, idUsuario, txtBuscar.Text);
                grilla.Rows.Clear();
                foreach (Auditoria a in lista)
                    grilla.Rows.Add(a.FechaHora.ToString("dd/MM/yyyy HH:mm"), a.Usuario.NombreUsuario + " (" + a.Usuario.NombreCompleto + ")", a.Accion, a.Detalle);
                lblResumen.Text = lista.Count + " registros" + (lista.Count >= 2000 ? " (se muestran los 2000 más recientes; acotá el período)" : "");
            });
        }
    }
}
