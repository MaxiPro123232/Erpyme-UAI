using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Ventana principal: menú lateral, barra superior y área donde se muestran las vistas.</summary>
    public partial class PantallaPrincipal : Form
    {
        private readonly List<BotonMenu> botones = new List<BotonMenu>();
        private readonly Dictionary<BotonMenu, Func<VistaBase>> vistas = new Dictionary<BotonMenu, Func<VistaBase>>();
        private VistaBase vistaActual;
        private DateTime reintentarBackupDesde = DateTime.MinValue;
        private bool menuContraido;

        public bool CerroSesion { get; private set; }

        public PantallaPrincipal()
        {
            InitializeComponent();
            Icon = Tema.IconoApp;
            lblFecha.Text = DateTime.Today.ToString("dddd d 'de' MMMM 'de' yyyy", Tema.Cultura);
            MostrarUsuario(Sesion.ObtenerInstancia().ObtenerUsuario());

            Registrar(btnInicio, null, () => new PantallaInicio());
            Registrar(btnProveedores, "PROVEEDORES", () => new PantallaProveedores());
            Registrar(btnOrdenes, "COMPRAS", () => new PantallaOrdenesCompra());
            Registrar(btnRecepcion, "RECEPCION", () => new PantallaRecepcion());
            Registrar(btnCuentaCorriente, "CTACTE_PROV", () => new PantallaCuentaCorriente());
            Registrar(btnStock, "STOCK", () => new PantallaStock());
            Registrar(btnProductos, "PRODUCTOS", () => new PantallaProductos());
            Registrar(btnVentas, "VENTAS", () => new PantallaVentas());
            Registrar(btnClientes, "CLIENTES", () => new PantallaClientes());
            Registrar(btnReportes, "REPORTES", () => new PantallaReportes());
            Registrar(btnUsuarios, "SEGURIDAD", () => new PantallaUsuarios());
            Registrar(btnAuditoria, "AUDITORIA", () => new PantallaAuditoria());
            Registrar(btnBackup, "BACKUP", () => new PantallaBackup());
            Registrar(btnEmpresa, "EMPRESA", () => new PantallaEmpresa());

            // Backup automático: se revisa a los pocos segundos de entrar y después cada 5 minutos
            tmrBackup.Tick += (s, e) => RevisarBackupAutomatico();
            Shown += (s, e) => tmrBackup.Start();
            FormClosing += (s, e) =>
            {
                // al cerrar sesión la aplicación sigue abierta y el backup termina igual; al salir del sistema se cancelaría
                if (!CerroSesion && ControladorBackup.EnCurso && !Mensajes.Confirmar(this,
                        "Se está haciendo el backup de la base de datos y se cancela si salís ahora. ¿Querés salir igual?", "Backup en curso"))
                    e.Cancel = true;
            };

            pnlUsuario.CambiarClave += (s, e) =>
            {
                using (PantallaCambiarClave d = new PantallaCambiarClave())
                    if (d.ShowDialog(this) == DialogResult.OK) Notificador.Mostrar(this, "Tu clave fue actualizada");
            };
            pnlUsuario.CerrarSesion += (s, e) =>
            {
                if (!Mensajes.Confirmar(this, "¿Querés cerrar la sesión?", "Cerrar sesión")) return;
                new ControladorSeguridad().CerrarSesion();
                CerroSesion = true;
                Close();
            };
            lblContraer.Click += (s, e) => AplicarMenu(!menuContraido, true);
            lblContraer.MouseEnter += (s, e) => lblContraer.ForeColor = System.Drawing.Color.White;
            lblContraer.MouseLeave += (s, e) => lblContraer.ForeColor = Tema.MarinoTexto;
            tmrMenu.Tick += (s, e) => AvanzarAnimacionMenu();
            AplicarMenu(Preferencias.LeerBool("menu_contraido", false), false);
            // el ajuste cambia el alto del panel del usuario: se hace después de que el panel lateral termina de acomodarse
            menu.Resize += (s, e) =>
            {
                if (ajustePendiente || !IsHandleCreated) return;
                ajustePendiente = true;
                BeginInvoke((Action)(() => { ajustePendiente = false; AjustarDensidadMenu(); }));
            };
            Load += (s, e) => { AjustarDensidadMenu(); Navegar(btnInicio); };
        }

        /// <summary>
        /// Si ya pasó el tiempo configurado desde el último backup, lo hace en segundo plano. Lo dispara la sesión de
        /// cualquier usuario; los avisos solo los ven quienes tienen el permiso BACKUP. Si falla, se reintenta en una hora.
        /// </summary>
        private async void RevisarBackupAutomatico()
        {
            tmrBackup.Interval = 5 * 60 * 1000;
            if (DateTime.Now < reintentarBackupDesde) return;
            ControladorBackup controlador = new ControladorBackup();
            try
            {
                if (!controlador.CorrespondeBackupAutomatico()) return;
            }
            catch (Exception)
            {
                return;   // sin conexión con la base: se vuelve a revisar en el próximo intervalo
            }

            bool avisar = Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.Backup);
            try
            {
                await controlador.RealizarBackupAsync(true);
                if (!IsDisposed && avisar) Notificador.Mostrar(this, "Se hizo el backup automático de la base de datos", TipoNotificacion.Informacion);
            }
            catch (Exception)
            {
                reintentarBackupDesde = DateTime.Now.AddHours(1);
                if (!IsDisposed && avisar)
                    Notificador.Mostrar(this, "No se pudo hacer el backup automático. Revisá la configuración en Backup.", TipoNotificacion.Advertencia);
            }
        }

        // ------------------------------------------------------------ Menú lateral contraíble (con animación)

        private const int AnchoMenuExpandido = 240;
        private const int AnchoMenuContraido = 64;
        private const int AltoTituloSeccion = 26;
        private const int AltoOpcion = 38;
        private const int AltoOpcionMinimo = 28;
        private const int AltoTituloMinimo = 16;
        private const int AltoOpcionExtremo = 24;   // por debajo de esto el menú vuelve a tener desplazamiento
        private const int AltoSeparador = 9;        // título de sección dibujado como línea cuando falta alto
        private int altoTituloActual = Tema.E(AltoTituloSeccion);
        private const int DuracionAnimacionMenu = 230;   // ms
        private readonly System.Diagnostics.Stopwatch cronometroMenu = new System.Diagnostics.Stopwatch();
        private int anchoMenuDesde, anchoMenuHasta;

        /// <summary>
        /// Contrae o expande el menú lateral. Contraído ocupa 64 px: cada opción muestra solo su ícono (el nombre aparece
        /// como tooltip), se ocultan los títulos de sección y el panel del usuario muestra el avatar y los botones como
        /// íconos. Cuando lo pide el usuario el cambio se anima: el ancho se desliza con una curva suave y los títulos de
        /// sección se pliegan o despliegan a la par (si Windows tiene desactivadas las animaciones, el cambio es inmediato).
        /// La elección se recuerda para el usuario de Windows (Preferencias).
        /// </summary>
        private void AplicarMenu(bool contraido, bool guardar)
        {
            menuContraido = contraido;
            tip.SetToolTip(lblContraer, contraido ? "Expandir menú" : "Contraer menú");
            if (guardar) Preferencias.Guardar("menu_contraido", contraido);

            int destino = Tema.E(contraido ? AnchoMenuContraido : AnchoMenuExpandido);
            if (!guardar || !SystemInformation.UIEffectsEnabled || !IsHandleCreated)
            {
                tmrMenu.Stop();
                SuspendLayout();
                AplicarEstadoMenu(contraido);
                AplicarAnchoMenu(destino, contraido ? 0f : 1f);
                ResumeLayout(true);
                return;
            }

            // Las opciones pasan de "solo íconos" a "ícono y texto" (y al revés) cuando el menú va por la mitad del
            // recorrido: así nunca se ve el diseño completo recortado en un ancho muy chico.
            anchoMenuDesde = lateral.Width;
            anchoMenuHasta = destino;
            // el contenido se reacomoda una sola vez, al terminar (si se vuelve a hacer clic a mitad de camino,
            // la animación sigue desde donde está y el contenido ya está suspendido)
            if (!tmrMenu.Enabled) derecha.SuspendLayout();
            cronometroMenu.Restart();
            tmrMenu.Start();
        }

        private void AvanzarAnimacionMenu()
        {
            float t = Math.Min(1f, cronometroMenu.ElapsedMilliseconds / (float)DuracionAnimacionMenu);
            float u = 1f - t;
            float suave = 1f - u * u * u;   // ease-out cúbica: arranca rápido y frena al llegar
            int ancho = (int)Math.Round(anchoMenuDesde + (anchoMenuHasta - anchoMenuDesde) * suave);
            // cuánto está "abierto" el menú (0 contraído, 1 expandido), para plegar los títulos de sección a la par
            float apertura = (ancho - Tema.E(AnchoMenuContraido)) / (float)(Tema.E(AnchoMenuExpandido) - Tema.E(AnchoMenuContraido));
            lateral.SuspendLayout();
            bool compactoAhora = apertura < 0.45f;
            if (compactoAhora != pnlUsuario.Compacto) AplicarEstadoMenu(compactoAhora);
            AplicarAnchoMenu(ancho, Math.Max(0f, Math.Min(1f, apertura)));
            lateral.ResumeLayout(true);
            lateral.Update();
            if (t < 1f) return;

            tmrMenu.Stop();
            cronometroMenu.Stop();
            SuspendLayout();
            AplicarEstadoMenu(menuContraido);
            AplicarAnchoMenu(anchoMenuHasta, menuContraido ? 0f : 1f);
            derecha.ResumeLayout(true);
            ResumeLayout(true);
        }

        /// <summary>Ancho del menú y de sus opciones; los títulos de sección toman una fracción de su alto.</summary>
        private void AplicarAnchoMenu(int ancho, float apertura)
        {
            lateral.Width = ancho;
            int anchoOpcion = ancho - Tema.E(4);
            HashSet<Control> titulosConOpciones = TitulosConOpciones();
            foreach (Control c in menu.Controls)
            {
                c.Width = anchoOpcion;
                if (!(c is BotonMenu))
                {
                    c.Height = (int)Math.Round(altoTituloActual * apertura);
                    c.Visible = c.Height > 0 && titulosConOpciones.Contains(c);
                }
            }
        }

        /// <summary>Títulos de sección que tienen al menos una opción visible para el usuario (los demás no se muestran).</summary>
        private HashSet<Control> TitulosConOpciones()
        {
            HashSet<Control> conOpciones = new HashSet<Control>();
            Control titulo = null;
            foreach (Control c in menu.Controls)
            {
                BotonMenu b = c as BotonMenu;
                if (b == null) titulo = c;
                else if (b.Enabled && titulo != null) conOpciones.Add(titulo);   // las opciones sin permiso quedan deshabilitadas y ocultas
            }
            return conOpciones;
        }

        private bool ajustandoMenu, ajustePendiente;
        private bool titulosComoSeparador;
        private readonly Dictionary<Control, string> textosTitulo = new Dictionary<Control, string>();

        /// <summary>
        /// Adapta el menú al alto de la pantalla para que entre completo sin barras de desplazamiento (notebooks,
        /// escala de Windows al 125 % o más, ventana restaurada). Por orden, mientras no entre:
        /// 1) achica opciones y títulos a la par hasta un mínimo; 2) reduce el panel del usuario al avatar y el nombre
        /// ("Cambiar clave" y "Salir" siguen en el menú que abre el avatar); 3) los títulos de sección pasan a ser
        /// líneas divisorias; 4) los títulos se ocultan; y solo si ni así entra, el menú se desplaza con la rueda.
        /// </summary>
        private void AjustarDensidadMenu()
        {
            if (ajustandoMenu || menu.Height <= 0) return;
            ajustandoMenu = true;
            try
            {
                int n = Math.Max(1, menu.Controls.OfType<BotonMenu>().Count(b => b.Enabled));
                int t = menuContraido ? 0 : TitulosConOpciones().Count;
                // el alto entre el logo y el pie lo comparten las opciones del menú y el panel del usuario
                int total = menu.Height + pnlUsuario.Height - menu.Padding.Vertical;
                int panelNormal = Tema.E(112), panelReducido = Tema.E(menuContraido ? 56 : 64);
                int opcionMax = Tema.E(AltoOpcion), opcionMin = Tema.E(AltoOpcionMinimo);
                int tituloMax = Tema.E(AltoTituloSeccion), tituloMin = Tema.E(AltoTituloMinimo), separador = Tema.E(AltoSeparador);

                int opcion, titulo, panel = panelNormal;
                bool separadores = false, desplazar = false;
                if (n * opcionMin + t * tituloMin <= total - panelNormal)
                    Repartir(total - panelNormal, n, t, opcionMin, opcionMax, tituloMin, tituloMax, out opcion, out titulo);
                else
                {
                    panel = panelReducido;
                    int disponible = total - panel;
                    if (n * opcionMin + t * tituloMin <= disponible)
                        Repartir(disponible, n, t, opcionMin, opcionMax, tituloMin, tituloMax, out opcion, out titulo);
                    else if (n * opcionMin + t * separador <= disponible)
                    {
                        separadores = t > 0;
                        titulo = separador;
                        opcion = Math.Min(opcionMax, (disponible - t * separador) / n);
                    }
                    else
                    {
                        titulo = 0;
                        opcion = disponible / n;
                        if (opcion < Tema.E(AltoOpcionExtremo)) { opcion = Tema.E(AltoOpcionExtremo); desplazar = true; }
                    }
                }

                SuspendLayout();
                lateral.SuspendLayout();
                menu.SuspendLayout();
                pnlUsuario.Reducido = panel != panelNormal;
                pnlUsuario.Height = panel;
                foreach (BotonMenu b in menu.Controls.OfType<BotonMenu>()) b.Height = opcion;
                if (!menuContraido)
                {
                    altoTituloActual = titulo;
                    MostrarTitulosComoSeparador(separadores);
                }
                if (menu.AutoScroll != desplazar)
                {
                    menu.AutoScroll = desplazar;
                    if (desplazar) { menu.HorizontalScroll.Maximum = 0; menu.HorizontalScroll.Visible = false; }
                }
                if (!menuContraido && !tmrMenu.Enabled)
                {
                    HashSet<Control> conOpciones = TitulosConOpciones();
                    foreach (Control c in menu.Controls)
                        if (!(c is BotonMenu))
                        {
                            c.Height = altoTituloActual;
                            c.Visible = c.Height > 0 && conOpciones.Contains(c);
                        }
                }
                menu.ResumeLayout(true);
                lateral.ResumeLayout(true);
                ResumeLayout(true);
            }
            finally { ajustandoMenu = false; }
        }

        /// <summary>Reparte el alto disponible entre opciones y títulos, en la misma proporción entre su mínimo y su máximo.</summary>
        private static void Repartir(int disponible, int n, int t, int opcionMin, int opcionMax, int tituloMin, int tituloMax,
                                     out int opcion, out int titulo)
        {
            int rango = n * (opcionMax - opcionMin) + t * (tituloMax - tituloMin);
            double s = rango <= 0 ? 1.0 : Math.Max(0.0, Math.Min(1.0, (disponible - n * opcionMin - t * tituloMin) / (double)rango));
            titulo = tituloMin + (int)((tituloMax - tituloMin) * s);
            opcion = Math.Min(opcionMax, Math.Max(opcionMin, (disponible - t * titulo) / Math.Max(1, n)));
        }

        /// <summary>Con poco alto, los títulos de sección se dibujan como una línea divisoria en lugar del texto.</summary>
        private void MostrarTitulosComoSeparador(bool separador)
        {
            if (textosTitulo.Count == 0)
                foreach (Control c in menu.Controls)
                    if (!(c is BotonMenu))
                    {
                        textosTitulo[c] = c.Text;
                        c.Paint += (s, e) =>
                        {
                            if (!titulosComoSeparador) return;
                            Control l = (Control)s;
                            using (System.Drawing.Pen p = new System.Drawing.Pen(System.Drawing.Color.FromArgb(52, 72, 112)))
                                e.Graphics.DrawLine(p, Tema.E(22), l.Height / 2, l.Width - Tema.E(22), l.Height / 2);
                        };
                    }
            if (titulosComoSeparador == separador) return;
            titulosComoSeparador = separador;
            foreach (KeyValuePair<Control, string> par in textosTitulo)
            {
                par.Key.Text = separador ? "" : par.Value;
                par.Key.Invalidate();
            }
        }

        /// <summary>Modo de dibujo de cada parte del menú: completo o solo íconos.</summary>
        private void AplicarEstadoMenu(bool contraido)
        {
            marca.Compacto = contraido;
            lblContraer.Dock = contraido ? DockStyle.Fill : DockStyle.Right;
            foreach (Control c in menu.Controls)
            {
                BotonMenu b = c as BotonMenu;
                if (b == null) continue;
                b.Compacto = contraido;
                tip.SetToolTip(b, contraido ? b.Text : null);
            }
            pnlUsuario.Compacto = contraido;
        }

        /// <summary>Cierra la sesión sin preguntar y vuelve a la pantalla de inicio de sesión (por ejemplo, después de restaurar la base).</summary>
        public void VolverAlLogin()
        {
            new ControladorSeguridad().CerrarSesion();
            CerroSesion = true;
            Close();
        }

        private void MostrarUsuario(Usuario usuario)
        {
            pnlUsuario.NombreCompleto = usuario.NombreCompleto;
            pnlUsuario.Rol = usuario.Grupos.Count > 0 ? usuario.Grupos[0].Nombre : "Usuario";
            string nombre = (usuario.Nombre ?? "").Trim(), apellido = (usuario.Apellido ?? "").Trim();
            string iniciales = (nombre.Length > 0 ? nombre.Substring(0, 1) : "") + (apellido.Length > 0 ? apellido.Substring(0, 1) : "");
            pnlUsuario.Iniciales = (iniciales.Length > 0 ? iniciales : "?").ToUpper();
        }

        /// <summary>Asocia una opción del menú con su vista; si el usuario no tiene ninguno de los permisos, la opción se oculta.</summary>
        private void Registrar(BotonMenu boton, object permiso, Func<VistaBase> crear)
        {
            string[] permisos = permiso == null ? new string[0] : (permiso as string[] ?? new[] { (string)permiso });
            bool habilitado = permisos.Length == 0 || permisos.Any(p => Sesion.ObtenerInstancia().TienePermiso(p));
            if (!habilitado)
            {
                boton.Enabled = false;
                boton.Visible = false;
            }
            boton.Click += (s, e) => Navegar(boton);
            botones.Add(boton);
            vistas[boton] = crear;
        }

        private void Navegar(BotonMenu boton)
        {
            try
            {
                VistaBase vista = vistas[boton]();
                foreach (BotonMenu b in botones) b.Activo = b == boton;
                MostrarVista(vista);
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }

        /// <summary>Muestra una vista en el área de contenido (también la usan otras vistas para navegar).</summary>
        public void MostrarVista(VistaBase vista)
        {
            SuspendLayout();
            if (vistaActual != null)
            {
                contenido.Controls.Remove(vistaActual);
                vistaActual.Dispose();
            }
            vistaActual = vista;
            lblTitulo.Text = vista.Titulo;
            lblSubtitulo.Text = vista.Subtitulo;
            contenido.Controls.Add(vista);
            ResumeLayout();
            Cursor = Cursors.WaitCursor;
            try { vista.Cargar(); }
            catch (Exception ex) { Mensajes.Error(this, ex); }
            finally { Cursor = Cursors.Default; }
        }

        /// <summary>Navega a la opción del menú cuyo texto coincide (accesos rápidos del inicio).</summary>
        public void IrA(string opcion, Func<VistaBase> vistaPersonalizada = null)
        {
            BotonMenu b = botones.FirstOrDefault(x => x.Text == opcion && x.Enabled);
            if (b == null)
            {
                Notificador.Mostrar(this, "No tenés permiso para acceder a " + opcion + ".", TipoNotificacion.Advertencia);
                return;
            }
            if (vistaPersonalizada == null) { Navegar(b); return; }
            foreach (BotonMenu x in botones) x.Activo = x == b;
            MostrarVista(vistaPersonalizada());
        }

        public void MarcarOpcion(string opcion)
        {
            foreach (BotonMenu b in botones) b.Activo = b.Text == opcion;
        }
    }
}
