using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Registrar venta: cliente, productos con control de stock en vivo (RN01), forma de pago y entrega.</summary>
    public partial class PantallaNuevaVenta : DialogoBase
    {
        private readonly ControladorVenta controlador = new ControladorVenta();
        private readonly string condicionEmpresa;

        public Venta Venta { get; private set; }

        public PantallaNuevaVenta()
        {
            InitializeComponent();
            foreach (Cliente c in controlador.Clientes()) cboCliente.Items.Add(c);
            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpFecha.Value = DateTime.Today;
            cboForma.Items.AddRange(Venta.FormasPago);
            cboForma.SelectedIndex = 0;
            Grillas.FiltrarDecimalCaja(txtEntrega.Caja);
            foreach (Producto p in controlador.Productos(null).OrderBy(p => p.Nombre)) cboProducto.Items.Add(p);
            Grillas.Preparar(grilla);
            Grillas.SoloNumeros(grilla, false, colCantidad.Name);
            Grillas.SoloNumeros(grilla, true, colPrecio.Name);
            condicionEmpresa = controlador.CondicionIvaEmpresa();

            // Al escribir en los combos se completa por código (el texto empieza con el código); con "Buscar" se busca por nombre
            foreach (ComboBox combo in new[] { cboCliente, cboProducto })
            {
                combo.AutoCompleteSource = AutoCompleteSource.ListItems;
                combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            btnBuscarCliente.Click += (s, e) => BuscarCliente();
            btnBuscarProducto.Click += (s, e) => BuscarProducto();
            cboCliente.SelectedIndexChanged += (s, e) => Recalcular();

            grilla.CellEndEdit += (s, e) => Recalcular();
            cboForma.SelectedIndexChanged += (s, e) => ActualizarEntrega();
            txtEntrega.TextoCambiado += (s, e) => Recalcular();
            btnAgregar.Click += (s, e) => AgregarProducto();
            btnQuitar.Click += (s, e) => { if (grilla.CurrentRow != null) { grilla.Rows.Remove(grilla.CurrentRow); Recalcular(); } };
            btnConfirmar.Click += (s, e) => Confirmar();
            Shown += (s, e) => cboCliente.Focus();
            ActualizarEntrega();
        }

        private void ActualizarEntrega()
        {
            bool aCuenta = Convert.ToString(cboForma.SelectedItem) == Venta.FormaCuentaCorriente;
            txtEntrega.Enabled = aCuenta;
            lblEntrega.Enabled = aCuenta;
            if (!aCuenta) txtEntrega.Text = "";
            Recalcular();
        }

        /// <summary>Buscador de clientes por código, nombre o CUIT (para cuando son muchos).</summary>
        private void BuscarCliente()
        {
            Cliente c = DialogoBuscar.Elegir(this, "Buscar cliente",
                new[] { "Código", "Nombre o razón social", "CUIT", "Condición IVA", "Descuento" },
                cboCliente.Items.Cast<Cliente>(),
                x => new[] { x.Codigo, x.Nombre, x.Cuit, x.CondicionIva,
                             x.PorcentajeDescuento > 0 ? x.PorcentajeDescuento.ToString("0.##", Tema.Cultura) + " %" : "" },
                x => x.Codigo + " " + x.Nombre + " " + x.Cuit);
            if (c != null) cboCliente.SelectedItem = c;
        }

        /// <summary>Buscador de productos por código, nombre, descripción o rubro; el elegido se agrega a la venta.</summary>
        private void BuscarProducto()
        {
            Producto p = DialogoBuscar.Elegir(this, "Buscar producto",
                new[] { "Código", "Producto", "Rubro", "Stock", "Precio" },
                cboProducto.Items.Cast<Producto>(),
                x => new[] { x.Codigo, x.Nombre, x.Rubro.Nombre, x.StockActual.ToString(), Tema.Moneda(x.Precio) },
                x => x.Codigo + " " + x.Nombre + " " + x.Descripcion + " " + x.Rubro.Nombre);
            if (p == null) return;
            cboProducto.SelectedItem = p;
            AgregarProducto();
        }

        private void AgregarProducto()
        {
            Producto p = cboProducto.SelectedItem as Producto;
            if (p == null) { Notificador.Mostrar(this, "Seleccioná un producto de la lista.", TipoNotificacion.Advertencia); return; }
            foreach (DataGridViewRow r in grilla.Rows)
                if (((Producto)r.Tag).IdProducto == p.IdProducto)
                {
                    grilla.CurrentCell = r.Cells[colCantidad.Index];
                    grilla.BeginEdit(true);
                    Notificador.Mostrar(this, "El producto ya está en la venta; podés cambiar la cantidad.", TipoNotificacion.Informacion);
                    return;
                }
            if (p.StockActual <= 0) Notificador.Mostrar(this, p.Nombre + " no tiene stock disponible.", TipoNotificacion.Advertencia);
            int i = grilla.Rows.Add(p.Codigo, p.Nombre, p.StockActual, 1, p.Precio.ToString("N2", Tema.Cultura), "");
            grilla.Rows[i].Tag = p;
            grilla.CurrentCell = grilla.Rows[i].Cells[colCantidad.Index];
            grilla.BeginEdit(true);
            Recalcular();
        }

        /// <summary>Arma los ítems a partir de la grilla, marcando los que superan el stock disponible (RN01).</summary>
        private List<DetalleVenta> LeerDetalles(out bool sinStock)
        {
            List<DetalleVenta> detalles = new List<DetalleVenta>();
            sinStock = false;
            Cliente cliente = cboCliente.SelectedItem as Cliente;
            decimal descuento = cliente == null ? 0 : cliente.PorcentajeDescuento;                 // RN22
            foreach (DataGridViewRow r in grilla.Rows)
            {
                Producto p = (Producto)r.Tag;
                int cantidad;
                decimal precio;
                int.TryParse(Convert.ToString(r.Cells[colCantidad.Index].Value), out cantidad);
                Tema.LeerDecimal(Convert.ToString(r.Cells[colPrecio.Index].Value), out precio);
                DetalleVenta d = new DetalleVenta { Producto = p, Cantidad = cantidad, PrecioUnitario = precio, AlicuotaIva = p.AlicuotaIva, PorcentajeDescuento = descuento };
                r.Cells[colSubtotal.Index].Value = Tema.Moneda(d.CalcularSubtotal());
                bool excede = cantidad > p.StockActual;
                r.Cells[colCantidad.Index].Style.ForeColor = excede || cantidad <= 0 ? Tema.Rojo : Tema.Texto;
                r.Cells[colStock.Index].Style.ForeColor = excede ? Tema.Rojo : Tema.TextoSuave;
                sinStock |= excede;
                detalles.Add(d);
            }
            return detalles;
        }

        private void Recalcular()
        {
            bool sinStock;
            Cliente cliente = cboCliente.SelectedItem as Cliente;
            Venta borrador = new Venta { Cliente = cliente, Detalles = LeerDetalles(out sinStock) };
            borrador.AplicarDescuentoDelCliente();                                                // RN22
            borrador.CalcularImpuestos(condicionEmpresa);
            decimal total = borrador.Total;
            lblTotal.Text = "Total: " + Tema.Moneda(total);
            lblComprobante.Text = "Factura " + borrador.TipoFactura + " · "
                + (cliente == null ? "elegí el cliente" : "cliente " + cliente.CondicionIva) + " · empresa " + condicionEmpresa
                + (borrador.PorcentajeDescuento > 0
                    ? " · descuento " + borrador.PorcentajeDescuento.ToString("0.##", Tema.Cultura) + " % (-" + Tema.Moneda(borrador.ImporteDescuento) + ")"
                    : "");
            lblImpuestos.Text = borrador.Detalles.Count == 0 ? "" : Tema.DescribirImpuestos(borrador, "\n");
            decimal entrega;
            Tema.LeerDecimal(txtEntrega.Text, out entrega);
            bool aCuenta = Convert.ToString(cboForma.SelectedItem) == Venta.FormaCuentaCorriente;
            txtEntrega.Error = aCuenta && entrega > total;
            if (sinStock) { lblAviso.ForeColor = Tema.Rojo; lblAviso.Text = "Hay productos sin stock suficiente (RN01)."; }
            else if (aCuenta && total > 0) { lblAviso.ForeColor = Tema.Naranja; lblAviso.Text = "Quedan " + Tema.Moneda(Math.Max(0, total - entrega)) + " en la cuenta corriente del cliente."; }
            else lblAviso.Text = "";
        }

        private void Confirmar()
        {
            try
            {
                grilla.EndEdit();
                bool sinStock;
                Venta v = new Venta
                {
                    Cliente = cboCliente.SelectedItem as Cliente,
                    Fecha = dtpFecha.Value.Date,
                    FormaPago = Convert.ToString(cboForma.SelectedItem),
                    Detalles = LeerDetalles(out sinStock)
                };
                if (sinStock) throw new ReglaNegocioException("Hay productos sin stock suficiente (RN01).");
                v.AplicarDescuentoDelCliente();                                                   // RN22
                decimal entrega;
                Tema.LeerDecimal(txtEntrega.Text, out entrega);
                if (!Mensajes.Confirmar(this, "¿Confirmás la venta a " + (v.Cliente == null ? "" : v.Cliente.Nombre) + " por "
                    + Tema.Moneda(v.CalcularTotal()) + "?", "Confirmar venta")) return;
                Venta = controlador.Registrar(v, entrega);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
