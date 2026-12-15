using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Caja de texto con borde redondeado que se resalta al tomar el foco.</summary>
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Windows.Forms.Design")]
    [DefaultEvent("TextoCambiado")]
    public class CampoTexto : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextBox Caja { get; private set; }
        private bool conFoco;
        private bool conError;

        public CampoTexto() : this(null) { }

        public CampoTexto(string marcador)
        {
            Height = 36;
            Padding = new Padding(10, 8, 10, 4);
            BackColor = Color.White;
            Caja = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Tema.Fuente,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = Tema.Texto
            };
            if (!string.IsNullOrEmpty(marcador)) Caja.PlaceholderText = marcador;
            Caja.GotFocus += (s, e) => { conFoco = true; Invalidate(); };
            Caja.LostFocus += (s, e) => { conFoco = false; Invalidate(); };
            Controls.Add(Caja);
            Cursor = Cursors.IBeam;
            Click += (s, e) => Caja.Focus();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get { return Caja.Text; }
            set { Caja.Text = value; }
        }

        /// <summary>Texto de ayuda que se muestra mientras el campo está vacío.</summary>
        [Category("ERPyME"), DefaultValue("")]
        public string Marcador
        {
            get { return Caja.PlaceholderText; }
            set { Caja.PlaceholderText = value ?? ""; }
        }

        /// <summary>Oculta lo que se escribe (para claves).</summary>
        [Category("ERPyME"), DefaultValue(false)]
        public bool Clave
        {
            get { return Caja.UseSystemPasswordChar; }
            set { Caja.UseSystemPasswordChar = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Error
        {
            get { return conError; }
            set { conError = value; Invalidate(); }
        }

        [Category("ERPyME")]
        public event EventHandler TextoCambiado
        {
            add { Caja.TextChanged += value; }
            remove { Caja.TextChanged -= value; }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color borde = conError ? Tema.Rojo : (conFoco ? Tema.Azul : Tema.Borde);
            using (GraphicsPath p = Tema.Redondeado(r, Tema.E(6)))
            {
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, p);
                using (Pen pen = new Pen(borde, conFoco || conError ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
        }
    }
}
