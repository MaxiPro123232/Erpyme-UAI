using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Panel del usuario al pie del menú lateral. Expandido muestra el avatar, el nombre completo (si no entra se achica
    /// la letra y, como último recurso, se recorta con "…" y aparece entero en el tooltip), el grupo y dos botones con
    /// texto: "Cambiar clave" y "Salir". Contraído muestra el avatar y los dos botones como íconos, uno debajo del otro.
    /// Un clic en el avatar o en el nombre abre el menú "Mi cuenta" con las mismas opciones.
    /// </summary>
    public class PanelUsuario : Control
    {
        private static readonly Color FondoPanel = Color.FromArgb(22, 35, 62);
        private static readonly Color FondoBoton = Color.FromArgb(34, 50, 86);
        private static readonly Color FondoBotonSobre = Color.FromArgb(51, 70, 112);
        private const string IconoClave = "";      // Segoe MDL2 Assets: Permissions (llave)
        private const string IconoSalir = "";      // PowerButton

        private enum Zona { Ninguna, Perfil, Clave, Salir }

        private readonly ToolTip tip = new ToolTip();
        private readonly ContextMenuStrip menuCuenta = new ContextMenuStrip();
        private readonly ToolStripMenuItem itemNombre;
        private string nombre = "Nombre y apellido";
        private string rol = "Grupo";
        private string iniciales = "US";
        private bool compacto;
        private Zona sobre = Zona.Ninguna;
        private Zona tipMostrado = Zona.Ninguna;

        public event EventHandler CambiarClave;
        public event EventHandler CerrarSesion;

        public PanelUsuario()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = FondoPanel;
            Font = Tema.Fuente;
            Size = new Size(240, 112);

            itemNombre = new ToolStripMenuItem(nombre) { Enabled = false };
            menuCuenta.Items.Add(itemNombre);
            menuCuenta.Items.Add(new ToolStripSeparator());
            menuCuenta.Items.Add(new ToolStripMenuItem("Cambiar mi clave…", null, (s, e) => CambiarClave?.Invoke(this, EventArgs.Empty)));
            menuCuenta.Items.Add(new ToolStripMenuItem("Cerrar sesión", null, (s, e) => CerrarSesion?.Invoke(this, EventArgs.Empty)));
            menuCuenta.Font = Tema.Fuente;
        }

        [Category("ERPyME"), DefaultValue("Nombre y apellido")]
        public string NombreCompleto
        {
            get { return nombre; }
            set { nombre = value ?? ""; itemNombre.Text = nombre; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue("Grupo")]
        public string Rol
        {
            get { return rol; }
            set { rol = value ?? ""; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue("US")]
        public string Iniciales
        {
            get { return iniciales; }
            set { iniciales = value ?? ""; Invalidate(); }
        }

        /// <summary>Menú lateral contraído: avatar y botones como íconos.</summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool Compacto
        {
            get { return compacto; }
            set { compacto = value; tip.Hide(this); tipMostrado = Zona.Ninguna; Invalidate(); }
        }

        private bool reducido;

        /// <summary>
        /// Pantalla con poco alto: solo el avatar y el nombre (o solo el avatar, contraído). "Cambiar clave" y "Salir"
        /// quedan en el menú "Mi cuenta" que abre el clic en el avatar.
        /// </summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool Reducido
        {
            get { return reducido; }
            set
            {
                if (reducido == value) return;
                reducido = value;
                sobre = Zona.Ninguna;
                tip.Hide(this);
                tipMostrado = Zona.Ninguna;
                Invalidate();
            }
        }

        // ------------------------------------------------------------ Distribución

        private Rectangle ZonaAvatar()
        {
            int d = Tema.E(compacto ? 34 : 40);
            return compacto
                ? new Rectangle((Width - d) / 2, Tema.E(10), d, d)
                : new Rectangle(Tema.E(14), Tema.E(12), d, d);
        }

        private Rectangle ZonaPerfil()
        {
            Rectangle a = ZonaAvatar();
            return compacto ? Rectangle.Inflate(a, Tema.E(4), Tema.E(4)) : new Rectangle(Tema.E(8), Tema.E(6), Width - Tema.E(16), a.Height + Tema.E(12));
        }

        private Rectangle ZonaClave()
        {
            if (reducido) return Rectangle.Empty;
            if (compacto) return new Rectangle(Tema.E(10), Tema.E(52), Width - Tema.E(20), Tema.E(28));
            int y = Tema.E(64), alto = Tema.E(34);
            int ancho = Width - Tema.E(28);
            int anchoSalir = Tema.E(80);
            return new Rectangle(Tema.E(14), y, ancho - anchoSalir - Tema.E(6), alto);
        }

        private Rectangle ZonaSalir()
        {
            if (reducido) return Rectangle.Empty;
            if (compacto) return new Rectangle(Tema.E(10), Tema.E(82), Width - Tema.E(20), Tema.E(28));
            Rectangle c = ZonaClave();
            return new Rectangle(c.Right + Tema.E(6), c.Y, Width - Tema.E(14) - c.Right - Tema.E(6), c.Height);
        }

        private Zona ZonaEn(Point p)
        {
            if (ZonaClave().Contains(p)) return Zona.Clave;
            if (ZonaSalir().Contains(p)) return Zona.Salir;
            if (ZonaPerfil().Contains(p)) return Zona.Perfil;
            return Zona.Ninguna;
        }

        // ------------------------------------------------------------ Mouse

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Zona z = ZonaEn(e.Location);
            if (z == sobre) return;
            sobre = z;
            Cursor = z == Zona.Ninguna ? Cursors.Default : Cursors.Hand;
            MostrarTip(z);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            sobre = Zona.Ninguna;
            tip.Hide(this);
            tipMostrado = Zona.Ninguna;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            switch (ZonaEn(e.Location))
            {
                case Zona.Clave: CambiarClave?.Invoke(this, EventArgs.Empty); break;
                case Zona.Salir: CerrarSesion?.Invoke(this, EventArgs.Empty); break;
                case Zona.Perfil:
                    tip.Hide(this);
                    Rectangle p = ZonaPerfil();
                    menuCuenta.Show(this, new Point(compacto ? p.Right : p.X, p.Y), ToolStripDropDownDirection.AboveRight);
                    break;
            }
        }

        private void MostrarTip(Zona z)
        {
            string texto = null;
            if (z == Zona.Clave) texto = compacto ? "Cambiar mi clave" : null;
            else if (z == Zona.Salir) texto = compacto ? "Cerrar sesión" : null;
            else if (z == Zona.Perfil) texto = nombre + (string.IsNullOrEmpty(rol) ? "" : "\n" + rol) + "\nClic para ver las opciones de tu cuenta";
            if (texto == null || z == tipMostrado)
            {
                if (texto == null) { tip.Hide(this); tipMostrado = Zona.Ninguna; }
                return;
            }
            tipMostrado = z;
            Rectangle r = z == Zona.Clave ? ZonaClave() : z == Zona.Salir ? ZonaSalir() : ZonaPerfil();
            tip.Show(texto, this, compacto ? r.Right + Tema.E(8) : r.X, compacto ? r.Y : r.Y - Tema.E(62), 4000);
        }

        // ------------------------------------------------------------ Dibujo

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            using (Pen linea = new Pen(Color.FromArgb(41, 59, 99))) g.DrawLine(linea, 0, 0, Width, 0);

            if (sobre == Zona.Perfil)
                using (GraphicsPath p = Tema.Redondeado(ZonaPerfil(), Tema.E(8)))
                using (SolidBrush b = new SolidBrush(FondoBoton)) g.FillPath(b, p);

            Rectangle avatar = ZonaAvatar();
            using (SolidBrush b = new SolidBrush(Color.FromArgb(96, 165, 250))) g.FillEllipse(b, avatar);
            TextRenderer.DrawText(g, iniciales, Tema.FuenteNegrita, avatar, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (compacto)
            {
                Boton(g, ZonaClave(), IconoClave, null, sobre == Zona.Clave, false);
                Boton(g, ZonaSalir(), IconoSalir, null, sobre == Zona.Salir, true);
                return;
            }

            int xTexto = avatar.Right + Tema.E(10);
            int anchoTexto = Math.Max(0, Width - xTexto - Tema.E(reducido ? 40 : 12));
            if (reducido)   // sin los botones: el ícono indica que el clic abre "Cambiar clave" y "Cerrar sesión"
                using (Font fi = new Font("Segoe MDL2 Assets", 10f))
                    TextRenderer.DrawText(g, "\uE712", fi, new Rectangle(Width - Tema.E(36), avatar.Y, Tema.E(24), avatar.Height),
                        sobre == Zona.Perfil ? Color.White : Tema.MarinoTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (Font f = FuenteNombre(anchoTexto))
                TextRenderer.DrawText(g, nombre, f, new Rectangle(xTexto, avatar.Y, anchoTexto, avatar.Height / 2 + Tema.E(2)), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, rol, Tema.FuentePequena, new Rectangle(xTexto, avatar.Y + avatar.Height / 2 + Tema.E(2), anchoTexto, avatar.Height / 2), Tema.MarinoTexto,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            Boton(g, ZonaClave(), IconoClave, "Cambiar clave", sobre == Zona.Clave, false);
            Boton(g, ZonaSalir(), IconoSalir, "Salir", sobre == Zona.Salir, true);
        }

        /// <summary>La letra más grande (de 10 a 8,5 puntos) con la que el nombre entra en una línea.</summary>
        private Font FuenteNombre(int ancho)
        {
            foreach (float tamano in new[] { 10f, 9.5f, 9f, 8.5f })
            {
                Font f = new Font("Segoe UI Semibold", tamano);
                if (TextRenderer.MeasureText(nombre, f).Width <= ancho || tamano <= 8.5f) return f;
                f.Dispose();
            }
            return new Font("Segoe UI Semibold", 8.5f);
        }

        private void Boton(Graphics g, Rectangle r, string icono, string texto, bool resaltado, bool peligro)
        {
            if (r.Width <= 0) return;
            Color fondo = resaltado ? (peligro ? Color.FromArgb(127, 29, 29) : FondoBotonSobre) : (texto == null ? FondoPanel : FondoBoton);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(7)))
            using (SolidBrush b = new SolidBrush(fondo)) g.FillPath(b, p);
            Color color = resaltado ? Color.White : Tema.MarinoTexto;
            using (Font fi = new Font("Segoe MDL2 Assets", texto == null ? 11.5f : 10f))
            {
                if (texto == null)
                {
                    TextRenderer.DrawText(g, icono, fi, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    return;
                }
                int anchoIcono = Tema.E(18), espacio = Tema.E(6);
                int anchoTexto = TextRenderer.MeasureText(texto, Tema.FuenteNegrita).Width;
                int x = r.X + Math.Max(Tema.E(6), (r.Width - anchoIcono - espacio - anchoTexto) / 2);
                TextRenderer.DrawText(g, icono, fi, new Rectangle(x, r.Y, anchoIcono, r.Height), color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, texto, Tema.FuenteNegrita, new Rectangle(x + anchoIcono + espacio, r.Y, r.Right - x - anchoIcono - espacio, r.Height), color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tip.Dispose();
                menuCuenta.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
