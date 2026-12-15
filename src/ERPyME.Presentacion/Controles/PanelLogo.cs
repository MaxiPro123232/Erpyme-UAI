using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Logo del sistema en la parte superior del menú lateral.</summary>
    public class PanelLogo : Panel
    {
        public PanelLogo()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        private bool compacto;

        /// <summary>Menú contraído: no se dibuja el logo (en ese ancho solo entra el botón para expandir el menú).</summary>
        [System.ComponentModel.Category("ERPyME"), System.ComponentModel.DefaultValue(false)]
        public bool Compacto
        {
            get { return compacto; }
            set { compacto = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.Marino);
            if (compacto) return;
            Rectangle logo = new Rectangle(Tema.E(20), Tema.E(20), Tema.E(38), Tema.E(38));
            using (GraphicsPath p = Tema.Redondeado(logo, Tema.E(9)))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(96, 165, 250))) g.FillPath(b, p);
            using (Font fi = new Font("Segoe MDL2 Assets", 14f))
                TextRenderer.DrawText(g, Iconos.Stock, fi, logo, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (Font f = new Font("Segoe UI Semibold", 15f))
                TextRenderer.DrawText(g, "ERPyME", f, new Point(Tema.E(68), Tema.E(16)), Color.White);
            TextRenderer.DrawText(g, "Gestión para PyMEs", Tema.FuentePequena, new Point(Tema.E(70), Tema.E(44)), Tema.MarinoTexto);
        }
    }
}
