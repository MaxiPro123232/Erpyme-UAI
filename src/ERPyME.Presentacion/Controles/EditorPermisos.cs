using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Dominio;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Editor de permisos con el máximo detalle: una fila por módulo (Clientes, Ventas, Backup…) con una casilla por
    /// acción (Consultar, Agregar, Modificar, Activar / desactivar…), agrupadas por sección como el menú lateral.
    /// <list type="bullet">
    /// <item>La casilla del módulo marca o desmarca todas sus acciones (queda a medias si hay algunas).</item>
    /// <item>Marcar cualquier acción marca también "Consultar" (sin entrar a la pantalla no se puede hacer nada);
    /// desmarcar "Consultar" desmarca las demás.</item>
    /// <item>Las acciones que ya da un grupo (<see cref="EstablecerHeredados"/>) se ven marcadas y bloqueadas, con el
    /// nombre del grupo en el tooltip; solo se pueden sumar permisos individuales.</item>
    /// </list>
    /// </summary>
    public class EditorPermisos : UserControl
    {
        private class Fila
        {
            public ModuloPermiso Modulo;
            public CheckBox Todo;
            public Label Resumen;
            public List<CheckBox> Acciones = new List<CheckBox>();
        }

        private readonly TableLayoutPanel tabla;
        private readonly Label lblAyuda;
        private readonly ToolTip tip = new ToolTip { AutoPopDelay = 10000 };
        private readonly List<Fila> filas = new List<Fila>();
        private readonly Dictionary<string, Permiso> permisos = new Dictionary<string, Permiso>();
        private Dictionary<string, List<string>> heredados = new Dictionary<string, List<string>>();
        private HashSet<string> individuales = new HashSet<string>();
        private bool actualizando;
        private bool soloLectura;
        private bool todoPermitido;

        /// <summary>Cambió la selección de permisos individuales.</summary>
        public event EventHandler Cambio;

        public EditorPermisos()
        {
            BackColor = Color.White;
            Font = Tema.Fuente;
            AutoScroll = true;
            Padding = new Padding(0, 0, 8, 8);

            tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                BackColor = Color.White,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            // la columna de módulos se ajusta al nombre más largo (y a la escala de la pantalla)
            int anchoModulos = Math.Max(Tema.E(230), CatalogoPermisos.Modulos.Max(m => TextRenderer.MeasureText(m.Nombre, Tema.FuenteNegrita).Width) + Tema.E(48));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, anchoModulos));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            lblAyuda = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Tema.TextoSuave,
                Font = Tema.FuentePequena,
                Padding = new Padding(10, 6, 10, 0),
                Text = "Marcá el módulo para darle todas sus acciones, o elegí acción por acción. "
                     + "Las casillas grises ya las da un grupo del usuario (pasá el mouse para ver cuál)."
            };
            Controls.Add(tabla);
            Controls.Add(lblAyuda);
            Construir();
        }

        /// <summary>Texto de ayuda que se muestra arriba de la lista (vacío para ocultarlo).</summary>
        [Category("ERPyME")]
        public string Ayuda
        {
            get { return lblAyuda.Text; }
            set { lblAyuda.Text = value; lblAyuda.Visible = !string.IsNullOrEmpty(value); }
        }

        private void Construir()
        {
            tabla.SuspendLayout();
            string seccion = null;
            foreach (ModuloPermiso m in CatalogoPermisos.Modulos)
            {
                if (m.Seccion != seccion)
                {
                    seccion = m.Seccion;
                    Label titulo = new Label
                    {
                        Text = seccion.ToUpper(),
                        Font = new Font("Segoe UI Semibold", 7.75f),
                        ForeColor = Color.FromArgb(120, 138, 176),
                        AutoSize = false,
                        Height = 28,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.BottomLeft,
                        Padding = new Padding(10, 0, 0, 4),
                        Margin = new Padding(0)
                    };
                    tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tabla.Controls.Add(titulo, 0, tabla.RowCount);
                    tabla.SetColumnSpan(titulo, 2);
                    tabla.RowCount++;
                }

                Fila fila = new Fila { Modulo = m };
                Panel izquierda = new Panel { Dock = DockStyle.Fill, Height = 34, Margin = new Padding(0), BackColor = Color.White };
                fila.Todo = new CheckBox
                {
                    Text = m.Nombre,
                    Font = Tema.FuenteNegrita,
                    ForeColor = Tema.Texto,
                    AutoSize = false,
                    Dock = DockStyle.Top,
                    Height = 26,
                    Padding = new Padding(10, 0, 0, 0),
                    ThreeState = false,
                    Cursor = Cursors.Hand
                };
                fila.Resumen = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 18,
                    Font = Tema.FuentePequena,
                    ForeColor = Tema.TextoSuave,
                    Padding = new Padding(28, 0, 0, 0)
                };
                izquierda.Controls.Add(fila.Resumen);
                izquierda.Controls.Add(fila.Todo);
                izquierda.Height = 48;

                FlowLayoutPanel acciones = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    WrapContents = true,
                    Margin = new Padding(0, 2, 0, 6),
                    Padding = new Padding(0),
                    BackColor = Color.White
                };
                foreach (AccionPermiso a in m.Acciones)
                {
                    CheckBox c = new CheckBox
                    {
                        Text = a.Nombre,
                        Tag = a,
                        AutoSize = true,
                        ForeColor = Tema.Texto,
                        Margin = new Padding(0, 3, 18, 3),
                        Cursor = Cursors.Hand
                    };
                    if (!string.IsNullOrEmpty(a.Ayuda)) tip.SetToolTip(c, a.Ayuda);
                    c.CheckedChanged += (s, e) => AccionCambiada(fila, (CheckBox)s);
                    fila.Acciones.Add(c);
                    acciones.Controls.Add(c);
                }
                fila.Todo.Click += (s, e) => ModuloClic(fila);

                tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tabla.Controls.Add(izquierda, 0, tabla.RowCount);
                tabla.Controls.Add(acciones, 1, tabla.RowCount);
                tabla.RowCount++;
                // línea divisoria entre módulos
                Panel linea = new Panel { Height = 1, Dock = DockStyle.Fill, BackColor = Tema.Borde, Margin = new Padding(10, 0, 10, 0) };
                tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
                tabla.Controls.Add(linea, 0, tabla.RowCount);
                tabla.SetColumnSpan(linea, 2);
                tabla.RowCount++;
                filas.Add(fila);
            }
            tabla.ResumeLayout(true);
            ActualizarResumenes();
        }

        /// <summary>Permisos que existen en la base (para devolver los objetos con su id).</summary>
        public void CargarPermisos(IEnumerable<Permiso> disponibles)
        {
            permisos.Clear();
            foreach (Permiso p in disponibles) permisos[p.Codigo] = p;
            foreach (Fila f in filas)
                foreach (CheckBox c in f.Acciones)
                    c.Visible = Disponible(c);
            Refrescar();
        }

        /// <summary>Acciones que da cada grupo del usuario: código de acción → nombres de los grupos.</summary>
        public void EstablecerHeredados(Dictionary<string, List<string>> deGrupos)
        {
            heredados = deGrupos ?? new Dictionary<string, List<string>>();
            Refrescar();
        }

        /// <summary>Solo muestra los permisos, sin poder cambiarlos.</summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool SoloLectura
        {
            get { return soloLectura; }
            set { soloLectura = value; Refrescar(); }
        }

        /// <summary>El usuario o grupo es administrador: tiene todo y no hace falta elegir nada.</summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool TodoPermitido
        {
            get { return todoPermitido; }
            set { todoPermitido = value; Refrescar(); }
        }

        /// <summary>Permisos individuales marcados (sin contar los que ya da un grupo).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Permiso> Seleccionados
        {
            get
            {
                return individuales.Where(codigo => permisos.ContainsKey(codigo) && !heredados.ContainsKey(codigo))
                    .Select(codigo => permisos[codigo]).ToList();
            }
            set
            {
                individuales = new HashSet<string>((value ?? new List<Permiso>()).Select(p => p.Codigo));
                Refrescar();
            }
        }

        private static string Codigo(CheckBox c)
        {
            return ((AccionPermiso)c.Tag).Codigo;
        }

        /// <summary>La acción existe en la base (si todavía no se cargaron los permisos, se muestran todas).</summary>
        private bool Disponible(CheckBox c)
        {
            return permisos.Count == 0 || permisos.ContainsKey(Codigo(c));
        }

        /// <summary>Marca cada casilla según lo individual, lo heredado de los grupos, el modo solo lectura y el administrador.</summary>
        private void Refrescar()
        {
            actualizando = true;
            foreach (Fila f in filas)
            {
                foreach (CheckBox c in f.Acciones)
                {
                    AccionPermiso a = (AccionPermiso)c.Tag;
                    List<string> grupos;
                    bool heredado = heredados.TryGetValue(a.Codigo, out grupos);
                    c.Checked = todoPermitido || heredado || individuales.Contains(a.Codigo);
                    c.Enabled = !soloLectura && !todoPermitido && !heredado;
                    c.ForeColor = heredado || todoPermitido ? Tema.TextoSuave : Tema.Texto;
                    if (todoPermitido) tip.SetToolTip(c, "Los administradores tienen todos los permisos");
                    else if (heredado)
                        tip.SetToolTip(c, "Lo da el grupo: " + string.Join(", ", grupos) + (string.IsNullOrEmpty(a.Ayuda) ? "" : "\n" + a.Ayuda));
                    else tip.SetToolTip(c, a.Ayuda);
                }
                f.Todo.Enabled = !soloLectura && !todoPermitido && f.Acciones.Any(c => c.Enabled && Disponible(c));
            }
            actualizando = false;
            ActualizarResumenes();
        }

        private void ModuloClic(Fila fila)
        {
            if (soloLectura || todoPermitido) return;
            List<CheckBox> libres = fila.Acciones.Where(c => c.Enabled && Disponible(c)).ToList();
            bool marcar = libres.Any(c => !c.Checked);
            foreach (CheckBox c in libres)
                if (marcar) individuales.Add(Codigo(c)); else individuales.Remove(Codigo(c));
            Refrescar();
            Cambio?.Invoke(this, EventArgs.Empty);
        }

        private void AccionCambiada(Fila fila, CheckBox c)
        {
            if (actualizando) return;
            if (c.Checked) individuales.Add(Codigo(c)); else individuales.Remove(Codigo(c));
            AccionPermiso consultar = fila.Modulo.Consultar;
            if (consultar != null)
            {
                if (c.Tag == consultar && !c.Checked)
                {
                    // sin consultar no se puede entrar a la pantalla: se quitan las demás acciones individuales
                    foreach (CheckBox x in fila.Acciones) individuales.Remove(Codigo(x));
                }
                else if (c.Tag != consultar && c.Checked)
                    individuales.Add(consultar.Codigo);
            }
            Refrescar();
            Cambio?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Casilla del módulo (marcada, a medias o vacía) y el texto "3 de 5 acciones".</summary>
        private void ActualizarResumenes()
        {
            bool antes = actualizando;
            actualizando = true;
            foreach (Fila f in filas)
            {
                List<CheckBox> disponibles = f.Acciones.Where(Disponible).ToList();
                int marcadas = disponibles.Count(c => c.Checked);
                f.Todo.CheckState = marcadas == 0 ? CheckState.Unchecked
                    : marcadas == disponibles.Count ? CheckState.Checked : CheckState.Indeterminate;
                f.Resumen.Text = todoPermitido ? "Todo (administrador)"
                    : marcadas == 0 ? "Sin acceso"
                    : marcadas == disponibles.Count ? "Todas las acciones"
                    : marcadas + " de " + disponibles.Count + " acciones";
                f.Resumen.ForeColor = marcadas == 0 ? Tema.TextoSuave : Tema.Azul;
            }
            actualizando = antes;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tip.Dispose();
            base.Dispose(disposing);
        }
    }
}
