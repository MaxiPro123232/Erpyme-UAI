using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Círculo con las iniciales del usuario (se muestran las de la propiedad Text).</summary>
    public class Avatar : Control
    {
        public Avatar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Tema.Marino);
            int d = Math.Min(Width, Height) - 2;
            Rectangle r = new Rectangle(0, (Height - d) / 2, d, d);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(96, 165, 250))) e.Graphics.FillEllipse(b, r);
            TextRenderer.DrawText(e.Graphics, Text, Tema.FuenteNegrita, r, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
