using System;
using System.Linq;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Datos de la empresa: identifican al emisor de las facturas (condición frente al IVA) y encabezan los listados.</summary>
    public partial class PantallaEmpresa : VistaBase
    {
        private readonly ControladorEmpresa controlador = new ControladorEmpresa();

        public PantallaEmpresa()
        {
            InitializeComponent();
            Titulo = "Datos de la empresa";
            Subtitulo = "Emisor de las facturas y encabezado de los listados impresos";
            cboCondicion.Items.AddRange(new object[] { Fiscal.ResponsableInscripto, Fiscal.Monotributo, Fiscal.Exento });

            cboCondicion.SelectedIndexChanged += (s, e) => MostrarFacturacion();
            txtCuit.TextoCambiado += (s, e) => ValidarCuitEnVivo();
            if (!Accesos.Puede(CatalogoPermisos.EmpresaModificar))
            {
                Accesos.SoloLectura(this);
                btnGuardar.Visible = false;
                Subtitulo = "Solo consulta: no tenés permiso para modificar los datos de la empresa";
            }
            btnGuardar.Click += (s, e) => Ejecutar(() =>
            {
                controlador.Guardar(LeerFormulario());
                Notificar("Datos de la empresa guardados");
            });
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                Empresa e = controlador.Obtener();
                txtRazon.Text = e.RazonSocial ?? "";
                txtCuit.Text = e.Cuit ?? "";
                cboCondicion.SelectedItem = cboCondicion.Items.Contains(e.CondicionIva) ? e.CondicionIva : Fiscal.ResponsableInscripto;
                txtIibb.Text = e.IngresosBrutos ?? "";
                dtpInicio.MaxDate = DateTime.Today;
                dtpInicio.Value = e.InicioActividades ?? DateTime.Today;
                dtpInicio.Checked = e.InicioActividades.HasValue;
                txtDomicilio.Text = e.Domicilio ?? "";
                txtTelefono.Text = e.Telefono ?? "";
                txtEmail.Text = e.Email ?? "";
                nudPuntoVenta.Value = Math.Max(nudPuntoVenta.Minimum, Math.Min(nudPuntoVenta.Maximum, e.PuntoVenta));
                MostrarFacturacion();
                if (!e.EstaConfigurada) Notificar("Completá los datos de la empresa", TipoNotificacion.Informacion);
            });
        }

        private Empresa LeerFormulario()
        {
            return new Empresa
            {
                RazonSocial = txtRazon.Text,
                Cuit = txtCuit.Text,
                CondicionIva = Convert.ToString(cboCondicion.SelectedItem),
                IngresosBrutos = txtIibb.Text,
                InicioActividades = dtpInicio.Checked ? dtpInicio.Value.Date : (DateTime?)null,
                Domicilio = txtDomicilio.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                PuntoVenta = (int)nudPuntoVenta.Value
            };
        }

        /// <summary>Explica qué comprobantes emite la empresa con la condición elegida (ver Dominio/Fiscal.cs).</summary>
        private void MostrarFacturacion()
        {
            string condicion = Convert.ToString(cboCondicion.SelectedItem);
            if (condicion == Fiscal.ResponsableInscripto)
                lblFiscal.Text = "Como Responsable Inscripto emitís:\n\n"
                    + "•  Factura A a Responsables Inscriptos y Monotributistas: se discrimina el neto gravado y el IVA de cada alícuota.\n\n"
                    + "•  Factura B a Consumidores Finales y Exentos: el precio incluye el IVA y se informa el IVA contenido (Ley 27.743).\n\n"
                    + "El comprobante se elige solo en cada venta según la condición del cliente. Los precios de venta son finales "
                    + "(IVA incluido) y la alícuota de cada producto se define en Productos.";
            else
                lblFiscal.Text = "Como " + condicion + " emitís Factura C a todos los clientes, sin IVA discriminado.\n\n"
                    + "Los precios de venta son finales y la condición del cliente no cambia el comprobante.";
        }

        private void ValidarCuitEnVivo()
        {
            int digitos = txtCuit.Text.Count(char.IsDigit);
            bool valido = Proveedor.CuitValido(txtCuit.Text);
            txtCuit.Error = digitos >= 11 && !valido;
            lblCuitError.Text = digitos >= 11 && !valido ? "El CUIT no es válido (dígito verificador)." : "";
        }
    }
}
