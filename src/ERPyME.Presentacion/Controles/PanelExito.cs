using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Aviso de operación exitosa: tilde verde, título y un detalle en color.</summary>
    public class PanelExito : Panel
    {
        private string titulo;
        private string detalle;
        private Color colorDetalle = Tema.Verde;

        [Category("ERPyME"), DefaultValue(null)]
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue(null)]
        public string Detalle
        {
            get { return detalle; }
            set { detalle = value; Invalidate(); }
        }

        [Category("ERPyME")]
        public Color ColorDetalle
        {
            get { return colorDetalle; }
            set { colorDetalle = value; Invalidate(); }
        }

        public PanelExito()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        private bool ShouldSerializeColorDetalle() { return colorDetalle != Tema.Verde; }
        private void ResetColorDetalle() { ColorDetalle = Tema.Verde; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.Fondo);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(10)))
            {
                g.FillPath(Brushes.White, p);
                using (Pen pen = new Pen(Tema.Borde)) g.DrawPath(pen, p);
            }
            Rectangle c = new Rectangle(Tema.E(16), (Height - Tema.E(42)) / 2, Tema.E(42), Tema.E(42));
            using (SolidBrush b = new SolidBrush(Tema.Verde)) g.FillEllipse(b, c);
            using (Font fi = new Font("Segoe MDL2 Assets", 14f))
                TextRenderer.DrawText(g, Iconos.Aceptar, fi, c, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, Titulo, Tema.FuenteSubtitulo, new Rectangle(Tema.E(72), Tema.E(12), Width - Tema.E(80), Tema.E(28)), Tema.Texto, TextFormatFlags.Left);
            TextRenderer.DrawText(g, Detalle, Tema.FuenteNegrita, new Rectangle(Tema.E(72), Tema.E(42), Width - Tema.E(80), Tema.E(24)), ColorDetalle, TextFormatFlags.Left);
        }
    }
}
