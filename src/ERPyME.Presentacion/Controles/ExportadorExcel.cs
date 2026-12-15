using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Gráfico a incluir en el libro de Excel: los mismos puntos y colores que se ven en pantalla.</summary>
    public class GraficoExcel
    {
        public string Titulo { get; set; }
        public TipoGrafico Tipo { get; set; }
        public string NombreCategoria { get; set; }
        public string NombreValor { get; set; }
        public bool Moneda { get; set; }
        public List<PuntoGrafico> Puntos { get; set; } = new List<PuntoGrafico>();
        public List<Color> Colores { get; set; } = new List<Color>();
        /// <summary>Aclaración que va debajo de la tabla (por ejemplo, si el gráfico muestra solo las mayores categorías).</summary>
        public string Nota { get; set; }
    }

    /// <summary>
    /// Genera un libro de Excel (.xlsx) sin depender de Excel ni de librerías externas: el formato es un ZIP con XML
    /// (Office Open XML). Si se pasa un gráfico, la primera hoja tiene la tabla resumida y un gráfico nativo de Excel
    /// (barras o anillo) que se puede editar; la hoja "Datos" tiene el reporte completo con números y fechas reales
    /// (no texto), filtros y la fila de títulos fija.
    /// </summary>
    public static class ExportadorExcel
    {
        private const string HojaGrafico = "Gráfico";
        private const string HojaDatos = "Datos";

        // Estilos (índices de cellXfs en styles.xml)
        private const int EstiloEncabezado = 1, EstiloMoneda = 2, EstiloEntero = 3, EstiloFecha = 4, EstiloTitulo = 5,
                          EstiloSubtitulo = 6, EstiloDecimal = 7, EstiloPorcentaje = 8, EstiloTotal = 9, EstiloTotalMoneda = 10,
                          EstiloTotalEntero = 11;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static void Guardar(string archivo, string titulo, string subtitulo, DataTable datos, GraficoExcel grafico,
            Func<DataColumn, object, string> textoCelda = null)
        {
            bool conGrafico = grafico != null && grafico.Puntos.Count > 0;
            List<string> hojas = new List<string>();
            if (conGrafico) hojas.Add(HojaGrafico);
            hojas.Add(HojaDatos);

            if (File.Exists(archivo)) File.Delete(archivo);
            using (ZipArchive zip = ZipFile.Open(archivo, ZipArchiveMode.Create))
            {
                Escribir(zip, "[Content_Types].xml", TiposDeContenido(hojas.Count, conGrafico));
                Escribir(zip, "_rels/.rels",
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                    + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
                    + "</Relationships>");
                Escribir(zip, "xl/workbook.xml", Libro(hojas, datos));
                Escribir(zip, "xl/_rels/workbook.xml.rels", RelacionesLibro(hojas.Count));
                Escribir(zip, "xl/styles.xml", Estilos());

                int n = 1;
                if (conGrafico)
                {
                    Escribir(zip, "xl/worksheets/sheet1.xml", HojaDelGrafico(titulo, subtitulo, grafico));
                    Escribir(zip, "xl/worksheets/_rels/sheet1.xml.rels",
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                        + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing\" Target=\"../drawings/drawing1.xml\"/>"
                        + "</Relationships>");
                    Escribir(zip, "xl/drawings/drawing1.xml", Dibujo(grafico));
                    Escribir(zip, "xl/drawings/_rels/drawing1.xml.rels",
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                        + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/chart\" Target=\"../charts/chart1.xml\"/>"
                        + "</Relationships>");
                    Escribir(zip, "xl/charts/chart1.xml", Grafico(grafico));
                    n++;
                }
                Escribir(zip, "xl/worksheets/sheet" + n + ".xml", HojaDeDatos(titulo, subtitulo, datos, !conGrafico, textoCelda));
            }
        }

        // ------------------------------------------------------------------ Paquete

        private static void Escribir(ZipArchive zip, string ruta, string xml)
        {
            ZipArchiveEntry e = zip.CreateEntry(ruta, CompressionLevel.Optimal);
            using (StreamWriter w = new StreamWriter(e.Open(), new UTF8Encoding(false)))
            {
                w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n");
                w.Write(xml);
            }
        }

        private static string TiposDeContenido(int hojas, bool conGrafico)
        {
            StringBuilder sb = new StringBuilder("<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
                + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>");
            for (int i = 1; i <= hojas; i++)
                sb.Append("<Override PartName=\"/xl/worksheets/sheet" + i + ".xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
            if (conGrafico)
                sb.Append("<Override PartName=\"/xl/drawings/drawing1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.drawing+xml\"/>"
                    + "<Override PartName=\"/xl/charts/chart1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.drawingml.chart+xml\"/>");
            return sb.Append("</Types>").ToString();
        }

        private static string Libro(List<string> hojas, DataTable datos)
        {
            StringBuilder sb = new StringBuilder("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
                + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><bookViews><workbookView activeTab=\"0\"/></bookViews><sheets>");
            for (int i = 0; i < hojas.Count; i++)
                sb.Append("<sheet name=\"" + Esc(hojas[i]) + "\" sheetId=\"" + (i + 1) + "\" r:id=\"rId" + (i + 1) + "\"/>");
            sb.Append("</sheets>");
            if (datos.Columns.Count > 0 && datos.Rows.Count > 0)
                sb.Append("<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"" + (hojas.Count - 1) + "\" hidden=\"1\">'"
                    + HojaDatos + "'!$A$4:$" + Columna(datos.Columns.Count - 1) + "$" + (4 + datos.Rows.Count) + "</definedName></definedNames>");
            return sb.Append("</workbook>").ToString();
        }

        private static string RelacionesLibro(int hojas)
        {
            StringBuilder sb = new StringBuilder("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            for (int i = 1; i <= hojas; i++)
                sb.Append("<Relationship Id=\"rId" + i + "\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet" + i + ".xml\"/>");
            sb.Append("<Relationship Id=\"rId" + (hojas + 1) + "\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>");
            return sb.Append("</Relationships>").ToString();
        }

        private static string Estilos()
        {
            return "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<numFmts count=\"2\"><numFmt numFmtId=\"164\" formatCode=\"&quot;$ &quot;#,##0.00\"/><numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy\"/></numFmts>"
                + "<fonts count=\"4\">"
                + "<font><sz val=\"10\"/><color rgb=\"FF1F2937\"/><name val=\"Segoe UI\"/><family val=\"2\"/></font>"
                + "<font><b/><sz val=\"10\"/><color rgb=\"FF1F2937\"/><name val=\"Segoe UI\"/><family val=\"2\"/></font>"
                + "<font><b/><sz val=\"15\"/><color rgb=\"FF111827\"/><name val=\"Segoe UI\"/><family val=\"2\"/></font>"
                + "<font><sz val=\"9\"/><color rgb=\"FF6B7280\"/><name val=\"Segoe UI\"/><family val=\"2\"/></font>"
                + "</fonts>"
                + "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFE8EDF5\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>"
                + "<borders count=\"3\"><border><left/><right/><top/><bottom/><diagonal/></border>"
                + "<border><left/><right/><top/><bottom style=\"thin\"><color rgb=\"FF9CA3AF\"/></bottom><diagonal/></border>"
                + "<border><left/><right/><top style=\"thin\"><color rgb=\"FF9CA3AF\"/></top><bottom/><diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"12\">"
                + "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"                                                       // 0
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>"     // 1 encabezado
                + "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"                            // 2 moneda
                + "<xf numFmtId=\"3\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"                              // 3 entero
                + "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"><alignment horizontal=\"left\"/></xf>" // 4 fecha
                + "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>"                                     // 5 título
                + "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>"                                     // 6 subtítulo
                + "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"                              // 7 decimal
                + "<xf numFmtId=\"10\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"                             // 8 porcentaje
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"2\" xfId=\"0\" applyFont=\"1\" applyBorder=\"1\"/>"                    // 9 total
                + "<xf numFmtId=\"164\" fontId=\"1\" fillId=\"0\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyBorder=\"1\"/>" // 10 total moneda
                + "<xf numFmtId=\"3\" fontId=\"1\" fillId=\"0\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyBorder=\"1\"/>"   // 11 total entero
                + "</cellXfs>"
                + "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>"
                + "</styleSheet>";
        }

        // ------------------------------------------------------------------ Hojas

        private static string HojaDelGrafico(string titulo, string subtitulo, GraficoExcel g)
        {
            bool torta = g.Tipo == TipoGrafico.Torta;
            int primera = 5, ultima = primera + g.Puntos.Count - 1;
            StringBuilder filas = new StringBuilder();
            filas.Append(Fila(1, Texto("A1", titulo, EstiloTitulo)));
            filas.Append(Fila(2, Texto("A2", subtitulo, EstiloSubtitulo)));
            filas.Append(Fila(4, Texto("A4", g.NombreCategoria, EstiloEncabezado) + Texto("B4", g.NombreValor, EstiloEncabezado)
                + (torta ? Texto("C4", "Participación", EstiloEncabezado) : "")));
            decimal total = g.Puntos.Sum(p => p.Valor);
            int estiloValor = g.Moneda ? EstiloMoneda : EstiloEntero;
            for (int i = 0; i < g.Puntos.Count; i++)
            {
                int f = primera + i;
                PuntoGrafico p = g.Puntos[i];
                filas.Append(Fila(f, Texto("A" + f, p.Etiqueta, 0) + Numero("B" + f, p.Valor, estiloValor)
                    + (torta ? Formula("C" + f, "IF(SUM($B$" + primera + ":$B$" + ultima + ")=0,0,B" + f + "/SUM($B$" + primera + ":$B$" + ultima + "))",
                        total == 0 ? 0 : p.Valor / total, EstiloPorcentaje) : "")));
            }
            int filaTotal = ultima + 1;
            filas.Append(Fila(filaTotal, Texto("A" + filaTotal, "Total", EstiloTotal)
                + Formula("B" + filaTotal, "SUM(B" + primera + ":B" + ultima + ")", total, g.Moneda ? EstiloTotalMoneda : EstiloTotalEntero)
                + (torta ? Formula("C" + filaTotal, "SUM(C" + primera + ":C" + ultima + ")", total == 0 ? 0 : 1, EstiloPorcentaje) : "")));
            if (!string.IsNullOrEmpty(g.Nota))
                filas.Append(Fila(filaTotal + 2, Texto("A" + (filaTotal + 2), g.Nota, EstiloSubtitulo)));

            double anchoA = Math.Min(45, Math.Max(14, g.Puntos.Max(p => (p.Etiqueta ?? "").Length) + 3));
            double anchoB = Math.Max(14, (g.NombreValor ?? "").Length + 4);
            return "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheetViews><sheetView workbookViewId=\"0\" tabSelected=\"1\" showGridLines=\"0\"/></sheetViews>"
                + "<sheetFormatPr defaultRowHeight=\"15\"/>"
                + "<cols><col min=\"1\" max=\"1\" width=\"" + anchoA.ToString(Inv) + "\" customWidth=\"1\"/>"
                + "<col min=\"2\" max=\"2\" width=\"" + anchoB.ToString(Inv) + "\" customWidth=\"1\"/>"
                + "<col min=\"3\" max=\"3\" width=\"14\" customWidth=\"1\"/><col min=\"4\" max=\"4\" width=\"3\" customWidth=\"1\"/></cols>"
                + "<sheetData>" + filas + "</sheetData>"
                + "<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>"
                + "<pageSetup orientation=\"landscape\"/>"
                + "<drawing r:id=\"rId1\"/></worksheet>";
        }

        private static string HojaDeDatos(string titulo, string subtitulo, DataTable datos, bool activa, Func<DataColumn, object, string> textoCelda)
        {
            List<DataColumn> columnas = datos.Columns.Cast<DataColumn>().ToList();
            StringBuilder filas = new StringBuilder();
            filas.Append(Fila(1, Texto("A1", titulo, EstiloTitulo)));
            filas.Append(Fila(2, Texto("A2", subtitulo, EstiloSubtitulo)));
            filas.Append(Fila(4, string.Concat(columnas.Select((c, i) => Texto(Columna(i) + "4", c.ColumnName, EstiloEncabezado)))));
            double[] anchos = columnas.Select(c => (double)Math.Max(10, c.ColumnName.Length + 4)).ToArray();

            int f = 5;
            foreach (DataRow fila in datos.Rows)
            {
                StringBuilder celdas = new StringBuilder();
                for (int i = 0; i < columnas.Count; i++)
                {
                    DataColumn c = columnas[i];
                    object v = fila[c];
                    string r = Columna(i) + f;
                    if (v == DBNull.Value || v == null) continue;
                    Type t = c.DataType;
                    if (t == typeof(decimal)) { celdas.Append(Numero(r, Convert.ToDecimal(v), EstiloMoneda)); anchos[i] = Math.Max(anchos[i], 16); }
                    else if (t == typeof(int) || t == typeof(long) || t == typeof(short)) celdas.Append(Numero(r, Convert.ToDecimal(v), EstiloEntero));
                    else if (t == typeof(double) || t == typeof(float)) celdas.Append(Numero(r, Convert.ToDecimal(v), EstiloDecimal));
                    else if (t == typeof(DateTime))
                    {
                        celdas.Append("<c r=\"" + r + "\" s=\"" + EstiloFecha + "\"><v>" + Convert.ToDateTime(v).ToOADate().ToString(Inv) + "</v></c>");
                        anchos[i] = Math.Max(anchos[i], 12);
                    }
                    else
                    {
                        string texto = textoCelda != null ? textoCelda(c, v) : Convert.ToString(v);
                        celdas.Append(Texto(r, texto, 0));
                        anchos[i] = Math.Max(anchos[i], Math.Min(50, (texto ?? "").Length + 2));
                    }
                }
                filas.Append(Fila(f++, celdas.ToString()));
            }

            StringBuilder cols = new StringBuilder("<cols>");
            for (int i = 0; i < anchos.Length; i++)
                cols.Append("<col min=\"" + (i + 1) + "\" max=\"" + (i + 1) + "\" width=\"" + anchos[i].ToString(Inv) + "\" customWidth=\"1\"/>");
            cols.Append("</cols>");
            string filtro = columnas.Count > 0 && datos.Rows.Count > 0
                ? "<autoFilter ref=\"A4:" + Columna(columnas.Count - 1) + (4 + datos.Rows.Count) + "\"/>" : "";

            return "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheetViews><sheetView workbookViewId=\"0\"" + (activa ? " tabSelected=\"1\"" : "") + ">"
                + "<pane ySplit=\"4\" topLeftCell=\"A5\" activePane=\"bottomLeft\" state=\"frozen\"/><selection pane=\"bottomLeft\" activeCell=\"A5\" sqref=\"A5\"/></sheetView></sheetViews>"
                + "<sheetFormatPr defaultRowHeight=\"15\"/>"
                + (anchos.Length > 0 ? cols.ToString() : "")
                + "<sheetData>" + filas + "</sheetData>" + filtro
                + "<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>"
                + "<pageSetup orientation=\"landscape\"/></worksheet>";
        }

        // ------------------------------------------------------------------ Gráfico

        /// <summary>Ubica el gráfico a la derecha de la tabla (desde la columna E); las barras crecen con la cantidad de categorías.</summary>
        private static string Dibujo(GraficoExcel g)
        {
            int filas = g.Tipo == TipoGrafico.Torta ? 24 : Math.Max(20, (int)Math.Ceiling(g.Puntos.Count * 1.6) + 6);
            return "<xdr:wsDr xmlns:xdr=\"http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">"
                + "<xdr:twoCellAnchor editAs=\"oneCell\">"
                + "<xdr:from><xdr:col>4</xdr:col><xdr:colOff>0</xdr:colOff><xdr:row>3</xdr:row><xdr:rowOff>0</xdr:rowOff></xdr:from>"
                + "<xdr:to><xdr:col>15</xdr:col><xdr:colOff>0</xdr:colOff><xdr:row>" + (3 + filas) + "</xdr:row><xdr:rowOff>0</xdr:rowOff></xdr:to>"
                + "<xdr:graphicFrame macro=\"\"><xdr:nvGraphicFramePr><xdr:cNvPr id=\"2\" name=\"Gráfico 1\"/><xdr:cNvGraphicFramePr/></xdr:nvGraphicFramePr>"
                + "<xdr:xfrm><a:off x=\"0\" y=\"0\"/><a:ext cx=\"0\" cy=\"0\"/></xdr:xfrm>"
                + "<a:graphic><a:graphicData uri=\"http://schemas.openxmlformats.org/drawingml/2006/chart\">"
                + "<c:chart xmlns:c=\"http://schemas.openxmlformats.org/drawingml/2006/chart\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" r:id=\"rId1\"/>"
                + "</a:graphicData></a:graphic></xdr:graphicFrame><xdr:clientData/></xdr:twoCellAnchor></xdr:wsDr>";
        }

        private static string Grafico(GraficoExcel g)
        {
            bool torta = g.Tipo == TipoGrafico.Torta;
            int primera = 5, ultima = primera + g.Puntos.Count - 1;
            string hoja = "'" + HojaGrafico + "'!";
            string formato = g.Moneda ? "\"$ \"#,##0" : "#,##0";

            StringBuilder cat = new StringBuilder("<c:cat><c:strRef><c:f>" + Esc(hoja + "$A$" + primera + ":$A$" + ultima) + "</c:f><c:strCache><c:ptCount val=\"" + g.Puntos.Count + "\"/>");
            StringBuilder val = new StringBuilder("<c:val><c:numRef><c:f>" + Esc(hoja + "$B$" + primera + ":$B$" + ultima) + "</c:f><c:numCache><c:formatCode>General</c:formatCode><c:ptCount val=\"" + g.Puntos.Count + "\"/>");
            StringBuilder puntos = new StringBuilder();
            for (int i = 0; i < g.Puntos.Count; i++)
            {
                cat.Append("<c:pt idx=\"" + i + "\"><c:v>" + Esc(g.Puntos[i].Etiqueta) + "</c:v></c:pt>");
                val.Append("<c:pt idx=\"" + i + "\"><c:v>" + g.Puntos[i].Valor.ToString(Inv) + "</c:v></c:pt>");
                Color color = i < g.Colores.Count ? g.Colores[i] : Color.FromArgb(37, 99, 235);
                puntos.Append("<c:dPt><c:idx val=\"" + i + "\"/>" + (torta ? "<c:bubble3D val=\"0\"/>" : "<c:invertIfNegative val=\"0\"/>")
                    + "<c:spPr>" + Relleno(color) + (torta ? "<a:ln w=\"19050\"><a:solidFill><a:srgbClr val=\"FFFFFF\"/></a:solidFill></a:ln>" : "<a:ln><a:noFill/></a:ln>")
                    + "</c:spPr></c:dPt>");
            }
            cat.Append("</c:strCache></c:strRef></c:cat>");
            val.Append("</c:numCache></c:numRef></c:val>");

            string serieNombre = "<c:tx><c:strRef><c:f>" + Esc(hoja + "$B$4") + "</c:f><c:strCache><c:ptCount val=\"1\"/><c:pt idx=\"0\"><c:v>"
                + Esc(g.NombreValor) + "</c:v></c:pt></c:strCache></c:strRef></c:tx>";
            string sinBorde = "<c:spPr><a:noFill/><a:ln><a:noFill/></a:ln></c:spPr>";
            string etiquetas = torta
                ? "<c:dLbls><c:numFmt formatCode=\"0%\" sourceLinked=\"0\"/>" + sinBorde
                  + "<c:txPr><a:bodyPr/><a:lstStyle/><a:p><a:pPr><a:defRPr sz=\"900\" b=\"1\"><a:solidFill><a:srgbClr val=\"FFFFFF\"/></a:solidFill></a:defRPr></a:pPr><a:endParaRPr lang=\"es-AR\"/></a:p></c:txPr>"
                  + "<c:showLegendKey val=\"0\"/><c:showVal val=\"0\"/><c:showCatName val=\"0\"/><c:showSerName val=\"0\"/><c:showPercent val=\"1\"/><c:showBubbleSize val=\"0\"/><c:showLeaderLines val=\"1\"/></c:dLbls>"
                : "<c:dLbls><c:numFmt formatCode=\"" + Esc(formato) + "\" sourceLinked=\"0\"/>" + sinBorde
                  + "<c:txPr><a:bodyPr/><a:lstStyle/><a:p><a:pPr><a:defRPr sz=\"900\" b=\"1\"><a:solidFill><a:srgbClr val=\"374151\"/></a:solidFill></a:defRPr></a:pPr><a:endParaRPr lang=\"es-AR\"/></a:p></c:txPr>"
                  + "<c:dLblPos val=\"outEnd\"/><c:showLegendKey val=\"0\"/><c:showVal val=\"1\"/><c:showCatName val=\"0\"/><c:showSerName val=\"0\"/><c:showPercent val=\"0\"/><c:showBubbleSize val=\"0\"/></c:dLbls>";

            string area;
            if (torta)
            {
                area = "<c:doughnutChart><c:varyColors val=\"1\"/><c:ser><c:idx val=\"0\"/><c:order val=\"0\"/>" + serieNombre
                    + puntos + etiquetas + cat + val + "</c:ser><c:firstSliceAng val=\"0\"/><c:holeSize val=\"55\"/></c:doughnutChart>"
                    + "<c:spPr><a:noFill/><a:ln><a:noFill/></a:ln></c:spPr>";
            }
            else
            {
                // Barras horizontales, la mayor arriba (como en pantalla): el eje de categorías va invertido y el de valores cruza abajo
                area = "<c:barChart><c:barDir val=\"bar\"/><c:grouping val=\"clustered\"/><c:varyColors val=\"0\"/>"
                    + "<c:ser><c:idx val=\"0\"/><c:order val=\"0\"/>" + serieNombre + "<c:spPr>" + Relleno(Color.FromArgb(37, 99, 235)) + "</c:spPr>"
                    + "<c:invertIfNegative val=\"0\"/>" + puntos + etiquetas + cat + val + "</c:ser>"
                    + "<c:gapWidth val=\"55\"/><c:axId val=\"50010001\"/><c:axId val=\"50010002\"/></c:barChart>"
                    + "<c:catAx><c:axId val=\"50010001\"/><c:scaling><c:orientation val=\"maxMin\"/></c:scaling><c:delete val=\"0\"/><c:axPos val=\"l\"/>"
                    + "<c:numFmt formatCode=\"General\" sourceLinked=\"0\"/><c:majorTickMark val=\"none\"/><c:minorTickMark val=\"none\"/><c:tickLblPos val=\"low\"/>"
                    + "<c:spPr><a:ln w=\"9525\"><a:solidFill><a:srgbClr val=\"9CA3AF\"/></a:solidFill></a:ln></c:spPr>"
                    + "<c:crossAx val=\"50010002\"/><c:crosses val=\"autoZero\"/><c:auto val=\"1\"/><c:lblAlgn val=\"ctr\"/><c:lblOffset val=\"100\"/><c:noMultiLvlLbl val=\"0\"/></c:catAx>"
                    + "<c:valAx><c:axId val=\"50010002\"/><c:scaling><c:orientation val=\"minMax\"/></c:scaling><c:delete val=\"0\"/><c:axPos val=\"b\"/>"
                    + "<c:majorGridlines><c:spPr><a:ln w=\"6350\"><a:solidFill><a:srgbClr val=\"E5E7EB\"/></a:solidFill></a:ln></c:spPr></c:majorGridlines>"
                    + "<c:numFmt formatCode=\"" + Esc(formato) + "\" sourceLinked=\"0\"/><c:majorTickMark val=\"none\"/><c:minorTickMark val=\"none\"/><c:tickLblPos val=\"nextTo\"/>"
                    + "<c:spPr><a:ln><a:noFill/></a:ln></c:spPr>"
                    + "<c:crossAx val=\"50010001\"/><c:crosses val=\"max\"/><c:crossBetween val=\"between\"/></c:valAx>"
                    + "<c:spPr><a:noFill/><a:ln><a:noFill/></a:ln></c:spPr>";
            }

            string leyenda = torta
                ? "<c:legend><c:legendPos val=\"r\"/><c:overlay val=\"0\"/></c:legend>"
                : "";
            return "<c:chartSpace xmlns:c=\"http://schemas.openxmlformats.org/drawingml/2006/chart\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" "
                + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<c:lang val=\"es-AR\"/><c:roundedCorners val=\"0\"/>"
                + "<c:chart><c:title><c:tx><c:rich><a:bodyPr/><a:lstStyle/><a:p><a:pPr><a:defRPr sz=\"1300\" b=\"1\"/></a:pPr>"
                + "<a:r><a:rPr lang=\"es-AR\" sz=\"1300\" b=\"1\"><a:solidFill><a:srgbClr val=\"111827\"/></a:solidFill></a:rPr><a:t>" + Esc(g.Titulo) + "</a:t></a:r></a:p></c:rich></c:tx>"
                + "<c:overlay val=\"0\"/></c:title><c:autoTitleDeleted val=\"0\"/>"
                + "<c:plotArea><c:layout/>" + area + "</c:plotArea>" + leyenda
                + "<c:plotVisOnly val=\"1\"/><c:dispBlanksAs val=\"gap\"/></c:chart>"
                + "<c:spPr><a:solidFill><a:srgbClr val=\"FFFFFF\"/></a:solidFill><a:ln w=\"9525\"><a:solidFill><a:srgbClr val=\"E5E7EB\"/></a:solidFill></a:ln></c:spPr>"
                + "<c:txPr><a:bodyPr/><a:lstStyle/><a:p><a:pPr><a:defRPr sz=\"900\"><a:solidFill><a:srgbClr val=\"4B5563\"/></a:solidFill>"
                + "<a:latin typeface=\"Segoe UI\"/></a:defRPr></a:pPr><a:endParaRPr lang=\"es-AR\"/></a:p></c:txPr>"
                + "</c:chartSpace>";
        }

        private static string Relleno(Color c)
        {
            return "<a:solidFill><a:srgbClr val=\"" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2") + "\"/></a:solidFill>";
        }

        // ------------------------------------------------------------------ Celdas

        private static string Fila(int numero, string celdas)
        {
            return "<row r=\"" + numero + "\">" + celdas + "</row>";
        }

        private static string Texto(string referencia, string texto, int estilo)
        {
            return "<c r=\"" + referencia + "\" t=\"inlineStr\"" + (estilo > 0 ? " s=\"" + estilo + "\"" : "")
                + "><is><t xml:space=\"preserve\">" + Esc(texto) + "</t></is></c>";
        }

        private static string Numero(string referencia, decimal valor, int estilo)
        {
            return "<c r=\"" + referencia + "\" s=\"" + estilo + "\"><v>" + valor.ToString(Inv) + "</v></c>";
        }

        private static string Formula(string referencia, string formula, decimal valor, int estilo)
        {
            return "<c r=\"" + referencia + "\" s=\"" + estilo + "\"><f>" + Esc(formula) + "</f><v>" + valor.ToString(Inv) + "</v></c>";
        }

        /// <summary>Letra de la columna (0 = A, 26 = AA).</summary>
        private static string Columna(int indice)
        {
            string s = "";
            for (int n = indice + 1; n > 0; n = (n - 1) / 26) s = (char)('A' + (n - 1) % 26) + s;
            return s;
        }

        /// <summary>Escapa el texto para XML y quita los caracteres de control que el formato no admite.</summary>
        private static string Esc(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            StringBuilder sb = new StringBuilder(texto.Length);
            foreach (char ch in texto)
            {
                switch (ch)
                {
                    case '&': sb.Append("&amp;"); break;
                    case '<': sb.Append("&lt;"); break;
                    case '>': sb.Append("&gt;"); break;
                    case '"': sb.Append("&quot;"); break;
                    default:
                        if (ch >= 0x20 || ch == '\t' || ch == '\n' || ch == '\r') sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
