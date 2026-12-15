using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Barra de paginación para una grilla: muestra una página de filas por vez ("Mostrando 1–50 de 230"),
    /// con botones para ir a la primera, anterior, siguiente y última página y elegir cuántas filas ver por página.
    /// Las pantallas llenan la grilla como siempre; el paginador se entera solo cuando cambian las filas o el orden.
    /// La impresión y la exportación siguen incluyendo todas las filas.
    /// </summary>
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Windows.Forms.Design")]
    public class Paginador : Panel
    {
        private static readonly int[] Tamanos = { 25, 50, 100 };

        private readonly Label lblInfo;
        private readonly Label lblPagina;
        private readonly ComboBox cboPorPagina;
        private readonly BotonModerno btnPrimera, btnAnterior, btnSiguiente, btnUltima;
        private DataGridView grilla;
        private int filasPorPagina = 50;
        private int pagina;
        private bool pendiente;
        private bool irAPrimera;

        public Paginador()
        {
            BackColor = Tema.Superficie;
            Dock = DockStyle.Bottom;
            Size = new Size(600, 42);
            Padding = new Padding(0, 6, 0, 0);

            lblInfo = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.TextoSuave, Text = "Sin registros" };
            FlowLayoutPanel derecha = new FlowLayoutPanel
            {
                Dock = DockStyle.Right, Width = 440, WrapContents = false, BackColor = Tema.Superficie, Margin = new Padding(0)
            };
            Label lblPorPagina = new Label
            {
                Text = "Filas por página", AutoSize = false, Size = new Size(104, 36), TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.TextoSuave, Margin = new Padding(0)
            };
            cboPorPagina = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Width = 54, Margin = new Padding(6, 6, 10, 0) };
            foreach (int t in Tamanos) cboPorPagina.Items.Add(t);
            cboPorPagina.SelectedItem = filasPorPagina;
            btnPrimera = CrearBoton("«", "Primera página");
            btnAnterior = CrearBoton("‹", "Página anterior");
            lblPagina = new Label { AutoSize = false, Size = new Size(96, 36), TextAlign = ContentAlignment.MiddleCenter, ForeColor = Tema.Texto, Margin = new Padding(0), Text = "Página 1 de 1" };
            btnSiguiente = CrearBoton("›", "Página siguiente");
            btnUltima = CrearBoton("»", "Última página");
            derecha.Controls.AddRange(new Control[] { lblPorPagina, cboPorPagina, btnPrimera, btnAnterior, lblPagina, btnSiguiente, btnUltima });

            Controls.Add(lblInfo);
            Controls.Add(derecha);

            btnPrimera.Click += (s, e) => IrA(0);
            btnAnterior.Click += (s, e) => IrA(pagina - 1);
            btnSiguiente.Click += (s, e) => IrA(pagina + 1);
            btnUltima.Click += (s, e) => IrA(int.MaxValue);
            cboPorPagina.SelectedIndexChanged += (s, e) =>
            {
                if (cboPorPagina.SelectedItem is int n && n != filasPorPagina) FilasPorPagina = n;
            };
        }

        private static BotonModerno CrearBoton(string texto, string ayuda)
        {
            BotonModerno b = new BotonModerno(texto) { Estilo = EstiloBoton.Secundario, Size = new Size(34, 32), Margin = new Padding(2, 2, 2, 0) };
            b.AccessibleName = ayuda;
            return b;
        }

        /// <summary>Grilla que se pagina.</summary>
        [DefaultValue(null)]
        [Description("Grilla que se pagina.")]
        public DataGridView Grilla
        {
            get { return grilla; }
            set
            {
                if (grilla == value) return;
                if (grilla != null)
                {
                    grilla.RowsAdded -= AlCambiarFilas;
                    grilla.RowsRemoved -= AlCambiarFilas;
                    grilla.Sorted -= AlOrdenar;
                }
                grilla = value;
                if (grilla != null)
                {
                    grilla.RowsAdded += AlCambiarFilas;
                    grilla.RowsRemoved += AlCambiarFilas;
                    grilla.Sorted += AlOrdenar;
                }
                Programar(false);
            }
        }

        /// <summary>Cantidad de filas que se muestran en cada página (25, 50 o 100).</summary>
        [DefaultValue(50)]
        [Description("Cantidad de filas por página.")]
        public int FilasPorPagina
        {
            get { return filasPorPagina; }
            set
            {
                filasPorPagina = Math.Max(1, value);
                if (cboPorPagina != null && !Equals(cboPorPagina.SelectedItem, filasPorPagina) && Array.IndexOf(Tamanos, filasPorPagina) >= 0)
                    cboPorPagina.SelectedItem = filasPorPagina;
                Programar(true);
            }
        }

        private void AlCambiarFilas(object sender, EventArgs e) { Programar(false); }

        private void AlOrdenar(object sender, EventArgs e) { Programar(true); }

        /// <summary>Junta todos los cambios de una carga (una fila por vez) en una sola actualización.</summary>
        private void Programar(bool primeraPagina)
        {
            irAPrimera |= primeraPagina;
            if (pendiente) return;
            pendiente = true;
            if (IsHandleCreated) BeginInvoke(new Action(() => Aplicar(null)));
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (pendiente) BeginInvoke(new Action(() => Aplicar(null)));
        }

        private void IrA(int nuevaPagina)
        {
            Aplicar(nuevaPagina);
        }

        private void Aplicar(int? paginaPedida)
        {
            pendiente = false;
            if (grilla == null || grilla.IsDisposed || IsDisposed) return;
            int total = grilla.Rows.Count;
            int paginas = Math.Max(1, (total + filasPorPagina - 1) / filasPorPagina);
            if (paginaPedida.HasValue) pagina = paginaPedida.Value;
            else if (irAPrimera) pagina = 0;
            else pagina = grilla.CurrentRow != null ? grilla.CurrentRow.Index / filasPorPagina : 0;   // la página de la fila elegida
            irAPrimera = false;
            pagina = Math.Max(0, Math.Min(pagina, paginas - 1));
            int desde = pagina * filasPorPagina;
            int hasta = Math.Min(total, desde + filasPorPagina);

            // Primero se muestran las filas de la página, después se mueve la fila actual y al final se ocultan las demás
            // (DataGridView no permite ocultar la fila actual).
            for (int i = desde; i < hasta; i++)
                if (!grilla.Rows[i].Visible) grilla.Rows[i].Visible = true;
            int actual = grilla.CurrentRow == null ? -1 : grilla.CurrentRow.Index;
            if (actual >= 0 && (actual < desde || actual >= hasta || paginaPedida.HasValue))
            {
                DataGridViewColumn primera = grilla.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
                grilla.CurrentCell = hasta > desde && primera != null ? grilla.Rows[desde].Cells[primera.Index] : null;
            }
            for (int i = 0; i < total; i++)
                if ((i < desde || i >= hasta) && grilla.Rows[i].Visible) grilla.Rows[i].Visible = false;
            try { if (hasta > desde) grilla.FirstDisplayedScrollingRowIndex = desde; }
            catch (InvalidOperationException) { /* la grilla todavía no tiene tamaño */ }

            lblInfo.Text = total == 0 ? "Sin registros" : "Mostrando " + (desde + 1) + "–" + hasta + " de " + total;
            lblPagina.Text = "Página " + (pagina + 1) + " de " + paginas;
            btnPrimera.Enabled = btnAnterior.Enabled = pagina > 0;
            btnSiguiente.Enabled = btnUltima.Enabled = pagina < paginas - 1;
        }
    }
}
