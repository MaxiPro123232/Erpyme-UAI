using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>
    /// Reportes de compras, ventas, stock y cuentas corrientes, con exportación a Excel (CSV) e impresión.
    /// Cada reporte se puede ver como tabla o como gráfico de barras o de torta: se elige qué columna medir ("Valor")
    /// y por cuál agrupar ("Agrupar por"); el gráfico se imprime o se guarda como imagen PNG.
    /// </summary>
    public partial class PantallaReportes : VistaBase
    {
        private const string CantidadRegistros = "Cantidad de registros";

        /// <summary>Columnas preferidas para agrupar y medir, en orden; si el reporte no las tiene se usa la primera que sirva.</summary>
        private static readonly string[] CategoriasPreferidas = { "Proveedor", "Cliente", "Producto", "Cliente o proveedor", "Rubro", "Estado", "Tipo" };
        private static readonly string[] ValoresPreferidos = { "Total órdenes", "Total vendido", "Importe", "Valorizado", "Saldo", "Total" };
        private static readonly string[] NoAgrupables = { "Activo", "CUIT", "Código" };

        private readonly ControladorReporte controlador = new ControladorReporte();
        private Reporte generado;
        private string filtrosGenerados;
        private DataTable tablaGenerada;
        private bool llenandoOpciones;

        public PantallaReportes()
        {
            InitializeComponent();
            Titulo = "Reportes";
            Subtitulo = "Información de compras, ventas, stock y cuentas corrientes";
            foreach (Reporte r in controlador.Disponibles()) cboReporte.Items.Add(r);
            cboActivos.SelectedIndex = 0;
            DateTime hoy = DateTime.Today;
            dtpDesde.Value = new DateTime(hoy.Year, 1, 1);
            dtpHasta.Value = hoy;
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, "Estado");
            Grillas.ActivarInsignias(grilla, "Situación");

            cboReporte.SelectedIndexChanged += (s, e) => Generar();
            cboActivos.SelectedIndexChanged += (s, e) => Generar();
            cboCliente.SelectedIndexChanged += (s, e) => Generar();
            btnGenerar.Click += (s, e) => Generar();
            btnExportar.Click += (s, e) => Ejecutar(ExportarExcel);
            tip.SetToolTip(btnExportar, "Exportar a Excel (.xlsx). En la vista de barras o torta, el libro incluye el gráfico.");
            btnImprimir.Click += (s, e) => Ejecutar(() =>
            {
                if (generado == null) return;
                if (selectorVista.Modo == ModoVista.Tabla) ImpresionGrilla.VistaPrevia(grilla, FindForm(), generado.Nombre, filtrosGenerados);
                else ImprimirGrafico();
            });

            selectorVista.ModoCambiado += (s, e) => CambiarVista();
            cboValor.SelectedIndexChanged += (s, e) => { if (!llenandoOpciones) ActualizarGrafico(); };
            cboCategoria.SelectedIndexChanged += (s, e) => { if (!llenandoOpciones) ActualizarGrafico(); };
            btnGuardarImagen.Click += (s, e) => Ejecutar(GuardarImagen);
            btnExportar.Visible = btnImprimir.Visible = btnGuardarImagen.Visible = Accesos.Puede(CatalogoPermisos.ReportesExportar);
        }

        public override void Cargar()
        {
            if (cboReporte.Items.Count == 0)
            {
                lblDescripcion.Text = "No tenés permisos para ver ningún reporte.";
                return;
            }
            if (cboReporte.SelectedIndex < 0) cboReporte.SelectedIndex = 0;
        }

        private void Generar()
        {
            Reporte r = cboReporte.SelectedItem as Reporte;
            if (r == null) return;
            dtpDesde.Enabled = dtpHasta.Enabled = r.UsaPeriodo;
            cboActivos.Enabled = r.UsaActivos;
            // Los reportes de un cliente muestran el selector de cliente en el lugar del filtro de activos
            cboActivos.Visible = !r.UsaCliente;
            cboCliente.Visible = r.UsaCliente;
            if (r.UsaCliente)
            {
                CargarClientes();
                if (cboCliente.Items.Count == 0)
                {
                    lblDescripcion.Text = "No hay clientes cargados.";
                    return;
                }
                if (cboCliente.SelectedItem == null)
                {
                    cboCliente.SelectedIndex = 0;   // dispara SelectedIndexChanged, que vuelve a generar
                    return;
                }
            }
            Ejecutar(() =>
            {
                bool soloActivos = cboActivos.SelectedIndex == 0;
                DataTable tabla = controlador.Generar(r, dtpDesde.Value, dtpHasta.Value, soloActivos,
                    r.UsaCliente ? cboCliente.SelectedItem as Cliente : null);
                generado = r;
                tablaGenerada = tabla;
                filtrosGenerados = ControladorReporte.DescribirFiltros(r, dtpDesde.Value, dtpHasta.Value, soloActivos);
                lblDescripcion.Text = r.Descripcion + "  ·  " + filtrosGenerados;
                Mostrar(tabla);
                LlenarOpcionesGrafico(tabla);
                ActualizarGrafico();
            });
        }

        /// <summary>Carga los clientes la primera vez que se elige un reporte de un cliente.</summary>
        private void CargarClientes()
        {
            if (cboCliente.Items.Count > 0) return;
            Ejecutar(() =>
            {
                foreach (Cliente c in controlador.Clientes()) cboCliente.Items.Add(c);
            });
        }

        /// <summary>Arma las columnas a partir de la tabla: importes con formato moneda y alineados a la derecha.</summary>
        private void Mostrar(DataTable tabla)
        {
            grilla.Rows.Clear();
            grilla.Columns.Clear();
            foreach (DataColumn c in tabla.Columns)
            {
                bool numero = EsNumerica(c);
                Grillas.Columna(grilla, c.ColumnName, c.ColumnName, numero ? 12 : (c.DataType == typeof(DateTime) ? 11 : 22), numero);
            }
            foreach (DataRow fila in tabla.Rows)
            {
                object[] valores = tabla.Columns.Cast<DataColumn>().Select(c => Formatear(c, fila[c])).ToArray();
                int i = grilla.Rows.Add(valores);
                if (tabla.Columns.Contains("Estado")) grilla.Rows[i].Cells["Estado"].Tag = Convert.ToString(fila["Estado"]);
            }
            DataColumn importe = tabla.Columns.Cast<DataColumn>().LastOrDefault(c => c.DataType == typeof(decimal));
            lblResumen.Text = tabla.Rows.Count + " registros"
                + (importe == null ? "" : "  ·  " + importe.ColumnName + ": " + Tema.Moneda(tabla.Rows.Cast<DataRow>().Sum(f => f[importe] == DBNull.Value ? 0 : Convert.ToDecimal(f[importe]))));
        }

        private static bool EsNumerica(DataColumn c)
        {
            return c.DataType == typeof(decimal) || c.DataType == typeof(int) || c.DataType == typeof(long)
                || c.DataType == typeof(double) || c.DataType == typeof(short);
        }

        private static object Formatear(DataColumn c, object valor)
        {
            if (valor == DBNull.Value) return "";
            if (c.DataType == typeof(decimal)) return Tema.Moneda(Convert.ToDecimal(valor));
            if (c.DataType == typeof(double)) return Convert.ToDouble(valor).ToString("N1", Tema.Cultura);
            if (c.DataType == typeof(DateTime))
            {
                DateTime fecha = Convert.ToDateTime(valor);
                return fecha.TimeOfDay == TimeSpan.Zero ? Tema.Fecha(fecha) : fecha.ToString("dd/MM/yyyy HH:mm", Tema.Cultura);
            }
            if (c.ColumnName == "Estado") return Tema.EtiquetaEstado(Convert.ToString(valor));
            return valor;
        }

        // ---------------------------------------------------------------- Gráficos

        /// <summary>
        /// Carga los combos "Valor" (columnas numéricas y la cantidad de registros) y "Agrupar por" (columnas de texto).
        /// Si el reporte nuevo tiene las mismas columnas que ya estaban elegidas, se conservan.
        /// </summary>
        private void LlenarOpcionesGrafico(DataTable tabla)
        {
            string valorAnterior = cboValor.SelectedItem as string;
            string categoriaAnterior = cboCategoria.SelectedItem as string;
            List<string> valores = tabla.Columns.Cast<DataColumn>().Where(EsNumerica).Select(c => c.ColumnName).ToList();
            valores.Add(CantidadRegistros);
            List<string> categorias = tabla.Columns.Cast<DataColumn>()
                .Where(c => c.DataType == typeof(string) && !NoAgrupables.Contains(c.ColumnName)).Select(c => c.ColumnName).ToList();
            if (categorias.Count == 0)
                categorias = tabla.Columns.Cast<DataColumn>().Where(c => c.DataType == typeof(string)).Select(c => c.ColumnName).ToList();

            llenandoOpciones = true;
            try
            {
                cboValor.Items.Clear();
                cboValor.Items.AddRange(valores.Cast<object>().ToArray());
                cboValor.SelectedItem = valores.Contains(valorAnterior) ? valorAnterior
                    : ValoresPreferidos.FirstOrDefault(valores.Contains)
                      ?? valores.FirstOrDefault(v => tabla.Columns.Contains(v) && tabla.Columns[v].DataType == typeof(decimal))
                      ?? valores[0];

                cboCategoria.Items.Clear();
                cboCategoria.Items.AddRange(categorias.Cast<object>().ToArray());
                if (categorias.Count > 0)
                    cboCategoria.SelectedItem = categorias.Contains(categoriaAnterior) ? categoriaAnterior
                        : CategoriasPreferidas.FirstOrDefault(categorias.Contains) ?? categorias[0];
            }
            finally
            {
                llenandoOpciones = false;
            }
        }

        /// <summary>Agrupa las filas del reporte por la columna elegida y suma el valor elegido (o cuenta los registros).</summary>
        private void ActualizarGrafico()
        {
            string valor = cboValor.SelectedItem as string;
            string categoria = cboCategoria.SelectedItem as string;
            if (tablaGenerada == null || valor == null || categoria == null)
            {
                grafico.TituloGrafico = "";
                grafico.EstablecerDatos(null);
                return;
            }
            bool contar = valor == CantidadRegistros;
            bool moneda = !contar && tablaGenerada.Columns[valor].DataType == typeof(decimal);
            grafico.FormatoValor = moneda ? (Func<decimal, string>)Tema.Moneda : v => v.ToString("N0", Tema.Cultura);
            grafico.TituloGrafico = valor + " por " + categoria.ToLower();

            IEnumerable<PuntoGrafico> datos = tablaGenerada.Rows.Cast<DataRow>()
                .GroupBy(f => Etiqueta(f, categoria))
                .Select(g => new PuntoGrafico(g.Key, contar ? g.Count() : g.Sum(f => f[valor] == DBNull.Value ? 0m : Convert.ToDecimal(f[valor]))));
            grafico.EstablecerDatos(datos);
        }

        private static string Etiqueta(DataRow fila, string columna)
        {
            string texto = fila[columna] == DBNull.Value ? "" : Convert.ToString(fila[columna]);
            if (columna == "Estado") texto = Tema.EtiquetaEstado(texto);
            return string.IsNullOrWhiteSpace(texto) ? "(sin dato)" : texto;
        }

        private void CambiarVista()
        {
            bool tabla = selectorVista.Modo == ModoVista.Tabla;
            SuspendLayout();
            grilla.Visible = tabla;
            paginador.Visible = tabla;
            grafico.Visible = !tabla;
            opcionesGrafico.Visible = !tabla;
            if (!tabla) grafico.Tipo = selectorVista.Modo == ModoVista.Barras ? TipoGrafico.Barras : TipoGrafico.Torta;
            ResumeLayout(true);
            if (!tabla) ActualizarGrafico();
        }

        /// <summary>
        /// Exporta el reporte a un libro de Excel con los datos reales (números, importes y fechas). Si se está viendo el
        /// gráfico, el libro empieza con una hoja "Gráfico": la tabla resumida y el mismo gráfico, nativo de Excel.
        /// </summary>
        private void ExportarExcel()
        {
            if (generado == null || tablaGenerada == null)
            {
                Notificar("Generá un reporte antes de exportarlo.", TipoNotificacion.Advertencia);
                return;
            }
            bool conGrafico = selectorVista.Modo != ModoVista.Tabla && grafico.TieneDatos;
            using (SaveFileDialog d = new SaveFileDialog
            {
                Title = "Exportar a Excel",
                Filter = "Libro de Excel (*.xlsx)|*.xlsx",
                FileName = generado.Nombre.Replace(" ", "_").ToLower() + (conGrafico ? "_grafico" : "") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx"
            })
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    ExportadorExcel.Guardar(d.FileName, generado.Nombre,
                        filtrosGenerados + "  ·  Emitido el " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                        tablaGenerada, conGrafico ? GraficoParaExcel() : null,
                        (c, v) => c.ColumnName == "Estado" ? Tema.EtiquetaEstado(Convert.ToString(v)) : Convert.ToString(v));
                }
                catch (System.IO.IOException)
                {
                    throw new ReglaNegocioException("No se pudo guardar el archivo. Si está abierto en Excel, cerralo y volvé a exportar.");
                }
                Notificar(conGrafico ? "Reporte y gráfico exportados a Excel" : "Reporte exportado a Excel");
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(d.FileName) { UseShellExecute = true });
                }
                catch (Exception)
                {
                    // sin Excel (u otro programa para .xlsx) el archivo queda guardado igual
                }
            }
        }

        /// <summary>El gráfico tal como se ve: mismos puntos (con "Otros" en la torta), colores y formato de los valores.</summary>
        private GraficoExcel GraficoParaExcel()
        {
            string valor = (string)cboValor.SelectedItem;
            string categoria = (string)cboCategoria.SelectedItem;
            List<PuntoGrafico> puntos = grafico.PuntosMostrados();
            GraficoExcel g = new GraficoExcel
            {
                Titulo = grafico.TituloGrafico,
                Tipo = grafico.Tipo,
                NombreCategoria = categoria,
                NombreValor = valor,
                Moneda = valor != CantidadRegistros && tablaGenerada.Columns[valor].DataType == typeof(decimal),
                Puntos = puntos,
                Colores = puntos.Select((p, i) => grafico.ColorPunto(i, p)).ToList()
            };
            if (grafico.TotalCategorias > puntos.Count || puntos.Any(p => p.Etiqueta.StartsWith("Otros (")))
                g.Nota = "El gráfico resume " + grafico.TotalCategorias + " categorías"
                    + (grafico.Tipo == TipoGrafico.Barras ? " (se muestran las " + puntos.Count + " mayores)" : " (las más chicas se agrupan en \"Otros\")")
                    + ". El detalle completo está en la hoja Datos.";
            return g;
        }

        private void GuardarImagen()
        {
            if (generado == null || !grafico.TieneDatos)
            {
                Notificar("No hay datos para guardar en la imagen.", TipoNotificacion.Advertencia);
                return;
            }
            using (SaveFileDialog d = new SaveFileDialog
            {
                Filter = "Imagen PNG (*.png)|*.png",
                FileName = generado.Nombre.Replace(" ", "_").ToLower() + "_" + (grafico.Tipo == TipoGrafico.Barras ? "barras" : "torta") + ".png"
            })
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                using (Bitmap imagen = grafico.CrearImagen(1400, 800)) imagen.Save(d.FileName, ImageFormat.Png);
            }
            Notificar("Gráfico guardado como imagen");
        }

        /// <summary>Imprime el gráfico (con vista previa) en una hoja apaisada con el título del reporte y sus filtros.</summary>
        private void ImprimirGrafico()
        {
            using (PrintDocument doc = new PrintDocument { DocumentName = generado.Nombre })
            using (Font fTitulo = new Font("Segoe UI Semibold", 14f))
            using (Font fTexto = new Font("Segoe UI", 8.5f))
            {
                doc.DefaultPageSettings.Landscape = true;
                doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                doc.PrintPage += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    Rectangle area = e.MarginBounds;
                    float y = area.Top;
                    g.DrawString(generado.Nombre, fTitulo, Brushes.Black, area.Left, y);
                    y += fTitulo.GetHeight(g) + 2;
                    g.DrawString(filtrosGenerados + "  ·  Emitido el " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fTexto, Brushes.DimGray, area.Left, y);
                    y += fTexto.GetHeight(g) + 12;
                    Rectangle zona = new Rectangle(area.Left, (int)y, area.Width, area.Bottom - (int)y);
                    // La hoja se mide en centésimas de pulgada: la imagen se dibuja con ese tamaño en píxeles y se escala
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    using (Bitmap imagen = grafico.CrearImagen(zona.Width, zona.Height))
                        g.DrawImage(imagen, zona);
                    e.HasMorePages = false;
                };
                using (PrintPreviewDialog vista = new PrintPreviewDialog { Document = doc, Width = 1100, Height = 800, Text = "Vista previa - " + generado.Nombre })
                    vista.ShowDialog(FindForm());
            }
        }
    }
}
