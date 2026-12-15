using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Panel izquierdo del inicio de sesión con la marca del sistema y formas decorativas.</summary>
    public class PanelMarca : Panel
    {
        public PanelMarca()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush fondo = new LinearGradientBrush(ClientRectangle, Tema.Marino, Color.FromArgb(30, 64, 140), 60f))
                g.FillRectangle(fondo, ClientRectangle);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
            {
                g.FillEllipse(b, Width - Tema.E(170), -Tema.E(90), Tema.E(300), Tema.E(300));
                g.FillEllipse(b, -Tema.E(110), Height - Tema.E(200), Tema.E(260), Tema.E(260));
            }
            Rectangle logo = new Rectangle(Tema.E(48), Tema.E(150), Tema.E(54), Tema.E(54));
            using (GraphicsPath p = Tema.Redondeado(logo, Tema.E(12)))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(96, 165, 250)))
                g.FillPath(b, p);
            using (Font fi = new Font("Segoe MDL2 Assets", 20f))
                TextRenderer.DrawText(g, Iconos.Stock, fi, logo, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (Font f = new Font("Segoe UI Semibold", 26f))
                TextRenderer.DrawText(g, "ERPyME", f, new Point(Tema.E(44), Tema.E(222)), Color.White);
            TextRenderer.DrawText(g, "Sistema Integral de Gestión\npara PyMEs comerciales", Tema.FuenteSubtitulo,
                new Rectangle(Tema.E(48), Tema.E(282), Width - Tema.E(80), Tema.E(60)), Tema.MarinoTexto, TextFormatFlags.Left | TextFormatFlags.WordBreak);
            TextRenderer.DrawText(g, "Ventas · Compras · Stock · Cuentas corrientes", Tema.Fuente,
                new Rectangle(Tema.E(48), Height - Tema.E(70), Width - Tema.E(80), Tema.E(24)), Tema.MarinoTexto, TextFormatFlags.Left);
        }
    }
}
