using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Backup de la base de datos: configuración del backup automático, backup manual y backups guardados.</summary>
    public partial class PantallaBackup : VistaBase
    {
        /// <summary>Horas de cada opción de cboFrecuencia (mismo orden que en el diseñador).</summary>
        private readonly List<int> horasFrecuencia = new List<int> { 6, 12, 24, 48, 168 };
        private readonly ControladorBackup controlador = new ControladorBackup();
        private ConfiguracionBackup configuracion;

        public PantallaBackup()
        {
            InitializeComponent();
            Titulo = "Backup";
            Subtitulo = "Copias de seguridad de la base de datos";
            Grillas.Preparar(grilla);

            chkAutomatico.CheckedChanged += (s, e) => cboFrecuencia.Enabled = chkAutomatico.Checked && chkAutomatico.Enabled;
            btnGuardar.Click += (s, e) => Ejecutar(() => { Guardar(); Notificar("Configuración del backup guardada"); });
            btnExaminar.Click += (s, e) => ElegirCarpeta();
            btnAbrirCarpeta.Click += (s, e) => Ejecutar(AbrirCarpeta);
            bool configurar = Accesos.Puede(CatalogoPermisos.BackupConfigurar);
            btnGuardar.Visible = configurar;
            btnBackupAhora.Visible = Accesos.Puede(CatalogoPermisos.BackupRealizar);
            btnRestaurar.Visible = Accesos.Puede(CatalogoPermisos.BackupRestaurar);
            if (!configurar) foreach (Control c in new Control[] { chkAutomatico, cboFrecuencia, btnExaminar }) c.Enabled = false;
            btnBackupAhora.Click += async (s, e) => await HacerBackup();
            btnRestaurar.Click += async (s, e) => await Restaurar();
            grilla.SelectionChanged += (s, e) => ActualizarBotonRestaurar();

            ControladorBackup.EstadoCambiado += AlCambiarEstado;
            Disposed += (s, e) => ControladorBackup.EstadoCambiado -= AlCambiarEstado;
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                configuracion = controlador.ObtenerConfiguracion();
                MostrarConfiguracion(configuracion);
                MostrarEstado();
            });
        }

        /// <summary>Actualiza el estado y la lista de backups sin pisar lo que se esté editando en la configuración.</summary>
        public void Refrescar()
        {
            if (configuracion == null) { Cargar(); return; }
            Ejecutar(() =>
            {
                configuracion.UltimoBackup = controlador.ObtenerConfiguracion().UltimoBackup;
                MostrarEstado();
            });
        }

        private void AlCambiarEstado(object sender, EventArgs e)
        {
            if (!IsDisposed) Refrescar();
        }

        private void MostrarConfiguracion(ConfiguracionBackup c)
        {
            chkAutomatico.Checked = c.Automatico;
            int indice = horasFrecuencia.IndexOf(c.FrecuenciaHoras);
            if (indice < 0)
            {
                horasFrecuencia.Add(c.FrecuenciaHoras);
                cboFrecuencia.Items.Add("Cada " + c.FrecuenciaHoras + " horas");
                indice = horasFrecuencia.Count - 1;
            }
            cboFrecuencia.SelectedIndex = indice;
            cboFrecuencia.Enabled = c.Automatico;
            nudCopias.Value = Math.Max(nudCopias.Minimum, Math.Min(nudCopias.Maximum, c.CopiasAConservar));
            txtCarpeta.Text = c.Carpeta;
        }

        private void MostrarEstado()
        {
            bool enCurso = ControladorBackup.EnCurso;
            btnBackupAhora.Enabled = !enCurso;
            btnBackupAhora.Text = enCurso && !ControladorBackup.Restaurando ? "Haciendo backup..." : "Hacer backup ahora";
            lblEstado.ForeColor = enCurso ? Tema.Azul : Tema.TextoSuave;
            if (ControladorBackup.Restaurando)
                lblEstado.Text = "Restaurando la base de datos. Esperá a que termine; después vas a tener que volver a iniciar sesión.";
            else if (enCurso)
                lblEstado.Text = "Se está haciendo el backup de la base de datos. Podés seguir usando el sistema mientras tanto.";
            else
                lblEstado.Text = "Copias de seguridad completas de la base de datos. Se hacen en segundo plano, sin interrumpir el trabajo.";

            DateTime? ultimo = configuracion.UltimoBackup;
            indUltimo.Valor = ultimo.HasValue ? ultimo.Value.ToString("dd/MM/yyyy HH:mm") : "Nunca";
            indUltimo.Detalle = ultimo.HasValue ? Hace(ultimo.Value) : "Todavía no se hizo ningún backup";
            bool atrasado = !ultimo.HasValue || DateTime.Now - ultimo.Value > TimeSpan.FromHours(configuracion.FrecuenciaHoras * 2);
            indUltimo.ColorAcento = atrasado ? Tema.Naranja : Tema.Verde;

            if (configuracion.Automatico)
            {
                DateTime proximo = configuracion.ProximoBackup.Value;
                indProximo.Valor = proximo <= DateTime.Now ? "Pendiente" : proximo.ToString("dd/MM/yyyy HH:mm");
                indProximo.Detalle = proximo <= DateTime.Now ? "Se hace en los próximos minutos" : DescribirFrecuencia(configuracion.FrecuenciaHoras);
                indProximo.ColorAcento = Tema.Azul;
            }
            else
            {
                indProximo.Valor = "Desactivado";
                indProximo.Detalle = "Solo se hacen backups manuales";
                indProximo.ColorAcento = Tema.Gris;
            }

            CargarHistorial();
        }

        private void CargarHistorial()
        {
            grilla.Rows.Clear();
            List<ArchivoBackup> archivos;
            try
            {
                archivos = controlador.ListarBackups(configuracion.Carpeta);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
            {
                indGuardados.Valor = "—";
                indGuardados.Detalle = "No se puede leer la carpeta";
                lblResumen.Text = "No se puede leer " + configuracion.Carpeta + " desde este equipo.";
                ActualizarBotonRestaurar();
                return;
            }

            foreach (ArchivoBackup a in archivos)
            {
                int fila = grilla.Rows.Add(a.Fecha.ToString("dd/MM/yyyy HH:mm"), a.Nombre, FormatearTamano(a.Tamano ?? 0));
                grilla.Rows[fila].Tag = a;
            }
            ActualizarBotonRestaurar();
            indGuardados.Valor = archivos.Count.ToString();
            indGuardados.Detalle = archivos.Count == 0 ? "La carpeta está vacía" : "Ocupan " + FormatearTamano(archivos.Sum(a => a.Tamano ?? 0));
            lblResumen.Text = configuracion.Carpeta + "  ·  se conservan los últimos " + configuracion.CopiasAConservar;
        }

        private async Task HacerBackup()
        {
            try
            {
                if (configuracion != null && HayCambios()) Guardar();   // el backup usa la configuración guardada
                ArchivoBackup archivo = await controlador.RealizarBackupAsync(false);
                if (!IsDisposed) Notificar("Backup realizado: " + archivo.Nombre);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) Mensajes.Error(FindForm(), ex);
            }
        }

        private ArchivoBackup Seleccionado()
        {
            return grilla.CurrentRow == null ? null : grilla.CurrentRow.Tag as ArchivoBackup;
        }

        private void ActualizarBotonRestaurar()
        {
            btnRestaurar.Enabled = !ControladorBackup.EnCurso && Seleccionado() != null;
        }

        private async Task Restaurar()
        {
            ArchivoBackup archivo = Seleccionado();
            if (archivo == null) return;
            Form ventana = FindForm();
            string mensaje = "Vas a restaurar la base de datos con el backup del " + archivo.Fecha.ToString("dd/MM/yyyy HH:mm")
                + " (" + archivo.Nombre + ").\n\n"
                + "• Se pierde todo lo que se registró después de esa fecha.\n"
                + "• Antes se hace un backup del estado actual, por si necesitás volver atrás.\n"
                + "• Los demás usuarios conectados al sistema quedan desconectados.\n"
                + "• Al terminar vas a tener que volver a iniciar sesión.\n\n"
                + "¿Querés restaurar la base de datos?";
            if (!Mensajes.ConfirmarPeligro(ventana, mensaje, "Restaurar backup")) return;

            PantallaPrincipal principal = Principal;
            ArchivoBackup previo;
            ventana.Enabled = false;   // nadie usa la base mientras se reemplaza
            ventana.Cursor = Cursors.WaitCursor;
            try
            {
                previo = await controlador.RestaurarAsync(archivo);
            }
            catch (Exception ex)
            {
                ventana.Enabled = true;
                ventana.Cursor = Cursors.Default;
                Mensajes.Error(ventana, ex);
                return;
            }
            ventana.Enabled = true;
            ventana.Cursor = Cursors.Default;
            MessageBox.Show(ventana, "La base de datos se restauró con el backup " + archivo.Nombre + ".\n\n"
                + "El estado anterior quedó guardado en " + previo.Nombre + ".\n\nVolvé a iniciar sesión para seguir trabajando.",
                "Backup restaurado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (principal != null) principal.VolverAlLogin();
        }

        private ConfiguracionBackup LeerFormulario()
        {
            return new ConfiguracionBackup
            {
                Automatico = chkAutomatico.Checked,
                FrecuenciaHoras = horasFrecuencia[Math.Max(0, cboFrecuencia.SelectedIndex)],
                CopiasAConservar = (int)nudCopias.Value,
                Carpeta = txtCarpeta.Text,
                UltimoBackup = configuracion == null ? null : configuracion.UltimoBackup
            };
        }

        private bool HayCambios()
        {
            ConfiguracionBackup f = LeerFormulario();
            return f.Automatico != configuracion.Automatico
                || f.FrecuenciaHoras != configuracion.FrecuenciaHoras
                || f.CopiasAConservar != configuracion.CopiasAConservar
                || !string.Equals((f.Carpeta ?? "").Trim(), configuracion.Carpeta, StringComparison.OrdinalIgnoreCase);
        }

        private void Guardar()
        {
            ConfiguracionBackup c = LeerFormulario();
            controlador.GuardarConfiguracion(c);
            configuracion = c;
            txtCarpeta.Text = c.Carpeta;
            MostrarEstado();
        }

        private void ElegirCarpeta()
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = "Carpeta donde se guardan los backups";
                d.UseDescriptionForTitle = true;
                string actual = (txtCarpeta.Text ?? "").Trim();
                if (Directory.Exists(actual)) d.SelectedPath = actual;
                if (d.ShowDialog(FindForm()) == DialogResult.OK) txtCarpeta.Text = d.SelectedPath;
            }
        }

        private void AbrirCarpeta()
        {
            string carpeta = (txtCarpeta.Text ?? "").Trim();
            if (!Directory.Exists(carpeta))
                throw new ReglaNegocioException("La carpeta " + carpeta + " todavía no existe o no se puede abrir desde este equipo. "
                    + "Se crea sola con el primer backup.");
            Process.Start(new ProcessStartInfo("explorer.exe", "\"" + carpeta + "\"") { UseShellExecute = true });
        }

        private string DescribirFrecuencia(int horas)
        {
            int indice = horasFrecuencia.IndexOf(horas);
            return indice >= 0 && indice < cboFrecuencia.Items.Count ? cboFrecuencia.Items[indice].ToString() : "Cada " + horas + " horas";
        }

        private static string Hace(DateTime fecha)
        {
            TimeSpan t = DateTime.Now - fecha;
            if (t.TotalMinutes < 1) return "Recién";
            if (t.TotalMinutes < 60) return "Hace " + (int)t.TotalMinutes + " min";
            if (t.TotalHours < 24) return "Hace " + (int)t.TotalHours + " h";
            int dias = (int)t.TotalDays;
            return "Hace " + dias + (dias == 1 ? " día" : " días");
        }

        private static string FormatearTamano(long bytes)
        {
            if (bytes < 1048576) return (bytes / 1024m).ToString("0", Tema.Cultura) + " KB";
            if (bytes < 1073741824) return (bytes / 1048576m).ToString("0.0", Tema.Cultura) + " MB";
            return (bytes / 1073741824m).ToString("0.00", Tema.Cultura) + " GB";
        }
    }
}
