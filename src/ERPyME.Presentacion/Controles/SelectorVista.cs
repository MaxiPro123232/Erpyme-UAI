using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    public enum ModoVista { Tabla, Barras, Torta }

    /// <summary>
    /// Selector segmentado "Tabla · Barras · Torta" para elegir cómo se ve un reporte. Cada opción lleva un ícono
    /// dibujado a mano (así no depende de la fuente de íconos) y la opción elegida se marca con un fondo blanco.
    /// </summary>
    public class SelectorVista : Control
    {
        private static readonly string[] Textos = { "Tabla", "Barras", "Torta" };
        private ModoVista modo = ModoVista.Tabla;
        private int sobre = -1;

        public event EventHandler ModoCambiado;

        public SelectorVista()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Font = Tema.Fuente;
            Size = new Size(270, 34);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        [Category("ERPyME"), DefaultValue(ModoVista.Tabla)]
        public ModoVista Modo
        {
            get { return modo; }
            set
            {
                if (modo == value) return;
                modo = value;
                Invalidate();
                ModoCambiado?.Invoke(this, EventArgs.Empty);
            }
        }

        private Rectangle Segmento(int i)
        {
            int ancho = (Width - Tema.E(8)) / Textos.Length;
            return new Rectangle(Tema.E(4) + i * ancho, Tema.E(4), ancho, Height - Tema.E(8));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int i = Indice(e.Location);
            if (i != sobre) { sobre = i; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            sobre = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int i = Indice(e.Location);
            if (i >= 0) Modo = (ModoVista)i;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left && modo > ModoVista.Tabla) Modo = modo - 1;
            if (e.KeyCode == Keys.Right && modo < ModoVista.Torta) Modo = modo + 1;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        private int Indice(Point p)
        {
            for (int i = 0; i < Textos.Length; i++) if (Segmento(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Superficie);
            Rectangle fondo = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Tema.Redondeado(fondo, Tema.E(8)))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(226, 231, 239))) g.FillPath(b, p);
                if (Focused)
                    using (Pen pen = new Pen(Tema.Azul)) g.DrawPath(pen, p);
            }
            for (int i = 0; i < Textos.Length; i++)
            {
                Rectangle s = Segmento(i);
                bool elegido = (int)modo == i;
                if (elegido || sobre == i)
                    using (GraphicsPath p = Tema.Redondeado(s, Tema.E(6)))
                    using (SolidBrush b = new SolidBrush(elegido ? Color.White : Color.FromArgb(236, 240, 246)))
                        g.FillPath(b, p);
                Color color = elegido ? Tema.Azul : Tema.TextoSuave;
                Font f = elegido ? Tema.FuenteNegrita : Tema.Fuente;
                int anchoTexto = TextRenderer.MeasureText(Textos[i], f).Width;
                int anchoIcono = Tema.E(14), espacio = Tema.E(6);
                int x = s.X + (s.Width - anchoIcono - espacio - anchoTexto) / 2;
                DibujarIcono(g, (ModoVista)i, new Rectangle(x, s.Y + (s.Height - anchoIcono) / 2, anchoIcono, anchoIcono), color);
                TextRenderer.DrawText(g, Textos[i], f, new Rectangle(x + anchoIcono + espacio, s.Y, anchoTexto + Tema.E(4), s.Height), color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        private static void DibujarIcono(Graphics g, ModoVista modo, Rectangle r, Color color)
        {
            using (SolidBrush b = new SolidBrush(color))
            using (Pen pen = new Pen(color, Math.Max(1f, Tema.E(1) * 1.4f)))
            {
                switch (modo)
                {
                    case ModoVista.Tabla:
                        g.DrawRectangle(pen, r.X + 0.5f, r.Y + 1.5f, r.Width - 1.5f, r.Height - 3f);
                        float alto = (r.Height - 3f) / 3f;
                        for (int i = 1; i < 3; i++) g.DrawLine(pen, r.X, r.Y + 1.5f + alto * i, r.Right - 1, r.Y + 1.5f + alto * i);
                        g.DrawLine(pen, r.X + r.Width * 0.38f, r.Y + 1.5f, r.X + r.Width * 0.38f, r.Bottom - 1.5f);
                        break;
                    case ModoVista.Barras:
                        float ancho = r.Width / 4f;
                        float[] altos = { 0.45f, 0.95f, 0.7f };
                        for (int i = 0; i < 3; i++)
                        {
                            float h = r.Height * altos[i];
                            g.FillRectangle(b, r.X + i * ancho * 1.4f, r.Bottom - h, ancho, h);
                        }
                        break;
                    case ModoVista.Torta:
                        Rectangle c = new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1);
                        g.DrawEllipse(pen, c);
                        g.FillPie(b, c, -90, 120);
                        break;
                }
            }
        }
    }
}
