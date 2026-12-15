using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    public enum TipoNotificacion { Exito, Informacion, Advertencia }

    /// <summary>Muestra un aviso breve en la esquina inferior derecha que desaparece solo.</summary>
    public static class Notificador
    {
        public static void Mostrar(Form formulario, string mensaje, TipoNotificacion tipo = TipoNotificacion.Exito)
        {
            if (formulario == null) return;
            Color color = tipo == TipoNotificacion.Exito ? Tema.Verde : (tipo == TipoNotificacion.Advertencia ? Tema.Naranja : Tema.Azul);
            string icono = tipo == TipoNotificacion.Exito ? Iconos.Aceptar : (tipo == TipoNotificacion.Advertencia ? Iconos.Advertencia : "\uE946");
            Panel aviso = new AvisoPanel(mensaje, icono, color);
            Size medida = TextRenderer.MeasureText(mensaje, Tema.FuenteNegrita);
            aviso.Size = new Size(medida.Width + Tema.E(72), Tema.E(52));
            aviso.Location = new Point(formulario.ClientSize.Width - aviso.Width - Tema.E(24), formulario.ClientSize.Height - aviso.Height - Tema.E(24));
            aviso.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            formulario.Controls.Add(aviso);
            aviso.BringToFront();
            Timer t = new Timer { Interval = 3200 };
            t.Tick += (s, e) => { t.Stop(); t.Dispose(); formulario.Controls.Remove(aviso); aviso.Dispose(); };
            t.Start();
        }

        private class AvisoPanel : Panel
        {
            private readonly string mensaje;
            private readonly string icono;
            private readonly Color color;

            public AvisoPanel(string mensaje, string icono, Color color)
            {
                this.mensaje = mensaje;
                this.icono = icono;
                this.color = color;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
                Click += (s, e) => Visible = false;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Tema.Fondo);
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath p = Tema.Redondeado(r, Tema.E(10)))
                {
                    using (SolidBrush b = new SolidBrush(Tema.Marino)) g.FillPath(b, p);
                }
                Rectangle circulo = new Rectangle(Tema.E(14), (Height - Tema.E(26)) / 2, Tema.E(26), Tema.E(26));
                using (SolidBrush b = new SolidBrush(color)) g.FillEllipse(b, circulo);
                using (Font fi = new Font("Segoe MDL2 Assets", 9f))
                    TextRenderer.DrawText(g, icono, fi, circulo, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, mensaje, Tema.FuenteNegrita, new Rectangle(Tema.E(50), 0, Width - Tema.E(56), Height), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
