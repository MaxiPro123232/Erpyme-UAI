using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Imprime el contenido de una grilla (con vista previa), con título, fecha y numeración de páginas.</summary>
    public static class ImpresionGrilla
    {
        public static void VistaPrevia(DataGridView grilla, IWin32Window dueno, string titulo, string subtitulo)
        {
            List<DataGridViewColumn> columnas = grilla.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            List<string[]> filas = grilla.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow)
                .Select(r => columnas.Select(c => Convert.ToString(r.Cells[c.Index].FormattedValue)).ToArray()).ToList();
            int siguiente = 0, pagina = 0;
            string empresa = Empresa();

            using (PrintDocument doc = new PrintDocument { DocumentName = titulo })
            using (Font fTitulo = new Font("Segoe UI Semibold", 14f))
            using (Font fTexto = new Font("Segoe UI", 8.5f))
            using (Font fEncabezado = new Font("Segoe UI Semibold", 8.5f))
            {
                doc.DefaultPageSettings.Landscape = columnas.Count > 5;
                doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                doc.BeginPrint += (s, e) => { siguiente = 0; pagina = 0; };
                doc.PrintPage += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    Rectangle area = e.MarginBounds;
                    float y = area.Top;
                    pagina++;
                    if (empresa != null)
                    {
                        g.DrawString(empresa, fEncabezado, Brushes.DimGray, area.Left, y);
                        y += fEncabezado.GetHeight(g) + 4;
                    }
                    g.DrawString(titulo, fTitulo, Brushes.Black, area.Left, y);
                    y += fTitulo.GetHeight(g) + 2;
                    g.DrawString(subtitulo + "  ·  Emitido el " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fTexto, Brushes.DimGray, area.Left, y);
                    y += fTexto.GetHeight(g) + 12;

                    float pesoTotal = columnas.Sum(c => c.FillWeight);
                    float[] anchos = columnas.Select(c => area.Width * c.FillWeight / pesoTotal).ToArray();
                    float alto = fTexto.GetHeight(g) + 8;
                    using (SolidBrush fondo = new SolidBrush(Tema.Encabezado)) g.FillRectangle(fondo, area.Left, y, area.Width, alto);
                    Celdas(g, columnas.Select(c => c.HeaderText).ToArray(), columnas, anchos, area.Left, y, alto, fEncabezado);
                    y += alto;

                    while (siguiente < filas.Count && y + alto <= area.Bottom - 20)
                    {
                        Celdas(g, filas[siguiente], columnas, anchos, area.Left, y, alto, fTexto);
                        g.DrawLine(Pens.Gainsboro, area.Left, y + alto, area.Right, y + alto);
                        y += alto;
                        siguiente++;
                    }
                    g.DrawString("Página " + pagina + "  ·  " + filas.Count + " registros", fTexto, Brushes.DimGray, area.Left, area.Bottom - 12);
                    e.HasMorePages = siguiente < filas.Count;
                };
                using (PrintPreviewDialog vista = new PrintPreviewDialog { Document = doc, Width = 1100, Height = 800, Text = "Vista previa - " + titulo })
                    vista.ShowDialog(dueno);
            }
        }

        /// <summary>Razón social, CUIT y condición frente al IVA de la empresa (null si todavía no se cargaron).</summary>
        private static string Empresa()
        {
            try
            {
                ERPyME.Dominio.Empresa e = new ERPyME.Aplicacion.ControladorEmpresa().Obtener();
                return e.EstaConfigurada ? e.RazonSocial + "  ·  CUIT " + e.Cuit + "  ·  " + e.CondicionIva : null;
            }
            catch (Exception)
            {
                return null;   // sin conexión: se imprime sin el encabezado de la empresa
            }
        }

        private static void Celdas(Graphics g, string[] valores, List<DataGridViewColumn> columnas, float[] anchos, float x, float y, float alto, Font fuente)
        {
            for (int i = 0; i < valores.Length; i++)
            {
                bool derecha = columnas[i].DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight;
                RectangleF r = new RectangleF(x + 3, y + 4, anchos[i] - 6, alto - 4);
                using (StringFormat f = new StringFormat { Alignment = derecha ? StringAlignment.Far : StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                    g.DrawString(valores[i], fuente, Brushes.Black, r, f);
                x += anchos[i];
            }
        }
    }
}
