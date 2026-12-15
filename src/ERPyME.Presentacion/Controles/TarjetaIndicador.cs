using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Tarjeta de indicador del tablero: ícono, título, valor grande y detalle. Se puede hacer clic.</summary>
    public class TarjetaIndicador : Control
    {
        private bool sobre;
        private string icono;
        private string titulo;
        private string valor = "—";
        private string detalle;
        private Color colorAcento = Tema.Azul;

        /// <summary>Glifo de la fuente Segoe MDL2 Assets (ver <see cref="Iconos"/>).</summary>
        [Category("ERPyME"), DefaultValue(null)]
        public string Icono
        {
            get { return icono; }
            set { icono = value; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue(null)]
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue("—")]
        public string Valor
        {
            get { return valor; }
            set { valor = value; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue(null)]
        public string Detalle
        {
            get { return detalle; }
            set { detalle = value; Invalidate(); }
        }

        [Category("ERPyME")]
        public Color ColorAcento
        {
            get { return colorAcento; }
            set { colorAcento = value; Invalidate(); }
        }

        public TarjetaIndicador() : this("Indicador", null, Tema.Azul) { }

        public TarjetaIndicador(string titulo, string icono, Color acento)
        {
            this.titulo = titulo;
            this.icono = icono;
            colorAcento = acento;
            Height = 118;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        private bool ShouldSerializeColorAcento() { return colorAcento != Tema.Azul; }
        private void ResetColorAcento() { ColorAcento = Tema.Azul; }

        public void Actualizar(string valor, string detalle)
        {
            this.valor = valor;
            this.detalle = detalle;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { sobre = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { sobre = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Fondo);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(12)))
            {
                using (SolidBrush b = new SolidBrush(Tema.Superficie)) g.FillPath(b, p);
                using (Pen pen = new Pen(sobre ? ColorAcento : Tema.Borde, sobre ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
            int m = Tema.E(18);
            Rectangle circulo = new Rectangle(Width - m - Tema.E(40), m, Tema.E(40), Tema.E(40));
            using (SolidBrush b = new SolidBrush(Tema.Aclarar(ColorAcento, 0.86f))) g.FillEllipse(b, circulo);
            using (Font fi = new Font("Segoe MDL2 Assets", 13f))
                TextRenderer.DrawText(g, Icono, fi, circulo, ColorAcento, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, Titulo, Tema.Fuente, new Rectangle(m, m, Width - 2 * m - Tema.E(44), Tema.E(22)), Tema.TextoSuave,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, Valor, Tema.FuenteValor, new Rectangle(m, m + Tema.E(24), Width - 2 * m, Tema.E(40)), Tema.Texto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (!string.IsNullOrEmpty(Detalle))
                TextRenderer.DrawText(g, Detalle, Tema.FuentePequena, new Rectangle(m, Height - m - Tema.E(18), Width - 2 * m, Tema.E(18)), ColorAcento,
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }
}
