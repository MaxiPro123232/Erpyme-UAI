using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Buscador para elegir un elemento de una lista larga (clientes, productos, ...) por código, nombre u otro dato.
    /// Filtra mientras se escribe, por todas las palabras y sin importar mayúsculas ni tildes; la grilla se ordena y pagina.
    /// Se elige con doble clic, Enter o "Seleccionar". Uso: <see cref="Elegir{T}"/>.
    /// </summary>
    public partial class DialogoBuscar : DialogoBase
    {
        private readonly List<Elemento> elementos = new List<Elemento>();

        /// <summary>Elemento elegido (null si se canceló).</summary>
        public object Seleccionado { get; private set; }

        private class Elemento
        {
            public object Objeto;
            public string[] Valores;
            public string Texto;
        }

        public DialogoBuscar()
        {
            InitializeComponent();
            Grillas.Preparar(grilla);
            txtBuscar.TextoCambiado += (s, e) => Filtrar();
            txtBuscar.Caja.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up) { MoverSeleccion(e.KeyCode == Keys.Down ? 1 : -1); e.Handled = true; }
                else if (e.KeyCode == Keys.Enter) { Elegir(); e.Handled = e.SuppressKeyPress = true; }
            };
            grilla.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { Elegir(); e.Handled = true; } };
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Elegir(); };
            btnSeleccionar.Click += (s, e) => Elegir();
            Shown += (s, e) => txtBuscar.Caja.Focus();
        }

        /// <summary>
        /// Muestra el buscador y devuelve el elemento elegido (o null si se cancela).
        /// encabezados: títulos de las columnas (código, nombre y hasta tres datos más); valores: lo que se muestra de cada elemento;
        /// buscarEn: el texto en el que se busca (por ejemplo, código + nombre + descripción).
        /// </summary>
        public static T Elegir<T>(IWin32Window dueno, string titulo, string[] encabezados, IEnumerable<T> lista,
                                  Func<T, string[]> valores, Func<T, string> buscarEn, string textoInicial = null) where T : class
        {
            using (DialogoBuscar d = new DialogoBuscar())
            {
                d.Text = d.Titulo = titulo;
                DataGridViewColumn[] columnas = { d.colCodigo, d.colNombre, d.colDato1, d.colDato2, d.colDato3 };
                for (int i = 0; i < columnas.Length; i++)
                {
                    columnas[i].Visible = i < encabezados.Length;
                    if (i < encabezados.Length) columnas[i].HeaderText = encabezados[i];
                }
                foreach (T x in lista)
                    d.elementos.Add(new Elemento { Objeto = x, Valores = valores(x), Texto = Normalizar(buscarEn(x)) });
                d.txtBuscar.Text = textoInicial ?? "";
                d.Filtrar();
                return d.ShowDialog(dueno) == DialogResult.OK ? d.Seleccionado as T : null;
            }
        }

        private void Filtrar()
        {
            string[] palabras = Normalizar(txtBuscar.Text).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            grilla.Rows.Clear();
            foreach (Elemento e in elementos.Where(x => palabras.All(p => x.Texto.Contains(p))))
            {
                int i = grilla.Rows.Add(e.Valores.Cast<object>().ToArray());
                grilla.Rows[i].Tag = e.Objeto;
            }
            Subtitulo = grilla.Rows.Count == elementos.Count
                ? elementos.Count + " en total. Buscá por código o por nombre y elegí con doble clic o Enter."
                : grilla.Rows.Count + " de " + elementos.Count + " coinciden con la búsqueda.";
        }

        private void MoverSeleccion(int paso)
        {
            List<DataGridViewRow> visibles = grilla.Rows.Cast<DataGridViewRow>().Where(r => r.Visible).ToList();
            if (visibles.Count == 0) return;
            int actual = grilla.CurrentRow == null ? -1 : visibles.IndexOf(grilla.CurrentRow);
            int nuevo = Math.Max(0, Math.Min(visibles.Count - 1, actual + paso));
            grilla.CurrentCell = visibles[nuevo].Cells[0];
        }

        private void Elegir()
        {
            DataGridViewRow fila = grilla.CurrentRow ?? grilla.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Visible);
            if (fila == null) return;
            Seleccionado = fila.Tag;
            DialogResult = DialogResult.OK;
        }

        /// <summary>Minúsculas y sin tildes, para buscar "LIBRERIA" y encontrar "Librería".</summary>
        private static string Normalizar(string texto)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in (texto ?? "").ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString();
        }
    }
}
