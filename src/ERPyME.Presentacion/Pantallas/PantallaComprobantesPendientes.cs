using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Recepciones registradas sin factura: al cargar el comprobante se debita la deuda con el proveedor (RN18).</summary>
    public partial class PantallaComprobantesPendientes : DialogoBase
    {
        private readonly ControladorRecepcion controlador = new ControladorRecepcion();

        public int Cargados { get; private set; }

        public PantallaComprobantesPendientes()
        {
            InitializeComponent();
            cboTipo.SelectedIndex = 0;
            Grillas.Preparar(grilla);

            btnCerrar.Click += (s, e) => DialogResult = Cargados > 0 ? DialogResult.OK : DialogResult.Cancel;
            btnCargar.Click += (s, e) => Cargar();
            Load += (s, e) => Listar();
        }

        private void Listar()
        {
            grilla.Rows.Clear();
            foreach (Recepcion r in controlador.ListarSinComprobante())
            {
                int i = grilla.Rows.Add(r.Numero, Tema.Fecha(r.Fecha), r.OrdenCompra.Proveedor.Nombre, r.OrdenCompra.Numero, r.NumeroRemito, Tema.Moneda(r.Importe));
                grilla.Rows[i].Tag = r;
            }
            if (grilla.Rows.Count == 0) Subtitulo = "No hay recepciones pendientes de comprobante.";
        }

        private void Cargar()
        {
            try
            {
                Recepcion r = grilla.CurrentRow == null ? null : grilla.CurrentRow.Tag as Recepcion;
                if (r == null) throw new ReglaNegocioException("Seleccioná una recepción de la lista.");
                if (!Mensajes.Confirmar(this, "Se debitarán " + Tema.Moneda(r.Importe) + " en la cuenta de " + r.OrdenCompra.Proveedor.Nombre + ". ¿Continuar?")) return;
                controlador.CargarComprobante(r, Convert.ToString(cboTipo.SelectedItem), txtNumero.Text);
                Cargados++;
                txtNumero.Text = "";
                Notificador.Mostrar(this, "Comprobante cargado en " + r.Numero);
                Listar();
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
