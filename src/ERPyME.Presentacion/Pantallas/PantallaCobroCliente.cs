using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Registrar un cobro a un cliente; se imputa a sus ventas pendientes más antiguas.</summary>
    public partial class PantallaCobroCliente : DialogoBase
    {
        private readonly ControladorCliente controlador = new ControladorCliente();
        private readonly Cliente cliente;

        public PagoCliente Cobro { get; private set; }

        public PantallaCobroCliente(Cliente cliente)
        {
            InitializeComponent();
            this.cliente = cliente;
            decimal saldo = cliente.CuentaCorriente.SaldoActual;
            Subtitulo = cliente.Nombre;
            lblSaldo.Text = Tema.Moneda(saldo);

            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpFecha.Value = DateTime.Today;
            cboForma.SelectedIndex = 0;
            Grillas.FiltrarDecimalCaja(txtImporte.Caja);

            txtImporte.TextoCambiado += (s, e) => Recalcular();
            btnTotal.Click += (s, e) => txtImporte.Text = saldo.ToString("N2", Tema.Cultura);
            btnRegistrar.Click += (s, e) => Registrar();
            Shown += (s, e) => txtImporte.Caja.Focus();
            Recalcular();
        }

        private void Recalcular()
        {
            decimal importe;
            if (!Tema.LeerDecimal(txtImporte.Text, out importe) || importe <= 0)
            {
                lblResultado.ForeColor = Tema.TextoSuave;
                lblResultado.Text = "Ingresá el importe cobrado.";
                txtImporte.Error = false;
                return;
            }
            decimal resultante = cliente.CuentaCorriente.SaldoActual - importe;
            txtImporte.Error = resultante < 0;
            lblResultado.ForeColor = resultante < 0 ? Tema.Rojo : Tema.Azul;
            lblResultado.Text = resultante < 0
                ? "El importe supera el saldo del cliente en " + Tema.Moneda(-resultante) + "."
                : "Saldo luego del cobro: " + Tema.Moneda(resultante) + (resultante == 0 ? "  ·  cancela toda la deuda" : "");
        }

        private void Registrar()
        {
            try
            {
                decimal importe;
                if (!Tema.LeerDecimal(txtImporte.Text, out importe)) throw new ReglaNegocioException("El importe no es válido.");
                Cobro = controlador.RegistrarCobro(cliente.IdCliente, dtpFecha.Value.Date, importe, Convert.ToString(cboForma.SelectedItem), txtObservaciones.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
