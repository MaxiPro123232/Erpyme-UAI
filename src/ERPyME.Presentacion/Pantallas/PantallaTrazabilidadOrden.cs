using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>
    /// Reporte A1 – Trazabilidad de una orden de compra (Anexo F.7): quién creó, modificó, aprobó o recibió la orden y
    /// cuáles eran los valores anteriores. Los datos los registran los triggers de auditoría y se obtienen con el
    /// procedimiento sp_reporte_trazabilidad_orden.
    /// </summary>
    public class PantallaTrazabilidadOrden : DialogoBase
    {
        public PantallaTrazabilidadOrden(string numero)
        {
            Text = Titulo = "Historial de cambios de " + numero;
            Subtitulo = "Cada cambio de la orden y de sus renglones, con el valor anterior y el nuevo";
            ClientSize = new Size(Tema.E(1000), Tema.E(600));
            MinimumSize = new Size(Tema.E(700), Tema.E(400));
            FormBorderStyle = FormBorderStyle.Sizable;

            Grilla grilla = new Grilla { Dock = DockStyle.Fill };
            Contenido.Controls.Add(grilla);
            BotonModerno cerrar = new BotonModerno
            {
                Text = "Cerrar", Estilo = EstiloBoton.Fantasma, Size = new Size(Tema.E(110), Tema.E(36)),
                DialogResult = DialogResult.Cancel
            };
            Botonera.Controls.Add(cerrar);
            CancelButton = cerrar;

            DataTable tabla = new ControladorReporte().TrazabilidadOrden(numero);
            float[] pesos = { 14, 10, 12, 22, 16, 13, 13 };
            for (int i = 0; i < tabla.Columns.Count; i++)
                Grillas.Columna(grilla, tabla.Columns[i].ColumnName, tabla.Columns[i].ColumnName, i < pesos.Length ? pesos[i] : 12);
            foreach (DataRow f in tabla.Rows)
            {
                object[] valores = new object[tabla.Columns.Count];
                for (int i = 0; i < valores.Length; i++)
                    valores[i] = f[i] is DateTime ? ((DateTime)f[i]).ToString("dd/MM/yyyy HH:mm", Tema.Cultura) : f[i];
                grilla.Rows.Add(valores);
            }
            if (tabla.Rows.Count == 0)
                Subtitulo = "No hay cambios registrados para esta orden (la auditoría por triggers registra desde su instalación)";
        }
    }
}
