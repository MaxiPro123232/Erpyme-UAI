using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Panel blanco con bordes redondeados (las "cards" de los prototipos).</summary>
    public class Tarjeta : Panel
    {
        private Color colorBorde = Tema.Borde;
        private int radio = 10;

        [Category("ERPyME")]
        public Color ColorBorde
        {
            get { return colorBorde; }
            set { colorBorde = value; Invalidate(); }
        }

        /// <summary>Radio de las esquinas en píxeles a 96 DPI (se escala al dibujar).</summary>
        [Category("ERPyME"), DefaultValue(10)]
        public int Radio
        {
            get { return radio; }
            set { radio = value; Invalidate(); }
        }

        public Tarjeta()
        {
            BackColor = Tema.Superficie;
            Padding = new Padding(18);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        private bool ShouldSerializeColorBorde() { return colorBorde != Tema.Borde; }
        private void ResetColorBorde() { ColorBorde = Tema.Borde; }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Fondo);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(Radio)))
            {
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, p);
                using (Pen pen = new Pen(ColorBorde)) g.DrawPath(pen, p);
            }
        }
    }
}
