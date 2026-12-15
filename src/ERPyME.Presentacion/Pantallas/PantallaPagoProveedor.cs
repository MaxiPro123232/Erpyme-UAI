using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>CU20 - Registrar pago a proveedor con saldo resultante en vivo (prototipo 36).</summary>
    public partial class PantallaPagoProveedor : DialogoBase
    {
        private readonly ControladorCuentaCorriente controlador = new ControladorCuentaCorriente();
        private readonly Proveedor proveedor;
        private readonly CuentaCorrienteProveedor cuenta;

        public PagoProveedor PagoRegistrado { get; private set; }

        public PantallaPagoProveedor(Proveedor proveedor, CuentaCorrienteProveedor cuenta)
        {
            InitializeComponent();
            this.proveedor = proveedor;
            this.cuenta = cuenta;
            Subtitulo = proveedor.Nombre;
            lblSaldo.Text = Tema.Moneda(cuenta.SaldoActual);

            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpFecha.Value = DateTime.Today;
            cboForma.SelectedIndex = 0;
            Grillas.FiltrarDecimalCaja(txtImporte.Caja);

            txtImporte.TextoCambiado += (s, e) => Recalcular();
            cboForma.SelectedIndexChanged += (s, e) => { txtReferencia.Enabled = cboForma.SelectedIndex != 2; Recalcular(); };
            btnTotal.Click += (s, e) => txtImporte.Text = cuenta.SaldoActual.ToString("N2", Tema.Cultura);
            btnRegistrar.Click += (s, e) => Registrar();
            Shown += (s, e) => txtImporte.Caja.Focus();
            Recalcular();
        }

        private void Recalcular()
        {
            decimal importe;
            bool valido = Tema.LeerDecimal(txtImporte.Text, out importe);
            if (!valido || importe <= 0)
            {
                lblResultado.ForeColor = Tema.TextoSuave;
                lblResultado.Text = "Ingresá el importe a pagar.";
                txtImporte.Error = false;
                return;
            }
            decimal resultante = cuenta.SaldoActual - importe;
            txtImporte.Error = resultante < 0;                                                // RN19
            lblResultado.ForeColor = resultante < 0 ? Tema.Rojo : Tema.Azul;
            lblResultado.Text = resultante < 0
                ? "El importe supera el saldo adeudado en " + Tema.Moneda(-resultante) + " (RN19)."
                : "Saldo luego del pago: " + Tema.Moneda(resultante) + (resultante == 0 ? "  ·  cancela toda la deuda" : "");
        }

        private void Registrar()
        {
            try
            {
                decimal importe;
                if (!Tema.LeerDecimal(txtImporte.Text, out importe)) throw new ReglaNegocioException("El importe no es válido.");
                PagoRegistrado = controlador.RegistrarPago(proveedor.IdProveedor, dtpFecha.Value.Date, importe,
                    Convert.ToString(cboForma.SelectedItem), txtReferencia.Text, txtObservaciones.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
