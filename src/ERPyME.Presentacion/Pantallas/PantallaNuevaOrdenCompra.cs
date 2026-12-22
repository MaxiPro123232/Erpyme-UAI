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
    /// <summary>CU17 - Generar orden de compra con cálculo de totales en vivo (prototipo 31).</summary>
    public partial class PantallaNuevaOrdenCompra : DialogoBase
    {
        private readonly ControladorOrdenCompra controlador = new ControladorOrdenCompra();
        private readonly decimal montoLimite;

        private readonly OrdenCompra existente;

        public OrdenCompra OrdenRegistrada { get; private set; }

        public PantallaNuevaOrdenCompra() : this(null) { }

        /// <summary>Con una orden en borrador, la pantalla sirve para modificar sus datos e ítems.</summary>
        public PantallaNuevaOrdenCompra(OrdenCompra existente)
        {
            InitializeComponent();
            this.existente = existente;
            if (existente != null) Text = Titulo = "Editar orden " + existente.Numero;
            montoLimite = controlador.ObtenerMontoLimite();

            lblFecha.Text = Tema.Fecha(DateTime.Today);
            dtpEntrega.MinDate = DateTime.Today;
            dtpEntrega.Value = DateTime.Today.AddDays(7);
            foreach (Proveedor p in controlador.ProveedoresActivos()) cboProveedor.Items.Add(p);
            Grillas.Preparar(grilla);
            Grillas.SoloNumeros(grilla, false, colCantidad.Name);   // lo único que se carga en la orden; el resto viene del catálogo del proveedor

            grilla.CellEndEdit += (s, e) => Recalcular();
            cboProveedor.SelectedIndexChanged += (s, e) => CargarProductos();
            btnBuscarProveedor.Click += (s, e) => BuscarProveedor();
            // el combo queda centrado en altura con el botón Buscar, con un espacio entre los dos
            cboProveedor.Dock = DockStyle.None;
            cajaProveedor.Resize += (s, e) => UbicarComboProveedor();
            UbicarComboProveedor();
            btnSugerir.Click += (s, e) => SugerirReposicion();
            btnLimpiar.Click += (s, e) => { foreach (DataGridViewRow r in grilla.Rows) r.Cells[colCantidad.Index].Value = 0; Recalcular(); };
            btnConfirmar.Click += (s, e) => Registrar(true);
            btnBorrador.Click += (s, e) => Registrar(false);
            if (existente != null) CargarExistente();
            Recalcular();
        }

        private void CargarExistente()
        {
            foreach (Proveedor p in cboProveedor.Items)
                if (p.IdProveedor == existente.Proveedor.IdProveedor) { cboProveedor.SelectedItem = p; break; }
            int preciosActualizados = 0;
            foreach (DataGridViewRow r in grilla.Rows)
            {
                ProductoProveedor pp = (ProductoProveedor)r.Tag;
                DetalleOrdenCompra d = existente.Detalles.FirstOrDefault(x => x.Producto.IdProducto == pp.Producto.IdProducto);
                if (d == null) continue;
                r.Cells[colCantidad.Index].Value = d.CantidadPedida;
                if (d.PrecioUnitario != pp.PrecioCosto) preciosActualizados++;   // el borrador toma el precio vigente del proveedor
            }
            if (preciosActualizados > 0)
                Notificador.Mostrar(this, preciosActualizados + " precios cambiaron desde que se guardó el borrador: se usa la lista vigente del proveedor.",
                    TipoNotificacion.Informacion);
            if (existente.FechaEntregaEsperada.HasValue && existente.FechaEntregaEsperada.Value >= dtpEntrega.MinDate)
                dtpEntrega.Value = existente.FechaEntregaEsperada.Value;
            txtObservaciones.Text = existente.Observaciones ?? "";
        }

        /// <summary>Buscador de proveedores activos por código, razón social o CUIT (para cuando son muchos).</summary>
        private void BuscarProveedor()
        {
            Proveedor p = DialogoBuscar.Elegir(this, "Buscar proveedor",
                new[] { "Código", "Razón social", "CUIT", "Condición de pago", "Teléfono" },
                cboProveedor.Items.Cast<Proveedor>(),
                x => new[] { x.Codigo, x.Nombre, x.Cuit, x.CondicionPago, x.Telefono },
                x => x.Codigo + " " + x.Nombre + " " + x.Cuit + " " + (x.Cuit ?? "").Replace("-", "") + " " + x.Email);
            if (p != null) cboProveedor.SelectedItem = p;
        }

        private void UbicarComboProveedor()
        {
            Rectangle area = cajaProveedor.DisplayRectangle;
            int ancho = Math.Max(60, area.Width - btnBuscarProveedor.Width - Tema.E(8));
            cboProveedor.SetBounds(area.Left, area.Top + (area.Height - cboProveedor.Height) / 2, ancho, cboProveedor.Height);
        }

        private static decimal PrecioDeLista(DataGridViewRow r)
        {
            return ((ProductoProveedor)r.Tag).PrecioCosto;
        }

        private void CargarProductos()
        {
            Proveedor p = cboProveedor.SelectedItem as Proveedor;
            grilla.Rows.Clear();
            if (p == null) return;
            lblCondicion.Text = string.IsNullOrEmpty(p.CondicionPago) ? "—" : p.CondicionPago;
            int plazoMaximo = 0;
            foreach (ProductoProveedor pp in controlador.ProductosDelProveedor(p.IdProveedor))
            {
                if (!pp.Producto.Estado) continue;                                           // RN11
                int i = grilla.Rows.Add(pp.Producto.Nombre, pp.CodigoProveedor,
                    pp.Producto.StockActual + " / " + pp.Producto.StockMinimo + (pp.Producto.EstaBajoMinimo() ? "   bajo mínimo" : ""),
                    pp.PlazoEntregaDias + " d", 0, pp.PrecioCosto.ToString("N2", Tema.Cultura), Tema.Moneda(0));
                grilla.Rows[i].Tag = pp;
                if (pp.Producto.EstaBajoMinimo()) grilla.Rows[i].Cells[colStock.Index].Style.ForeColor = Tema.Rojo;
                // la cantidad es la única celda editable: se distingue del resto (que es del catálogo del proveedor)
                DataGridViewCellStyle editable = grilla.Rows[i].Cells[colCantidad.Index].Style;
                editable.BackColor = Color.FromArgb(239, 246, 255);
                editable.ForeColor = Tema.Azul;
                grilla.Rows[i].Cells[colPrecio.Index].ToolTipText = "Precio de lista del proveedor. Se cambia desde Proveedores.";
                plazoMaximo = Math.Max(plazoMaximo, pp.PlazoEntregaDias);
            }
            dtpEntrega.Value = DateTime.Today.AddDays(Math.Max(1, plazoMaximo));
            if (grilla.Rows.Count == 0)
                Notificador.Mostrar(this, "El proveedor no tiene productos asociados. Asocialos desde Proveedores.", TipoNotificacion.Advertencia);
            Recalcular();
        }

        /// <summary>Propone pedir lo necesario para llegar al doble del stock mínimo en los productos bajo mínimo.</summary>
        private void SugerirReposicion()
        {
            int sugeridos = 0;
            foreach (DataGridViewRow r in grilla.Rows)
            {
                Producto p = ((ProductoProveedor)r.Tag).Producto;
                if (!p.EstaBajoMinimo()) continue;
                r.Cells[colCantidad.Index].Value = p.StockMinimo * 2 - p.StockActual;
                sugeridos++;
            }
            Recalcular();
            Notificador.Mostrar(this, sugeridos == 0 ? "Ningún producto está bajo el stock mínimo." : "Se sugirieron cantidades para " + sugeridos + " productos.",
                sugeridos == 0 ? TipoNotificacion.Informacion : TipoNotificacion.Exito);
        }

        private void Recalcular()
        {
            decimal total = 0;
            int items = 0;
            foreach (DataGridViewRow r in grilla.Rows)
            {
                int cantidad;
                int.TryParse(Convert.ToString(r.Cells[colCantidad.Index].Value), out cantidad);
                if (cantidad < 0) { cantidad = 0; r.Cells[colCantidad.Index].Value = 0; }
                decimal precio = PrecioDeLista(r);
                decimal subtotal = cantidad * precio;
                r.Cells[colSubtotal.Index].Value = Tema.Moneda(subtotal);
                r.Cells[colPrecio.Index].Value = precio.ToString("N2", Tema.Cultura);
                r.DefaultCellStyle.BackColor = cantidad > 0 ? Color.FromArgb(240, 253, 244) : Color.White;
                if (cantidad > 0) { total += subtotal; items++; }
            }
            lblTotal.Text = "Total: " + Tema.Moneda(total);
            if (items == 0)
            {
                aviso.BackColor = Tema.Encabezado; lblAviso.ForeColor = Tema.TextoSuave;
                lblAviso.Text = "Cargá cantidades para armar la orden. Monto límite de aprobación: " + Tema.Moneda(montoLimite) + ".";
            }
            else if (total > montoLimite)                                                       // RN13
            {
                aviso.BackColor = Tema.Aclarar(Tema.Naranja, 0.85f); lblAviso.ForeColor = Tema.Oscurecer(Tema.Naranja, 0.25f);
                lblAviso.Text = items + " productos · Supera el monto límite de " + Tema.Moneda(montoLimite) + ": quedará pendiente de aprobación de la gerencia.";
            }
            else
            {
                aviso.BackColor = Tema.Aclarar(Tema.Verde, 0.86f); lblAviso.ForeColor = Tema.VerdeOscuro;
                lblAviso.Text = items + " productos · No supera el monto límite de " + Tema.Moneda(montoLimite) + ": no requiere aprobación.";
            }
        }

        private void Registrar(bool confirmar)
        {
            try
            {
                grilla.EndEdit();
                Recalcular();
                Proveedor proveedor = cboProveedor.SelectedItem as Proveedor;
                if (proveedor == null) throw new ReglaNegocioException("Seleccioná el proveedor.");
                OrdenCompra oc = new OrdenCompra
                {
                    Proveedor = proveedor,
                    FechaEntregaEsperada = dtpEntrega.Value.Date,
                    Observaciones = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? null : txtObservaciones.Text.Trim()
                };
                foreach (DataGridViewRow r in grilla.Rows)
                {
                    int cantidad;
                    int.TryParse(Convert.ToString(r.Cells[colCantidad.Index].Value), out cantidad);
                    if (cantidad <= 0) continue;
                    oc.AgregarDetalle(new DetalleOrdenCompra { Producto = ((ProductoProveedor)r.Tag).Producto, CantidadPedida = cantidad, PrecioUnitario = PrecioDeLista(r) });
                }
                if (oc.Detalles.Count == 0) throw new ReglaNegocioException("La orden debe tener al menos un producto con cantidad.");
                if (existente == null) OrdenRegistrada = controlador.Registrar(oc, confirmar);
                else
                {
                    oc.IdOrdenCompra = existente.IdOrdenCompra;
                    OrdenRegistrada = controlador.Modificar(oc, confirmar);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
