using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Alta y modificación de cliente; en la modificación muestra el estado de su cuenta corriente y los cobros.</summary>
    public partial class PantallaCliente : DialogoBase
    {
        private readonly ControladorCliente controlador = new ControladorCliente();

        public Cliente Cliente { get; private set; }

        public PantallaCliente(int idCliente)
        {
            InitializeComponent();
            Cliente = idCliente == 0 ? controlador.Nuevo() : controlador.Obtener(idCliente);

            txtCodigo.Text = Cliente.Codigo ?? "";
            txtCuit.Text = Cliente.Cuit ?? "";
            txtNombre.Text = Cliente.Nombre ?? "";
            txtTelefono.Text = Cliente.Telefono ?? "";
            txtEmail.Text = Cliente.Email ?? "";
            txtDireccion.Text = Cliente.Direccion ?? "";
            chkActivo.Checked = Cliente.Estado;
            cboCondicion.Items.AddRange(Fiscal.CondicionesIva);
            cboCondicion.SelectedItem = Fiscal.CondicionValida(Cliente.CondicionIva) ? Cliente.CondicionIva : Fiscal.ConsumidorFinal;
            nudDescuento.Maximum = Cliente.DescuentoMaximo;                                    // RN22
            nudDescuento.Value = Math.Max(0, Math.Min(nudDescuento.Maximum, Cliente.PorcentajeDescuento));

            if (idCliente != 0)
            {
                Text = Titulo = "Editar cliente";
                MostrarCuentaCorriente();
            }
            else
            {
                // En el alta no hay cuenta corriente para mostrar: el diálogo queda más bajo
                cuenta.Visible = false;
                sepCuenta.Visible = false;
                ClientSize = new Size(ClientSize.Width, Tema.E(512));
            }

            txtCuit.TextoCambiado += (s, e) => ValidarCuitEnVivo();
            Accesos.ConfigurarAbm(this, idCliente == 0, CatalogoPermisos.ClientesModificar, CatalogoPermisos.ClientesDesactivar, chkActivo, btnGuardar, "Datos del cliente");
            btnGuardar.Click += (s, e) => Guardar();
            if (idCliente == 0) Shown += (s, e) => txtNombre.Caja.Focus();
        }

        private void MostrarCuentaCorriente()
        {
            CuentaCorrienteCliente cc = Cliente.CuentaCorriente;
            lblResumen.ForeColor = cc.SaldoActual > 0 ? Tema.Rojo : Tema.VerdeOscuro;
            lblResumen.Text = "Saldo actual " + Tema.Moneda(cc.SaldoActual) + "   ·   Débitos " + Tema.Moneda(cc.Debitos) + "   ·   Créditos " + Tema.Moneda(cc.Creditos);
            Grillas.Preparar(grilla);
            foreach (Venta v in controlador.VentasPendientes(Cliente.IdCliente))
            {
                int i = grilla.Rows.Add(Tema.Fecha(v.Fecha), "Venta " + v.Numero + " (pendiente de pago)", Tema.Moneda(v.Total), Tema.Moneda(v.SaldoPendiente));
                grilla.Rows[i].Cells[colPendiente.Index].Style.ForeColor = Tema.Rojo;
            }
            foreach (PagoCliente p in controlador.Cobros(Cliente).Take(20))
            {
                int i = grilla.Rows.Add(Tema.Fecha(p.Fecha), "Cobro - " + p.FormaPago + (string.IsNullOrEmpty(p.Observaciones) ? "" : " - " + p.Observaciones), Tema.Moneda(p.Importe), "");
                grilla.Rows[i].Cells[colImporte.Index].Style.ForeColor = Tema.VerdeOscuro;
            }
        }

        private void ValidarCuitEnVivo()
        {
            string digitos = new string(txtCuit.Text.Where(char.IsDigit).ToArray());
            bool incompleto = digitos.Length < 11;
            bool valido = Proveedor.CuitValido(txtCuit.Text);
            txtCuit.Error = !incompleto && !valido;
            lblCuitError.Text = incompleto || valido ? "" : "El CUIT/CUIL no es válido (dígito verificador).";
        }

        private void Guardar()
        {
            try
            {
                Cliente.Codigo = txtCodigo.Text.Trim();
                Cliente.Nombre = txtNombre.Text.Trim();
                Cliente.Cuit = txtCuit.Text.Trim();
                Cliente.Telefono = txtTelefono.Text.Trim();
                Cliente.Email = txtEmail.Text.Trim();
                Cliente.Direccion = txtDireccion.Text.Trim();
                Cliente.Estado = chkActivo.Checked;
                Cliente.CondicionIva = Convert.ToString(cboCondicion.SelectedItem);
                Cliente.PorcentajeDescuento = nudDescuento.Value;
                controlador.Guardar(Cliente);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
