using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    public enum EstiloBoton { Primario, Exito, Peligro, Secundario, Fantasma }

    /// <summary>Botón plano con bordes redondeados, ícono opcional y efecto al pasar el mouse.</summary>
    public class BotonModerno : Button
    {
        private bool sobre;
        private bool presionado;
        private EstiloBoton estilo = EstiloBoton.Primario;
        private string icono;

        /// <summary>Glifo de la fuente Segoe MDL2 Assets (ver <see cref="Iconos"/>).</summary>
        [Category("ERPyME"), DefaultValue(null)]
        public string Icono
        {
            get { return icono; }
            set { icono = value; Invalidate(); }
        }

        [Category("ERPyME"), DefaultValue(EstiloBoton.Primario)]
        public EstiloBoton Estilo
        {
            get { return estilo; }
            set { estilo = value; Invalidate(); }
        }

        public BotonModerno() : this("Botón") { }

        public BotonModerno(string texto, EstiloBoton estilo = EstiloBoton.Primario, string icono = null)
        {
            Text = texto;
            this.estilo = estilo;
            this.icono = icono;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Tema.FuenteNegrita;
            Height = 36;
            Width = MedirAncho();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        public int MedirAncho()
        {
            int ancho = TextRenderer.MeasureText(Text, Tema.FuenteNegrita).Width + Tema.E(32);
            if (!string.IsNullOrEmpty(Icono)) ancho += Tema.E(22);
            return ancho;
        }

        protected override void OnMouseEnter(System.EventArgs e) { sobre = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { sobre = false; presionado = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { presionado = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { presionado = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(System.EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fondoPadre = Parent != null ? Parent.BackColor : Tema.Fondo;
            g.Clear(fondoPadre);

            Color fondo, texto, borde;
            switch (estilo)
            {
                case EstiloBoton.Exito: fondo = Tema.Verde; texto = Color.White; borde = fondo; break;
                case EstiloBoton.Peligro: fondo = Tema.Rojo; texto = Color.White; borde = fondo; break;
                case EstiloBoton.Secundario: fondo = Color.White; texto = Tema.Texto; borde = Tema.Borde; break;
                case EstiloBoton.Fantasma: fondo = fondoPadre; texto = Tema.Azul; borde = fondoPadre; break;
                default: fondo = Tema.Azul; texto = Color.White; borde = fondo; break;
            }
            if (!Enabled) { fondo = Tema.Encabezado; texto = Tema.Gris; borde = Tema.Encabezado; }
            else if (presionado) fondo = estilo == EstiloBoton.Secundario || estilo == EstiloBoton.Fantasma ? Tema.Encabezado : Tema.Oscurecer(fondo, 0.18f);
            else if (sobre) fondo = estilo == EstiloBoton.Secundario || estilo == EstiloBoton.Fantasma ? Tema.Fondo : Tema.Oscurecer(fondo, 0.09f);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(7)))
            {
                using (SolidBrush b = new SolidBrush(fondo)) g.FillPath(b, p);
                using (Pen pen = new Pen(borde)) g.DrawPath(pen, p);
            }

            Rectangle zonaTexto = ClientRectangle;
            if (!string.IsNullOrEmpty(Icono))
            {
                int anchoTexto = TextRenderer.MeasureText(Text, Font).Width;
                int anchoTotal = Tema.E(20) + anchoTexto;
                int x = (Width - anchoTotal) / 2;
                Rectangle zonaIcono = new Rectangle(x, 0, Tema.E(18), Height);
                using (Font fi = new Font("Segoe MDL2 Assets", 10f))
                    TextRenderer.DrawText(g, Icono, fi, zonaIcono, texto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                zonaTexto = new Rectangle(x + Tema.E(20), 0, anchoTexto + Tema.E(4), Height);
                TextRenderer.DrawText(g, Text, Font, zonaTexto, texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, zonaTexto, texto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
