using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Detalle de una venta, con la opción de anularla.</summary>
    public partial class PantallaDetalleVenta : DialogoBase
    {
        private readonly ControladorVenta controlador = new ControladorVenta();
        private readonly Venta venta;

        public PantallaDetalleVenta(int idVenta)
        {
            InitializeComponent();
            venta = controlador.Obtener(idVenta);
            Text = "Venta " + venta.Numero;
            Subtitulo = venta.Cliente.Nombre + " · " + Tema.Fecha(venta.Fecha) + " · " + Tema.EtiquetaEstado(venta.Estado);

            lblForma.Text = venta.FormaPago;
            lblTotal.Text = Tema.Moneda(venta.Total);
            lblPagado.Text = Tema.Moneda(venta.ImportePagado);
            lblPendiente.Text = Tema.Moneda(venta.SaldoPendiente);
            lblPendiente.ForeColor = venta.SaldoPendiente > 0 ? Tema.Rojo : Tema.Texto;
            lblVendedor.Text = "Vendedor: " + venta.Usuario.NombreCompleto;
            lblFiscal.Text = string.IsNullOrEmpty(venta.TipoFactura) ? "" :
                "Factura " + venta.TipoFactura + " · Cliente " + venta.Cliente.CondicionIva + "  ·  " + Tema.DescribirImpuestos(venta, "  ·  ");
            if (venta.PorcentajeDescuento > 0)                                                    // RN22
                lblFiscal.Text = "Descuento " + venta.PorcentajeDescuento.ToString("0.##", Tema.Cultura) + " % (-"
                    + Tema.Moneda(venta.ImporteDescuento) + " sobre " + Tema.Moneda(venta.TotalSinDescuento) + ")"
                    + (lblFiscal.Text == "" ? "" : "  ·  " + lblFiscal.Text);

            Grillas.Preparar(grilla);
            foreach (DetalleVenta d in venta.Detalles)
                grilla.Rows.Add(d.Producto.Codigo, d.Producto.Nombre, d.Cantidad, Tema.Moneda(d.PrecioUnitario), Tema.Moneda(d.Subtotal));

            btnAnular.Visible = venta.Estado != Venta.Anulada && Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.VentasAnular);
            btnAnular.Click += (s, e) => Anular();
        }

        private void Anular()
        {
            try
            {
                string motivo = Mensajes.PedirTexto(this, "Anular venta " + venta.Numero,
                    "Se devolverá el stock y se quitará el saldo pendiente de la cuenta corriente.", "Motivo de la anulación");
                if (motivo == null) return;
                controlador.Anular(venta.IdVenta, motivo);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
