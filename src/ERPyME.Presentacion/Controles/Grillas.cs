using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>Ayudas para grillas: crear columnas y dibujar insignias o barras de progreso en celdas.</summary>
    public static class Grillas
    {
        /// <summary>
        /// Aplica el estilo común a una grilla armada en el diseñador: vuelve a fijar los tamaños según los DPI de la pantalla,
        /// activa el doble búfer y alinea a la derecha los encabezados de las columnas numéricas.
        /// </summary>
        public static void Preparar(DataGridView g)
        {
            Tema.EstilizarGrilla(g);
            typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(g, true, null);
            foreach (DataGridViewColumn c in g.Columns)
                if (c.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight)
                    c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>Opciones del filtro de estado (baja lógica): mismo orden en todas las pantallas.</summary>
        public static readonly string[] OpcionesEstado = { "Activos", "Inactivos", "Todos" };

        /// <summary>Carga las opciones del filtro de estado y deja elegida la primera (solo activos).</summary>
        public static void PrepararFiltroEstado(ComboBox combo)
        {
            combo.Items.Clear();
            combo.Items.AddRange(OpcionesEstado);
            combo.SelectedIndex = 0;
        }

        /// <summary>true = solo activos, false = solo inactivos, null = activos e inactivos.</summary>
        public static bool? EstadoElegido(ComboBox combo)
        {
            switch (combo.SelectedIndex)
            {
                case 1: return false;
                case 2: return null;
                default: return true;
            }
        }

        /// <summary>Texto del filtro de estado para mostrar o imprimir ("Solo activos", "Solo inactivos", "Activos e inactivos").</summary>
        public static string DescribirEstado(ComboBox combo)
        {
            bool? estado = EstadoElegido(combo);
            return estado == true ? "Solo activos" : estado == false ? "Solo inactivos" : "Activos e inactivos";
        }

        public static DataGridViewTextBoxColumn Columna(DataGridView g, string nombre, string titulo, float peso,
                                                         bool derecha = false, bool soloLectura = true)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn
            {
                Name = nombre, HeaderText = titulo, FillWeight = peso, ReadOnly = soloLectura,
                SortMode = soloLectura ? DataGridViewColumnSortMode.Automatic : DataGridViewColumnSortMode.NotSortable
            };
            if (derecha)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (!soloLectura)
            {
                c.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                c.DefaultCellStyle.Font = Tema.FuenteNegrita;
            }
            g.Columns.Add(c);
            return c;
        }

        /// <summary>La columna muestra su valor como insignia; el color sale del Tag de la celda (o del texto).</summary>
        public static void ActivarInsignias(DataGridView g, string columna)
        {
            g.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || g.Columns[e.ColumnIndex].Name != columna) return;
                e.PaintBackground(e.CellBounds, true);
                DataGridViewCell celda = g.Rows[e.RowIndex].Cells[e.ColumnIndex];
                string texto = Convert.ToString(e.Value);
                string clave = celda.Tag as string ?? texto;
                if (!string.IsNullOrEmpty(texto)) Tema.PintarInsignia(e.Graphics, e.CellBounds, texto, Tema.ColorEstado(clave));
                e.Handled = true;
            };
        }

        /// <summary>La columna (con un entero 0-100) se muestra como barra de progreso.</summary>
        public static void ActivarProgreso(DataGridView g, string columna, Color color)
        {
            g.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || g.Columns[e.ColumnIndex].Name != columna) return;
                e.PaintBackground(e.CellBounds, true);
                int valor;
                if (int.TryParse(Convert.ToString(e.Value), out valor))
                    Tema.PintarProgreso(e.Graphics, e.CellBounds, valor, valor >= 100 ? Tema.VerdeOscuro : color);
                e.Handled = true;
            };
        }

        /// <summary>En las columnas editables solo se permite escribir dígitos (y coma si se pide).</summary>
        public static void SoloNumeros(DataGridView g, bool conDecimales, params string[] columnas)
        {
            g.EditingControlShowing += (s, e) =>
            {
                TextBox caja = e.Control as TextBox;
                if (caja == null) return;
                caja.KeyPress -= FiltrarEntero;
                caja.KeyPress -= FiltrarDecimal;
                if (Array.IndexOf(columnas, g.CurrentCell.OwningColumn.Name) >= 0)
                    caja.KeyPress += conDecimales ? new KeyPressEventHandler(FiltrarDecimal) : new KeyPressEventHandler(FiltrarEntero);
            };
        }

        private static void FiltrarEntero(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private static void FiltrarDecimal(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true;
        }

        public static void FiltrarDecimalCaja(TextBox caja)
        {
            caja.KeyPress += FiltrarDecimal;
        }

        /// <summary>Exporta las columnas visibles de la grilla a un archivo CSV (separado por ";" para abrirlo con Excel).</summary>
        public static bool ExportarCsv(DataGridView g, IWin32Window dueno, string nombreSugerido)
        {
            using (SaveFileDialog d = new SaveFileDialog
            {
                Title = "Exportar a Excel (CSV)",
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = nombreSugerido + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"
            })
            {
                if (d.ShowDialog(dueno) != DialogResult.OK) return false;
                StringBuilder sb = new StringBuilder();
                List<DataGridViewColumn> columnas = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                sb.AppendLine(string.Join(";", columnas.Select(c => Csv(c.HeaderText))));
                foreach (DataGridViewRow r in g.Rows)
                    if (!r.IsNewRow) sb.AppendLine(string.Join(";", columnas.Select(c => Csv(Convert.ToString(r.Cells[c.Index].FormattedValue)))));
                File.WriteAllText(d.FileName, sb.ToString(), new UTF8Encoding(true));
                return true;
            }
        }

        private static string Csv(string valor)
        {
            valor = (valor ?? "").Replace("$ ", "");
            return valor.IndexOfAny(new[] { ';', '"', '\n' }) >= 0 ? "\"" + valor.Replace("\"", "\"\"") + "\"" : valor;
        }
    }
}
