using System;
using System.Globalization;
using System.Windows.Forms;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Grilla con el estilo común del sistema ya aplicado (también en el diseñador).
    /// Las pantallas llaman a <see cref="Grillas.Preparar"/> después de InitializeComponent para ajustar los tamaños a los DPI.
    /// Las columnas con SortMode = Automatic se ordenan con un clic en el encabezado; los importes, cantidades y fechas
    /// se comparan por su valor (no como texto). Para paginarla se le asocia un <see cref="Paginador"/>.
    /// </summary>
    public class Grilla : DataGridView
    {
        private static readonly string[] FormatosFecha = { "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss" };

        public Grilla()
        {
            Tema.EstilizarGrilla(this);
            ScrollBars = ScrollBars.Vertical;
            DoubleBuffered = true;
        }

        protected override void OnSortCompare(DataGridViewSortCompareEventArgs e)
        {
            e.SortResult = Comparar(e.CellValue1, e.CellValue2);
            if (e.SortResult == 0) e.SortResult = e.RowIndex1.CompareTo(e.RowIndex2);   // orden estable
            e.Handled = true;
            base.OnSortCompare(e);
        }

        /// <summary>Compara dos valores de celda: primero como número o importe, después como fecha y si no como texto.</summary>
        public static int Comparar(object a, object b)
        {
            string ta = Convert.ToString(a, Tema.Cultura) ?? "";
            string tb = Convert.ToString(b, Tema.Cultura) ?? "";
            if (ta.Length == 0 || tb.Length == 0) return (ta.Length == 0 ? 0 : 1) - (tb.Length == 0 ? 0 : 1);   // vacíos primero
            decimal na, nb;
            if (LeerNumero(a, ta, out na) && LeerNumero(b, tb, out nb)) return na.CompareTo(nb);
            DateTime fa, fb;
            if (LeerFecha(a, ta, out fa) && LeerFecha(b, tb, out fb)) return fa.CompareTo(fb);
            return string.Compare(ta, tb, Tema.Cultura, CompareOptions.IgnoreCase);
        }

        private static bool LeerNumero(object valor, string texto, out decimal numero)
        {
            if (valor is int || valor is long || valor is decimal || valor is double || valor is float)
            {
                numero = Convert.ToDecimal(valor);
                return true;
            }
            string limpio = texto.Replace("$", "").Replace("%", "").Replace(" ", "").Replace(" ", "");
            return decimal.TryParse(limpio, NumberStyles.Number, Tema.Cultura, out numero);
        }

        private static bool LeerFecha(object valor, string texto, out DateTime fecha)
        {
            if (valor is DateTime)
            {
                fecha = (DateTime)valor;
                return true;
            }
            return DateTime.TryParseExact(texto, FormatosFecha, Tema.Cultura, DateTimeStyles.None, out fecha);
        }
    }
}
