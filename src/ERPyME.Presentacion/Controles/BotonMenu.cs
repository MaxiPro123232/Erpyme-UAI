using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Opción del menú lateral con ícono, texto, indicador de opción activa y etiqueta opcional.</summary>
    public class BotonMenu : Control
    {
        private bool sobre;
        private bool activo;

        /// <summary>Glifo de la fuente Segoe MDL2 Assets (ver <see cref="Iconos"/>).</summary>
        [Category("ERPyME"), DefaultValue(null)]
        public string Icono { get; set; }

        [Category("ERPyME"), DefaultValue(null)]
        public string Etiqueta { get; set; }

        [Category("ERPyME"), DefaultValue(false)]
        public bool Activo
        {
            get { return activo; }
            set { activo = value; Invalidate(); }
        }

        private bool compacto;

        /// <summary>Menú contraído: se dibuja solo el ícono, centrado (el texto se muestra como tooltip).</summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool Compacto
        {
            get { return compacto; }
            set { compacto = value; Invalidate(); }
        }

        public BotonMenu() : this("Opción", null) { }

        public BotonMenu(string texto, string icono, string etiqueta = null)
        {
            Text = texto;
            Icono = icono;
            Etiqueta = etiqueta;
            Height = 42;
            Cursor = Cursors.Hand;
            Font = Tema.Fuente;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(System.EventArgs e) { sobre = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { sobre = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.Marino);
            Rectangle zona = compacto
                ? new Rectangle(Tema.E(8), Tema.E(3), Width - Tema.E(16), Height - Tema.E(6))
                : new Rectangle(Tema.E(10), Tema.E(3), Width - Tema.E(20), Height - Tema.E(6));
            if (activo || sobre)
            {
                using (GraphicsPath p = Tema.Redondeado(zona, Tema.E(8)))
                using (SolidBrush b = new SolidBrush(activo ? Tema.MarinoClaro : Color.FromArgb(34, 50, 86)))
                    g.FillPath(b, p);
            }
            if (activo)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(96, 165, 250)))
                    g.FillRectangle(b, 0, Height / 4, Tema.E(4), Height - 2 * (Height / 4));   // proporcional al alto (el menú se adapta a la pantalla)
            }
            Color color = activo ? Color.White : Tema.MarinoTexto;
            if (compacto)
            {
                using (Font fi = new Font("Segoe MDL2 Assets", 12f))
                    TextRenderer.DrawText(g, Icono, fi, new Rectangle(0, 0, Width, Height), color,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            using (Font fi = new Font("Segoe MDL2 Assets", 11f))
                TextRenderer.DrawText(g, Icono, fi, new Rectangle(Tema.E(22), 0, Tema.E(24), Height), color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (Font ft = activo ? new Font("Segoe UI Semibold", 9.75f) : new Font("Segoe UI", 9.75f))
                TextRenderer.DrawText(g, Text, ft, new Rectangle(Tema.E(54), 0, Width - Tema.E(60), Height), color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            if (!string.IsNullOrEmpty(Etiqueta))
            {
                Size medida = TextRenderer.MeasureText(Etiqueta, Tema.FuentePequena);
                Rectangle r = new Rectangle(Width - medida.Width - Tema.E(30), (Height - Tema.E(18)) / 2, medida.Width + Tema.E(10), Tema.E(18));
                using (GraphicsPath p = Tema.Redondeado(r, Tema.E(9)))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(51, 70, 112)))
                    g.FillPath(b, p);
                TextRenderer.DrawText(g, Etiqueta, Tema.FuentePequena, r, Tema.MarinoTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
