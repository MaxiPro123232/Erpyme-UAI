using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Caso de uso core CU19 - Registrar recepción de mercadería (prototipo 33).</summary>
    public partial class PantallaRecepcion : VistaBase
    {
        private readonly ControladorRecepcion controlador = new ControladorRecepcion();
        private readonly int idOrdenInicial;
        private OrdenCompra ordenActual;

        public PantallaRecepcion() : this(0) { }

        public PantallaRecepcion(int idOrdenInicial)
        {
            InitializeComponent();
            this.idOrdenInicial = idOrdenInicial;
            Titulo = "Recepción de mercadería";
            Subtitulo = "Ingreso de la mercadería contra la orden de compra · actualiza stock y cuenta corriente";

            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpFecha.Value = DateTime.Today;
            cboTipo.SelectedIndex = 0;
            cboOrden.Format += (s, e) =>
            {
                OrdenCompra o = e.ListItem as OrdenCompra;
                if (o != null) e.Value = o.Numero + "  ·  " + o.Proveedor.Nombre + "  ·  " + Tema.EtiquetaEstado(o.Estado.ObtenerNombre());
            };
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colLinea.Name);
            Grillas.SoloNumeros(grilla, false, colRecibe.Name);

            grilla.CellEndEdit += (s, e) => Recalcular();
            cboOrden.SelectedIndexChanged += (s, e) => SeleccionarOrden();
            cboTipo.SelectedIndexChanged += (s, e) => { txtComprobante.Enabled = cboTipo.SelectedIndex < 3; Recalcular(); };
            txtRemito.TextoCambiado += (s, e) => { txtRemito.Error = false; };
            btnTodo.Click += (s, e) => { foreach (DataGridViewRow r in grilla.Rows) r.Cells[colRecibe.Index].Value = r.Cells[colPendiente.Index].Value; Recalcular(); };
            btnCero.Click += (s, e) => { foreach (DataGridViewRow r in grilla.Rows) r.Cells[colRecibe.Index].Value = 0; Recalcular(); };
            btnConfirmar.Click += (s, e) => Confirmar();
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                List<OrdenCompra> pendientes = controlador.ListarOrdenesPendientes();     // RN14
                cboOrden.Items.Clear();
                foreach (OrdenCompra o in pendientes) cboOrden.Items.Add(o);
                if (pendientes.Count == 0)
                {
                    ordenActual = null;
                    grilla.Rows.Clear();
                    lblInfo.Text = "No hay órdenes enviadas pendientes de recepción.";
                    Recalcular();
                    return;
                }
                OrdenCompra inicial = pendientes.FirstOrDefault(o => o.IdOrdenCompra == idOrdenInicial) ?? pendientes[0];
                cboOrden.SelectedItem = inicial;
            });
        }

        private void SeleccionarOrden()
        {
            ordenActual = cboOrden.SelectedItem as OrdenCompra;
            grilla.Rows.Clear();
            if (ordenActual == null) return;
            lblInfo.Text = "Proveedor: " + ordenActual.Proveedor.Nombre + "   ·   Emitida el " + Tema.Fecha(ordenActual.FechaEmision)
                + "   ·   Entrega esperada: " + Tema.Fecha(ordenActual.FechaEntregaEsperada)
                + "   ·   Total de la orden: " + Tema.Moneda(ordenActual.Total);
            foreach (DetalleOrdenCompra d in ordenActual.Detalles)
            {
                int i = grilla.Rows.Add(d.Producto.Nombre, d.CantidadPedida, d.CantidadRecibida, d.ObtenerPendiente(),
                    d.ObtenerPendiente(), Tema.Moneda(d.PrecioUnitario), "", "");
                DataGridViewRow fila = grilla.Rows[i];
                fila.Tag = d;
                if (d.ObtenerPendiente() == 0)
                {
                    fila.Cells[colRecibe.Index].Value = 0;
                    fila.Cells[colRecibe.Index].ReadOnly = true;
                    fila.DefaultCellStyle.ForeColor = Tema.Gris;
                }
            }
            Recalcular();
        }

        /// <summary>Recalcula subtotales y total, y marca las líneas que superan lo pendiente (RN15).</summary>
        private void Recalcular()
        {
            decimal total = 0;
            int errores = 0, lineas = 0;
            foreach (DataGridViewRow r in grilla.Rows)
            {
                DetalleOrdenCompra d = (DetalleOrdenCompra)r.Tag;
                int cantidad;
                int.TryParse(Convert.ToString(r.Cells[colRecibe.Index].Value), out cantidad);
                DataGridViewCell celda = r.Cells[colRecibe.Index];
                DataGridViewCell linea = r.Cells[colLinea.Index];
                string estadoLinea;
                if (cantidad > d.ObtenerPendiente())
                {
                    errores++;
                    celda.Style.BackColor = Tema.Aclarar(Tema.Rojo, 0.82f);
                    celda.ErrorText = "No puede superar lo pendiente (" + d.ObtenerPendiente() + ")";
                    estadoLinea = "Excede";
                    linea.Tag = "RECHAZADA";
                }
                else
                {
                    celda.Style.BackColor = d.ObtenerPendiente() == 0 ? Color.White : Color.FromArgb(239, 246, 255);
                    celda.ErrorText = "";
                    if (d.ObtenerPendiente() == 0) { estadoLinea = "Completa"; linea.Tag = "RECIBIDA"; }
                    else if (cantidad == 0) { estadoLinea = "Sin recibir"; linea.Tag = "SIN"; }
                    else if (cantidad == d.ObtenerPendiente()) { estadoLinea = "Completa"; linea.Tag = "RECIBIDA"; }
                    else { estadoLinea = "Parcial"; linea.Tag = "RECIBIDA_PARCIAL"; }
                    if (cantidad > 0) lineas++;
                }
                decimal subtotal = Math.Max(0, cantidad) * d.PrecioUnitario;
                r.Cells[colSubtotal.Index].Value = Tema.Moneda(subtotal);
                linea.Value = estadoLinea;
                if (cantidad <= d.ObtenerPendiente()) total += subtotal;
            }
            lblTotal.Text = "Total recibido: " + Tema.Moneda(total);
            bool sinComprobante = cboTipo.SelectedIndex == 3;
            if (ordenActual == null)
                MostrarAviso("Seleccioná una orden enviada para registrar su recepción.", Tema.Gris);
            else if (errores > 0)
                MostrarAviso(errores + " línea(s) superan la cantidad pendiente. Corregilas para poder confirmar (RN15).", Tema.Rojo);
            else if (lineas == 0)
                MostrarAviso("Indicá al menos un producto recibido.", Tema.Gris);
            else
                MostrarAviso(lineas + " producto(s) a ingresar al stock"
                    + (sinComprobante ? " · Sin comprobante: la deuda se registrará cuando llegue la factura." : " · Se cargará " + Tema.Moneda(total) + " en la cuenta corriente del proveedor."),
                    sinComprobante ? Tema.Naranja : Tema.Verde);
            btnConfirmar.Enabled = ordenActual != null && errores == 0 && lineas > 0;
        }

        private void MostrarAviso(string texto, Color color)
        {
            aviso.BackColor = Tema.Aclarar(color, 0.86f);
            lblAviso.ForeColor = Tema.Oscurecer(color, 0.25f);
            lblAviso.Text = texto;
        }

        private void Confirmar()
        {
            grilla.EndEdit();
            Recalcular();
            if (ordenActual == null || !btnConfirmar.Enabled) return;
            if (string.IsNullOrWhiteSpace(txtRemito.Text))
            {
                txtRemito.Error = true;
                Notificar("El número de remito es obligatorio.", TipoNotificacion.Advertencia);
                txtRemito.Caja.Focus();
                return;
            }
            bool sinComprobante = cboTipo.SelectedIndex == 3;
            if (!sinComprobante && string.IsNullOrWhiteSpace(txtComprobante.Text)
                && !Mensajes.Confirmar(FindForm(), "No ingresaste el número de comprobante. La deuda con el proveedor quedará pendiente hasta cargarlo.\n\n¿Registrar igual la recepción?"))
                return;

            List<ItemRecepcion> items = new List<ItemRecepcion>();
            Dictionary<int, int> stockAntes = new Dictionary<int, int>();
            foreach (DataGridViewRow r in grilla.Rows)
            {
                DetalleOrdenCompra d = (DetalleOrdenCompra)r.Tag;
                int cantidad;
                int.TryParse(Convert.ToString(r.Cells[colRecibe.Index].Value), out cantidad);
                items.Add(new ItemRecepcion(d.IdDetalle, cantidad));
                stockAntes[d.Producto.IdProducto] = d.Producto.StockActual;
            }
            Ejecutar(() =>
            {
                Recepcion rec = controlador.RegistrarRecepcion(ordenActual.IdOrdenCompra, txtRemito.Text,
                    sinComprobante ? null : Convert.ToString(cboTipo.SelectedItem),
                    sinComprobante ? null : txtComprobante.Text, dtpFecha.Value.Date, items, txtObservaciones.Text);
                using (PantallaRecepcionRegistrada d = new PantallaRecepcionRegistrada(rec, stockAntes))
                    d.ShowDialog(FindForm());
                txtRemito.Text = "";
                txtComprobante.Text = "";
                txtObservaciones.Text = "";
                Cargar();
            });
        }
    }
}
