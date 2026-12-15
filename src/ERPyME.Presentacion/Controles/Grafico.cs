using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    public enum TipoGrafico { Barras, Torta }

    /// <summary>Un valor del gráfico: nombre de la categoría y su importe o cantidad.</summary>
    public class PuntoGrafico
    {
        public string Etiqueta { get; set; }
        public decimal Valor { get; set; }

        public PuntoGrafico(string etiqueta, decimal valor)
        {
            Etiqueta = etiqueta;
            Valor = valor;
        }
    }

    /// <summary>
    /// Gráfico de barras horizontales o de torta (anillo) dibujado con GDI+, sin librerías externas.
    /// Al cambiar los datos o el tipo se anima (las barras crecen y la torta se abre); al pasar el mouse se resalta
    /// la barra o porción y se muestra su valor. Las barras muestran hasta <see cref="MaximoBarras"/> categorías
    /// y la torta hasta <see cref="MaximoPorciones"/> (el resto se agrupa en "Otros").
    /// </summary>
    public class Grafico : Control
    {
        /// <summary>Paleta categórica (azul de la marca primero); legible sobre fondo claro.</summary>
        private static readonly Color[] Paleta =
        {
            Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74), Color.FromArgb(217, 119, 6), Color.FromArgb(124, 58, 237),
            Color.FromArgb(219, 39, 119), Color.FromArgb(8, 145, 178), Color.FromArgb(101, 163, 13), Color.FromArgb(234, 88, 12),
            Color.FromArgb(79, 70, 229)
        };
        private static readonly Color ColorOtros = Color.FromArgb(156, 163, 175);

        private const int DuracionAnimacion = 520;   // ms

        private readonly Timer reloj = new Timer { Interval = 15 };
        private readonly Stopwatch cronometro = new Stopwatch();
        private readonly ToolTip tip = new ToolTip { InitialDelay = 0, ReshowDelay = 0 };
        private List<PuntoGrafico> puntos = new List<PuntoGrafico>();
        private TipoGrafico tipo = TipoGrafico.Barras;
        private float progreso = 1f;
        private int resaltado = -1;

        // Zonas calculadas en el último dibujo, para saber qué hay debajo del mouse
        private readonly List<RectangleF> zonasBarras = new List<RectangleF>();
        private readonly List<RectangleF> zonasLeyenda = new List<RectangleF>();
        private RectangleF zonaTorta;
        private readonly List<Tuple<float, float>> angulos = new List<Tuple<float, float>>();

        /// <summary>Formato de los valores (por defecto moneda).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<decimal, string> FormatoValor { get; set; }

        [Category("ERPyME"), DefaultValue("")]
        public string TituloGrafico { get; set; }

        [Category("ERPyME"), DefaultValue(15)]
        public int MaximoBarras { get; set; }

        [Category("ERPyME"), DefaultValue(8)]
        public int MaximoPorciones { get; set; }

        public Grafico()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.White;
            Font = Tema.Fuente;
            TituloGrafico = "";
            MaximoBarras = 15;
            MaximoPorciones = 8;
            FormatoValor = Tema.Moneda;
            reloj.Tick += (s, e) =>
            {
                progreso = Math.Min(1f, cronometro.ElapsedMilliseconds / (float)DuracionAnimacion);
                if (progreso >= 1f) { reloj.Stop(); cronometro.Stop(); }
                Invalidate();
            };
        }

        [Category("ERPyME"), DefaultValue(TipoGrafico.Barras)]
        public TipoGrafico Tipo
        {
            get { return tipo; }
            set
            {
                if (tipo == value) return;
                tipo = value;
                Animar();
            }
        }

        /// <summary>Datos que se van a dibujar; se ordenan de mayor a menor.</summary>
        public void EstablecerDatos(IEnumerable<PuntoGrafico> datos)
        {
            puntos = (datos ?? Enumerable.Empty<PuntoGrafico>()).OrderByDescending(p => p.Valor).ToList();
            resaltado = -1;
            Animar();
        }

        public bool TieneDatos
        {
            get { return puntos.Count > 0; }
        }

        private void Animar()
        {
            if (!SystemInformation.UIEffectsEnabled || DesignMode)
            {
                progreso = 1f;
                Invalidate();
                return;
            }
            progreso = 0f;
            cronometro.Restart();
            reloj.Start();
            Invalidate();
        }

        /// <summary>Curva de salida suave (rápido al principio, frena al final).</summary>
        private static float Suavizar(float t)
        {
            float u = 1f - t;
            return 1f - u * u * u;
        }

        /// <summary>Datos que entran en la torta: solo valores positivos, con el resto agrupado en "Otros".</summary>
        private List<PuntoGrafico> PorcionesTorta()
        {
            List<PuntoGrafico> positivos = puntos.Where(p => p.Valor > 0).ToList();
            if (positivos.Count <= MaximoPorciones) return positivos;
            List<PuntoGrafico> r = positivos.Take(MaximoPorciones - 1).ToList();
            r.Add(new PuntoGrafico("Otros (" + (positivos.Count - MaximoPorciones + 1) + ")", positivos.Skip(MaximoPorciones - 1).Sum(p => p.Valor)));
            return r;
        }

        /// <summary>Los puntos que se ven en el gráfico: las barras mayores, o las porciones de la torta con "Otros".</summary>
        public List<PuntoGrafico> PuntosMostrados()
        {
            return tipo == TipoGrafico.Torta ? PorcionesTorta() : puntos.Take(MaximoBarras).ToList();
        }

        /// <summary>Cantidad total de categorías (antes de recortar a las que entran en el gráfico).</summary>
        public int TotalCategorias
        {
            get { return puntos.Count; }
        }

        /// <summary>Color con que se dibuja cada punto (el mismo que se usa al exportar).</summary>
        public Color ColorPunto(int i, PuntoGrafico p)
        {
            if (tipo == TipoGrafico.Barras) return p.Valor < 0 ? Tema.Rojo : Paleta[0];
            return ColorDe(i, p.Etiqueta);
        }

        private static Color ColorDe(int i, string etiqueta)
        {
            return etiqueta != null && etiqueta.StartsWith("Otros (") ? ColorOtros : Paleta[i % Paleta.Length];
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Dibujar(e.Graphics, ClientRectangle, true);
        }

        /// <summary>Dibuja el gráfico completo en el área indicada (también se usa para imprimir y guardar la imagen).</summary>
        public void Dibujar(Graphics g, Rectangle area, bool enPantalla)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (SolidBrush fondo = new SolidBrush(BackColor)) g.FillRectangle(fondo, area);
            zonasBarras.Clear();
            zonasLeyenda.Clear();
            angulos.Clear();

            Rectangle contenido = Rectangle.Inflate(area, -Tema.E(16), -Tema.E(12));
            if (!string.IsNullOrEmpty(TituloGrafico))
            {
                using (Font f = new Font("Segoe UI Semibold", 11f))
                    TextRenderer.DrawText(g, TituloGrafico, f, new Rectangle(contenido.X, contenido.Y, contenido.Width, Tema.E(26)), Tema.Texto,
                        TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                contenido = new Rectangle(contenido.X, contenido.Y + Tema.E(34), contenido.Width, contenido.Height - Tema.E(34));
            }

            float avance = enPantalla ? Suavizar(progreso) : 1f;
            if (puntos.Count == 0 || (tipo == TipoGrafico.Torta && !puntos.Any(p => p.Valor > 0)))
            {
                string aviso = puntos.Count == 0
                    ? "No hay datos para graficar con los filtros elegidos."
                    : "No hay valores positivos para mostrar en un gráfico de torta. Probá con el gráfico de barras.";
                TextRenderer.DrawText(g, aviso, Tema.Fuente, contenido, Tema.TextoSuave, TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }
            if (tipo == TipoGrafico.Barras) DibujarBarras(g, contenido, avance, enPantalla);
            else DibujarTorta(g, contenido, avance, enPantalla);
        }

        private void DibujarBarras(Graphics g, Rectangle r, float avance, bool enPantalla)
        {
            List<PuntoGrafico> visibles = puntos.Take(MaximoBarras).ToList();
            decimal max = Math.Max(0, visibles.Max(p => p.Valor));
            decimal min = Math.Min(0, visibles.Min(p => p.Valor));
            decimal rango = max - min;
            if (rango == 0) rango = 1;

            // Columna de etiquetas a la izquierda (hasta un tercio del ancho) y espacio para el valor a la derecha
            int anchoEtiquetas = Math.Min(r.Width / 3, visibles.Max(p => TextRenderer.MeasureText(p.Etiqueta ?? "", Tema.Fuente).Width) + Tema.E(12));
            int anchoValores = visibles.Max(p => TextRenderer.MeasureText(FormatoValor(p.Valor), Tema.FuenteNegrita).Width) + Tema.E(12);
            int pie = puntos.Count > visibles.Count ? Tema.E(24) : 0;
            Rectangle zona = new Rectangle(r.X + anchoEtiquetas, r.Y, Math.Max(Tema.E(40), r.Width - anchoEtiquetas - anchoValores), r.Height - pie);

            float paso = Math.Min(Tema.E(44), zona.Height / (float)visibles.Count);
            float grosor = Math.Max(Tema.E(6), paso * 0.62f);
            float cero = zona.X + (float)(-min / rango) * zona.Width;

            // Líneas guía verticales
            using (Pen guia = new Pen(Color.FromArgb(232, 235, 241)))
                for (int i = 0; i <= 4; i++)
                {
                    float x = zona.X + zona.Width * i / 4f;
                    g.DrawLine(guia, x, zona.Y, x, zona.Y + paso * visibles.Count);
                }

            for (int i = 0; i < visibles.Count; i++)
            {
                PuntoGrafico p = visibles[i];
                float y = zona.Y + paso * i + (paso - grosor) / 2;
                // Cada barra arranca un poco después de la anterior (efecto escalonado)
                float local = Math.Max(0f, Math.Min(1f, (avance * 1.4f) - i * (0.4f / Math.Max(1, visibles.Count))));
                float largo = (float)(Math.Abs(p.Valor) / rango) * zona.Width * Suavizar(local);
                RectangleF barra = p.Valor >= 0 ? new RectangleF(cero, y, largo, grosor) : new RectangleF(cero - largo, y, largo, grosor);

                Color color = p.Valor < 0 ? Tema.Rojo : Paleta[0];
                if (enPantalla && resaltado >= 0 && resaltado != i) color = Tema.Aclarar(color, 0.45f);
                if (barra.Width >= 1)
                {
                    Rectangle rb = Rectangle.Round(barra);
                    if (rb.Width < 1) rb.Width = 1;
                    using (GraphicsPath path = Tema.Redondeado(rb, Math.Min(Tema.E(4), rb.Width / 2)))
                    using (SolidBrush b = new SolidBrush(color)) g.FillPath(b, path);
                }

                Rectangle zonaEtiqueta = new Rectangle(r.X, (int)(zona.Y + paso * i), anchoEtiquetas - Tema.E(10), (int)paso);
                TextRenderer.DrawText(g, p.Etiqueta, Tema.Fuente, zonaEtiqueta, resaltado == i && enPantalla ? Tema.Texto : Tema.TextoSuave,
                    TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

                int xValor = (int)Math.Max(cero, barra.Right) + Tema.E(6);
                TextRenderer.DrawText(g, FormatoValor(p.Valor), Tema.FuenteNegrita,
                    new Rectangle(xValor, (int)(zona.Y + paso * i), anchoValores + Tema.E(20), (int)paso), Tema.Texto,
                    TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

                zonasBarras.Add(new RectangleF(r.X, zona.Y + paso * i, r.Width, paso));
            }

            // Eje en cero
            using (Pen eje = new Pen(Color.FromArgb(156, 163, 175)))
                g.DrawLine(eje, cero, zona.Y, cero, zona.Y + paso * visibles.Count);

            if (pie > 0)
                TextRenderer.DrawText(g, "Se muestran los " + visibles.Count + " mayores de " + puntos.Count + ".", Tema.FuentePequena,
                    new Rectangle(r.X, r.Bottom - pie, r.Width, pie), Tema.TextoSuave, TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private void DibujarTorta(Graphics g, Rectangle r, float avance, bool enPantalla)
        {
            List<PuntoGrafico> porciones = PorcionesTorta();
            decimal total = porciones.Sum(p => p.Valor);

            // Torta a la izquierda, leyenda a la derecha (o debajo si no hay ancho)
            bool leyendaAbajo = r.Width < Tema.E(560);
            int anchoLeyenda = leyendaAbajo ? r.Width : Math.Min(Tema.E(380), r.Width / 2);
            int altoLeyendaFila = Tema.E(26);
            int altoLeyenda = leyendaAbajo ? porciones.Count * altoLeyendaFila + Tema.E(8) : 0;
            int diametro = leyendaAbajo
                ? Math.Min(r.Width, r.Height - altoLeyenda)
                : Math.Min(r.Width - anchoLeyenda - Tema.E(24), r.Height);
            diametro = Math.Max(Tema.E(80), diametro - Tema.E(8));
            Rectangle circulo = leyendaAbajo
                ? new Rectangle(r.X + (r.Width - diametro) / 2, r.Y, diametro, diametro)
                : new Rectangle(r.X + (r.Width - anchoLeyenda - Tema.E(24) - diametro) / 2, r.Y + (r.Height - diametro) / 2, diametro, diametro);
            zonaTorta = circulo;

            float inicio = -90f;
            float barrido = 360f * avance;
            for (int i = 0; i < porciones.Count; i++)
            {
                float angulo = (float)(porciones[i].Valor / total) * 360f;
                angulos.Add(Tuple.Create(inicio, angulo));
                float visible = Math.Max(0f, Math.Min(angulo, barrido - (inicio + 90f)));
                if (visible > 0.05f)
                {
                    Rectangle c = circulo;
                    if (enPantalla && resaltado == i)
                    {
                        // la porción resaltada se separa un poco del centro
                        double medio = (inicio + angulo / 2) * Math.PI / 180;
                        c.Offset((int)(Math.Cos(medio) * Tema.E(8)), (int)(Math.Sin(medio) * Tema.E(8)));
                    }
                    Color color = ColorDe(i, porciones[i].Etiqueta);
                    if (enPantalla && resaltado >= 0 && resaltado != i) color = Tema.Aclarar(color, 0.45f);
                    using (SolidBrush b = new SolidBrush(color)) g.FillPie(b, c, inicio, visible);
                    using (Pen borde = new Pen(BackColor, Tema.E(2))) g.DrawPie(borde, c, inicio, visible);
                }
                inicio += angulo;
            }

            // Agujero central (anillo) con el total
            int agujero = (int)(diametro * 0.58f);
            Rectangle centro = new Rectangle(circulo.X + (diametro - agujero) / 2, circulo.Y + (diametro - agujero) / 2, agujero, agujero);
            using (SolidBrush b = new SolidBrush(BackColor)) g.FillEllipse(b, centro);
            string textoCentro = resaltado >= 0 && resaltado < porciones.Count && enPantalla
                ? Porcentaje(porciones[resaltado].Valor, total)
                : FormatoValor(total);
            string subCentro = resaltado >= 0 && resaltado < porciones.Count && enPantalla ? porciones[resaltado].Etiqueta : "Total";
            using (Font fValor = new Font("Segoe UI Semibold", agujero > Tema.E(150) ? 15f : 11f))
            {
                Rectangle arriba = new Rectangle(centro.X + Tema.E(8), centro.Y, centro.Width - Tema.E(16), centro.Height / 2 + Tema.E(4));
                Rectangle abajo = new Rectangle(centro.X + Tema.E(12), centro.Y + centro.Height / 2 + Tema.E(4), centro.Width - Tema.E(24), centro.Height / 2 - Tema.E(8));
                TextRenderer.DrawText(g, textoCentro, fValor, arriba, Tema.Texto, TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, subCentro, Tema.FuentePequena, abajo, Tema.TextoSuave, TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            }

            // Leyenda: color, nombre, porcentaje y valor
            int xl = leyendaAbajo ? r.X : r.Right - anchoLeyenda;
            int yl = leyendaAbajo ? circulo.Bottom + Tema.E(12) : r.Y + Math.Max(0, (r.Height - porciones.Count * altoLeyendaFila) / 2);
            for (int i = 0; i < porciones.Count; i++)
            {
                Rectangle fila = new Rectangle(xl, yl + i * altoLeyendaFila, anchoLeyenda, altoLeyendaFila);
                if (enPantalla && resaltado == i)
                    using (GraphicsPath p = Tema.Redondeado(fila, Tema.E(6)))
                    using (SolidBrush b = new SolidBrush(Tema.Seleccion)) g.FillPath(b, p);
                Rectangle muestra = new Rectangle(fila.X + Tema.E(8), fila.Y + (fila.Height - Tema.E(12)) / 2, Tema.E(12), Tema.E(12));
                using (GraphicsPath p = Tema.Redondeado(muestra, Tema.E(3)))
                using (SolidBrush b = new SolidBrush(ColorDe(i, porciones[i].Etiqueta))) g.FillPath(b, p);
                string valor = Porcentaje(porciones[i].Valor, total) + "   " + FormatoValor(porciones[i].Valor);
                int anchoValor = TextRenderer.MeasureText(valor, Tema.FuenteNegrita).Width;
                TextRenderer.DrawText(g, porciones[i].Etiqueta, Tema.Fuente,
                    new Rectangle(muestra.Right + Tema.E(8), fila.Y, fila.Width - anchoValor - Tema.E(40), fila.Height), Tema.Texto,
                    TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                TextRenderer.DrawText(g, valor, Tema.FuenteNegrita, new Rectangle(fila.Right - anchoValor - Tema.E(8), fila.Y, anchoValor, fila.Height), Tema.Texto,
                    TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                zonasLeyenda.Add(fila);
            }

            int negativos = puntos.Count(p => p.Valor <= 0);
            if (negativos > 0 && !leyendaAbajo)
                TextRenderer.DrawText(g, negativos + " registro(s) con valor cero o negativo no se incluyen en la torta.", Tema.FuentePequena,
                    new Rectangle(xl, yl + porciones.Count * altoLeyendaFila + Tema.E(8), anchoLeyenda, Tema.E(36)), Tema.TextoSuave,
                    TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.WordBreak);
        }

        private static string Porcentaje(decimal valor, decimal total)
        {
            return total == 0 ? "0 %" : (valor * 100 / total).ToString("N1", Tema.Cultura) + " %";
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int nuevo = BuscarIndice(e.Location);
            if (nuevo == resaltado) return;
            resaltado = nuevo;
            Cursor = nuevo >= 0 ? Cursors.Hand : Cursors.Default;
            if (nuevo >= 0)
            {
                PuntoGrafico p = tipo == TipoGrafico.Barras ? puntos[nuevo] : PorcionesTorta()[nuevo];
                tip.Show(p.Etiqueta + ": " + FormatoValor(p.Valor), this, e.X + Tema.E(14), e.Y + Tema.E(14));
            }
            else tip.Hide(this);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            resaltado = -1;
            tip.Hide(this);
            Invalidate();
        }

        private int BuscarIndice(Point punto)
        {
            if (progreso < 1f) return -1;
            if (tipo == TipoGrafico.Barras)
                return zonasBarras.FindIndex(z => z.Contains(punto));

            int enLeyenda = zonasLeyenda.FindIndex(z => z.Contains(punto));
            if (enLeyenda >= 0) return enLeyenda;
            float cx = zonaTorta.X + zonaTorta.Width / 2, cy = zonaTorta.Y + zonaTorta.Height / 2;
            float dx = punto.X - cx, dy = punto.Y - cy;
            double distancia = Math.Sqrt(dx * dx + dy * dy);
            if (distancia > zonaTorta.Width / 2 || distancia < zonaTorta.Width * 0.29) return -1;
            double angulo = Math.Atan2(dy, dx) * 180 / Math.PI;   // -180..180, 0 = derecha
            for (int i = 0; i < angulos.Count; i++)
            {
                double a = angulo;
                while (a < angulos[i].Item1) a += 360;
                if (a <= angulos[i].Item1 + angulos[i].Item2) return i;
            }
            return -1;
        }

        /// <summary>Imagen del gráfico (sin animación ni resaltado) para guardar o imprimir.</summary>
        public Bitmap CrearImagen(int ancho, int alto)
        {
            Bitmap bmp = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp)) Dibujar(g, new Rectangle(0, 0, ancho, alto), false);
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                reloj.Dispose();
                tip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
