using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace ERPyME.Presentacion.Estilo
{
    /// <summary>Colores, fuentes y formatos comunes a todas las pantallas (mismo estilo que los prototipos).</summary>
    public static class Tema
    {
        public static readonly Color Marino = Color.FromArgb(27, 42, 74);
        public static readonly Color MarinoClaro = Color.FromArgb(41, 59, 99);
        public static readonly Color MarinoTexto = Color.FromArgb(176, 190, 219);
        public static readonly Color Fondo = Color.FromArgb(218, 223, 231);
        public static readonly Color Superficie = Color.FromArgb(236, 239, 244);   // tarjetas, diálogos y paneles; los campos quedan en blanco
        public static readonly Color Blanco = Color.White;
        public static readonly Color Borde = Color.FromArgb(223, 228, 236);
        public static readonly Color Encabezado = Color.FromArgb(236, 240, 246);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Color TextoSuave = Color.FromArgb(107, 114, 128);
        public static readonly Color Azul = Color.FromArgb(37, 99, 235);
        public static readonly Color Verde = Color.FromArgb(22, 163, 74);
        public static readonly Color VerdeOscuro = Color.FromArgb(21, 128, 61);
        public static readonly Color Rojo = Color.FromArgb(220, 38, 38);
        public static readonly Color Naranja = Color.FromArgb(217, 119, 6);
        public static readonly Color Violeta = Color.FromArgb(124, 58, 237);
        public static readonly Color Gris = Color.FromArgb(120, 127, 140);
        public static readonly Color Seleccion = Color.FromArgb(225, 236, 254);

        public static readonly Font Fuente = new Font("Segoe UI", 9.75f);
        public static readonly Font FuenteNegrita = new Font("Segoe UI Semibold", 9.75f);
        public static readonly Font FuentePequena = new Font("Segoe UI", 8.5f);
        public static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 17f);
        public static readonly Font FuenteSubtitulo = new Font("Segoe UI Semibold", 12f);
        public static readonly Font FuenteValor = new Font("Segoe UI Semibold", 19f);
        public static readonly Font FuenteTotal = new Font("Segoe UI Semibold", 14f);
        public static readonly Font FuenteIconos = new Font("Segoe MDL2 Assets", 12f);
        public static readonly Font FuenteIconosGrande = new Font("Segoe MDL2 Assets", 30f);

        public static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        /// <summary>
        /// Impuestos de la venta según su comprobante: en la A, neto gravado e IVA por alícuota; en la B, el IVA contenido
        /// (Ley 27.743); en la C, que no se discrimina IVA.
        /// </summary>
        public static string DescribirImpuestos(ERPyME.Dominio.Venta v, string separador)
        {
            if (string.IsNullOrEmpty(v.TipoFactura)) return "";
            if (v.TipoFactura == "C") return "Factura C: sin IVA discriminado";
            System.Collections.Generic.List<ERPyME.Dominio.LineaIva> lineas = v.DesgloseIva();
            if (v.TipoFactura == "A")
                return "Neto gravado " + Moneda(System.Linq.Enumerable.Sum(lineas, l => l.Neto)) + separador
                     + string.Join(separador, System.Linq.Enumerable.Select(lineas, l => "IVA " + ERPyME.Dominio.Fiscal.DescribirAlicuota(l.Alicuota) + " " + Moneda(l.Iva)));
            return "IVA contenido " + Moneda(System.Linq.Enumerable.Sum(lineas, l => l.Iva)) + separador + "(Ley 27.743)";
        }

        private static Icon iconoApp;

        /// <summary>Ícono de la aplicación (Recursos\erpyme.ico, embebido) para las ventanas.</summary>
        public static Icon IconoApp
        {
            get
            {
                if (iconoApp == null)
                    using (System.IO.Stream s = typeof(Tema).Assembly.GetManifestResourceStream("ERPyME.Presentacion.erpyme.ico"))
                        iconoApp = s == null ? SystemIcons.Application : new Icon(s);
                return iconoApp;
            }
        }

        private static float escala = -1;

        /// <summary>Escala un tamaño en píxeles según los DPI de la pantalla.</summary>
        public static int E(int pixeles)
        {
            if (escala < 0)
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) escala = g.DpiX / 96f;
            }
            return (int)Math.Round(pixeles * escala);
        }

        public static string Moneda(decimal valor)
        {
            return "$ " + valor.ToString("N2", Cultura);
        }

        public static string Fecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy");
        }

        public static string Fecha(DateTime? fecha)
        {
            return fecha.HasValue ? Fecha(fecha.Value) : "—";
        }

        public static bool LeerDecimal(string texto, out decimal valor)
        {
            string limpio = (texto ?? "").Replace("$", "").Trim();
            return decimal.TryParse(limpio, NumberStyles.Number, Cultura, out valor)
                || decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        public static string EtiquetaEstado(string estado)
        {
            switch (estado)
            {
                case "BORRADOR": return "Borrador";
                case "PENDIENTE_APROBACION": return "Pendiente aprobación";
                case "APROBADA": return "Aprobada";
                case "RECHAZADA": return "Rechazada";
                case "ENVIADA": return "Enviada";
                case "RECIBIDA_PARCIAL": return "Recibida parcial";
                case "RECIBIDA": return "Recibida";
                case "CERRADA": return "Cerrada";
                case "ANULADA": return "Anulada";
                case "PAGADA": return "Pagada";
                case "PENDIENTE_PAGO": return "Pendiente de pago";
                default: return estado;
            }
        }

        public static Color ColorEstado(string estado)
        {
            switch (estado)
            {
                case "PENDIENTE_APROBACION": return Naranja;
                case "APROBADA": return Verde;
                case "ENVIADA": return Azul;
                case "RECIBIDA_PARCIAL": return Violeta;
                case "RECIBIDA": return VerdeOscuro;
                case "RECHAZADA": return Rojo;
                case "PAGADA": return VerdeOscuro;
                case "PENDIENTE_PAGO": return Naranja;
                case "Inactivo": return Gris;
                case "Activo": return Verde;
                case "Bajo mínimo": return Rojo;
                case "OK": return Verde;
                case "Débito": return Rojo;
                case "Crédito": return Verde;
                default: return Gris;
            }
        }

        public static Color Aclarar(Color c, float cantidad)
        {
            return Color.FromArgb(
                (int)(c.R + (255 - c.R) * cantidad),
                (int)(c.G + (255 - c.G) * cantidad),
                (int)(c.B + (255 - c.B) * cantidad));
        }

        public static Color Oscurecer(Color c, float cantidad)
        {
            return Color.FromArgb((int)(c.R * (1 - cantidad)), (int)(c.G * (1 - cantidad)), (int)(c.B * (1 - cantidad)));
        }

        public static GraphicsPath Redondeado(Rectangle r, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radio * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Dibuja una insignia redondeada (estado de la orden, del producto, etc.).</summary>
        public static void PintarInsignia(Graphics g, Rectangle celda, string texto, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Size medida = TextRenderer.MeasureText(texto, FuentePequena);
            int alto = E(20);
            Rectangle r = new Rectangle(celda.X + E(8), celda.Y + (celda.Height - alto) / 2, medida.Width + E(12), alto);
            using (GraphicsPath p = Redondeado(r, alto / 2))
            using (SolidBrush b = new SolidBrush(Aclarar(color, 0.85f)))
                g.FillPath(b, p);
            using (Font f = new Font("Segoe UI Semibold", 8.5f))
                TextRenderer.DrawText(g, texto, f, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Dibuja una barra de progreso fina con su porcentaje.</summary>
        public static void PintarProgreso(Graphics g, Rectangle celda, int porcentaje, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int ancho = Math.Max(E(40), celda.Width - E(56));
            Rectangle fondo = new Rectangle(celda.X + E(8), celda.Y + celda.Height / 2 - E(3), ancho, E(6));
            using (GraphicsPath p = Redondeado(fondo, E(3)))
            using (SolidBrush b = new SolidBrush(Encabezado)) g.FillPath(b, p);
            int lleno = (int)(fondo.Width * Math.Max(0, Math.Min(100, porcentaje)) / 100.0);
            if (lleno > 0)
            {
                Rectangle barra = new Rectangle(fondo.X, fondo.Y, Math.Max(E(6), lleno), fondo.Height);
                using (GraphicsPath p = Redondeado(barra, E(3)))
                using (SolidBrush b = new SolidBrush(color)) g.FillPath(b, p);
            }
            Rectangle texto = new Rectangle(fondo.Right + E(4), celda.Y, celda.Right - fondo.Right - E(4), celda.Height);
            TextRenderer.DrawText(g, porcentaje + " %", FuentePequena, texto, TextoSuave, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Aplica el estilo común a una grilla.</summary>
        public static void EstilizarGrilla(DataGridView g)
        {
            g.BackgroundColor = Superficie;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Borde;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Encabezado;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextoSuave;
            g.ColumnHeadersDefaultCellStyle.Font = FuenteNegrita;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Encabezado;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(E(4), 0, 0, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = E(38);
            g.DefaultCellStyle.Font = Fuente;
            g.DefaultCellStyle.ForeColor = Texto;
            g.DefaultCellStyle.BackColor = Blanco;
            g.DefaultCellStyle.SelectionBackColor = Seleccion;
            g.DefaultCellStyle.SelectionForeColor = Texto;
            g.DefaultCellStyle.Padding = new Padding(E(4), 0, E(4), 0);
            g.RowTemplate.Height = E(36);
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
        }
    }

    /// <summary>Glifos de la fuente Segoe MDL2 Assets (incluida en Windows 10 y 11).</summary>
    public static class Iconos
    {
        public const string Inicio = "\uE80F";
        public const string Proveedores = "\uE716";
        public const string Ordenes = "\uE7BF";
        public const string Recepcion = "\uE7B8";
        public const string CuentaCorriente = "\uE8C7";
        public const string Stock = "\uE8F1";
        public const string Ventas = "\uE719";
        public const string Clientes = "\uE77B";
        public const string Reportes = "\uE9D2";
        public const string Seguridad = "\uE72E";
        public const string Auditoria = "\uE81C";
        public const string Salir = "\uE7E8";
        public const string Agregar = "\uE710";
        public const string Buscar = "\uE721";
        public const string Guardar = "\uE74E";
        public const string Cancelar = "\uE711";
        public const string Aceptar = "\uE73E";
        public const string Advertencia = "\uE7BA";
        public const string Actualizar = "\uE72C";
        public const string Eliminar = "\uE74D";
        public const string Editar = "\uE70F";
        public const string Enviar = "\uE724";
        public const string Construccion = "\uE822";
        public const string Dinero = "\uE8C7";
        public const string Backup = "\uE777";
        public const string Carpeta = "\uE838";
        public const string Reloj = "\uE823";
        public const string Copias = "\uEA35";
    }
}
