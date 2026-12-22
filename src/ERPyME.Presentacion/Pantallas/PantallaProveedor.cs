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
    /// <summary>CU12 - Alta y modificación de proveedor con sus productos (prototipos 13 y 29).</summary>
    public partial class PantallaProveedor : DialogoBase
    {
        private readonly ControladorProveedor controlador = new ControladorProveedor();

        public Proveedor Proveedor { get; private set; }

        public PantallaProveedor(int idProveedor)
        {
            InitializeComponent();
            Proveedor = idProveedor == 0 ? controlador.Nuevo() : controlador.Obtener(idProveedor);
            if (idProveedor != 0) Text = Titulo = "Editar proveedor";

            txtCodigo.Text = Proveedor.Codigo ?? "";
            txtCuit.Text = Proveedor.Cuit ?? "";
            txtNombre.Text = Proveedor.Nombre ?? "";
            txtTelefono.Text = Proveedor.Telefono ?? "";
            txtEmail.Text = Proveedor.Email ?? "";
            txtDireccion.Text = Proveedor.Direccion ?? "";
            Seleccionar(cboIva, Proveedor.CondicionIva);
            Seleccionar(cboPago, Proveedor.CondicionPago);
            chkActivo.Checked = Proveedor.Estado;

            foreach (Producto p in controlador.ProductosDisponibles()) cboProducto.Items.Add(p);
            Grillas.Preparar(grilla);
            Grillas.SoloNumeros(grilla, true, colCosto.Name);
            Grillas.SoloNumeros(grilla, false, colPlazo.Name);
            PrepararGrilla();
            foreach (ProductoProveedor pp in Proveedor.Productos) FormatearFila(AgregarFila(pp));

            grilla.CellEndEdit += (s, e) => FormatearFila(grilla.Rows[e.RowIndex]);
            grilla.RowsAdded += (s, e) => ActualizarResumen();
            grilla.RowsRemoved += (s, e) => ActualizarResumen();
            grilla.SelectionChanged += (s, e) => btnQuitar.Enabled = grilla.CurrentRow != null;
            txtCuit.TextoCambiado += (s, e) => ValidarCuitEnVivo();
            btnBuscarProducto.Click += (s, e) => BuscarProducto();
            btnAgregar.Click += (s, e) => AgregarProducto();
            btnQuitar.Click += (s, e) => QuitarProducto();
            ActualizarResumen();
            Accesos.ConfigurarAbm(this, idProveedor == 0, CatalogoPermisos.ProveedoresModificar, CatalogoPermisos.ProveedoresDesactivar, chkActivo, btnGuardar, "Datos del proveedor");
            btnGuardar.Click += (s, e) => Guardar();
            if (idProveedor == 0) Shown += (s, e) => txtNombre.Caja.Focus();
        }

        private static void Seleccionar(ComboBox combo, string valor)
        {
            combo.SelectedItem = combo.Items.Contains(valor ?? "") ? valor : combo.Items[0];
        }

        private void ValidarCuitEnVivo()
        {
            string digitos = new string(txtCuit.Text.Where(char.IsDigit).ToArray());
            bool incompleto = digitos.Length < 11;
            bool valido = Proveedor.CuitValido(txtCuit.Text);
            txtCuit.Error = !incompleto && !valido;
            lblCuitError.Text = incompleto ? "" : (valido ? "" : "El CUIT no es válido (dígito verificador).");
        }

        /// <summary>
        /// Estilo de la grilla de productos: las celdas que se editan (cód. proveedor, precio y plazo) se dibujan como un
        /// campo de texto, para distinguirlas de los datos del producto y de la fila seleccionada.
        /// </summary>
        private void PrepararGrilla()
        {
            grilla.RowTemplate.Height = Tema.E(40);
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colCodProv, colCosto, colPlazo })
            {
                c.DefaultCellStyle.Padding = new Padding(Tema.E(12), 0, Tema.E(12), 0);
                c.HeaderCell.Style.Padding = new Padding(Tema.E(8), 0, Tema.E(4), 0);
                c.ToolTipText = "Hacé clic para editar";
            }
            colCodigo.DefaultCellStyle.ForeColor = Tema.TextoSuave;
            colCodigo.DefaultCellStyle.SelectionForeColor = Tema.TextoSuave;
            colActualizado.DefaultCellStyle.ForeColor = Tema.TextoSuave;
            colActualizado.DefaultCellStyle.SelectionForeColor = Tema.TextoSuave;
            colActualizado.DefaultCellStyle.Font = Tema.FuentePequena;
            grilla.CellPainting += PintarCeldaEditable;

            lblVacio = new Label
            {
                Text = "Todavía no hay productos asociados.\nElegí uno de la lista (o buscalo) y tocá «Asociar producto».",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Tema.TextoSuave,
                BackColor = Tema.Blanco,
                Font = Tema.Fuente,
                Visible = false
            };
            grilla.Controls.Add(lblVacio);
            grilla.Resize += (s, e) => UbicarVacio();
            UbicarVacio();
        }

        private Label lblVacio;

        private void UbicarVacio()
        {
            lblVacio.Bounds = new Rectangle(0, grilla.ColumnHeadersHeight, grilla.ClientSize.Width,
                Math.Max(0, grilla.ClientSize.Height - grilla.ColumnHeadersHeight));
        }

        private bool EsEditable(int columna)
        {
            return columna == colCodProv.Index || columna == colCosto.Index || columna == colPlazo.Index;
        }

        private void PintarCeldaEditable(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !EsEditable(e.ColumnIndex) || grilla.ReadOnly) return;
            if (grilla.IsCurrentCellInEditMode && grilla.CurrentCell.RowIndex == e.RowIndex && grilla.CurrentCell.ColumnIndex == e.ColumnIndex) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            Rectangle campo = new Rectangle(e.CellBounds.X + Tema.E(5), e.CellBounds.Y + Tema.E(6),
                                            e.CellBounds.Width - Tema.E(11), e.CellBounds.Height - Tema.E(13));
            Graphics g = e.Graphics;
            System.Drawing.Drawing2D.SmoothingMode antes = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            bool sinPrecio = e.ColumnIndex == colCosto.Index && e.CellStyle.ForeColor == Tema.Rojo;
            using (System.Drawing.Drawing2D.GraphicsPath camino = Tema.Redondeado(campo, Tema.E(5)))
            using (SolidBrush fondo = new SolidBrush(Tema.Blanco))
            using (Pen borde = new Pen(sinPrecio ? Tema.Aclarar(Tema.Rojo, 0.5f) : Color.FromArgb(203, 213, 225)))
            {
                g.FillPath(fondo, camino);
                g.DrawPath(borde, camino);
            }
            g.SmoothingMode = antes;
            e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground);
            e.Handled = true;
        }

        private void ActualizarResumen()
        {
            int cantidad = grilla.Rows.Count;
            lblVacio.Visible = cantidad == 0;
            btnQuitar.Enabled = cantidad > 0 && grilla.CurrentRow != null;
            int sinPrecio = grilla.Rows.Cast<DataGridViewRow>().Count(r =>
            {
                decimal costo;
                return !Tema.LeerDecimal(Convert.ToString(r.Cells[colCosto.Index].Value), out costo) || costo <= 0;
            });
            lblAyuda.Text = (cantidad == 0 ? "Sin productos asociados" : cantidad == 1 ? "1 producto asociado" : cantidad + " productos asociados")
                + (sinPrecio > 0 ? " · " + sinPrecio + " sin precio de costo" : "")
                + "   ·   Cód. proveedor, precio de costo y plazo se editan en la grilla; el precio es el que se usa en las órdenes de compra.";
            lblAyuda.ForeColor = sinPrecio > 0 ? Tema.Rojo : Tema.TextoSuave;
        }

        /// <summary>Buscador de productos por código, nombre o rubro; el elegido se asocia al proveedor.</summary>
        private void BuscarProducto()
        {
            Producto p = DialogoBuscar.Elegir(this, "Buscar producto",
                new[] { "Código", "Producto", "Rubro", "Stock", "Precio de venta" },
                cboProducto.Items.Cast<Producto>(),
                x => new[] { x.Codigo, x.Nombre, x.Rubro == null ? "" : x.Rubro.Nombre, x.StockActual.ToString(), Tema.Moneda(x.Precio) },
                x => x.Codigo + " " + x.Nombre + " " + x.Descripcion + " " + (x.Rubro == null ? "" : x.Rubro.Nombre));
            if (p == null) return;
            cboProducto.SelectedItem = p;
            AgregarProducto();
        }

        private void QuitarProducto()
        {
            if (grilla.CurrentRow == null) return;
            ProductoProveedor pp = (ProductoProveedor)grilla.CurrentRow.Tag;
            grilla.Rows.Remove(grilla.CurrentRow);
            Notificador.Mostrar(this, pp.Producto.Nombre + " se quitó; el cambio se aplica al guardar.", TipoNotificacion.Informacion);
        }

        private void AgregarProducto()
        {
            Producto p = cboProducto.SelectedItem as Producto;
            if (p == null) { Notificador.Mostrar(this, "Seleccioná un producto de la lista.", TipoNotificacion.Advertencia); return; }
            foreach (DataGridViewRow r in grilla.Rows)
                if (((ProductoProveedor)r.Tag).Producto.IdProducto == p.IdProducto)
                {
                    grilla.CurrentCell = r.Cells[colCosto.Index];
                    Notificador.Mostrar(this, "El producto ya está asociado; podés modificar sus datos.", TipoNotificacion.Informacion);
                    return;
                }
            ProductoProveedor nuevo = new ProductoProveedor { Producto = p, PrecioCosto = 0, PlazoEntregaDias = 0, FechaActualizacion = DateTime.Today };
            DataGridViewRow fila = AgregarFila(nuevo);
            grilla.CurrentCell = fila.Cells[colCodProv.Index];
            grilla.BeginEdit(true);
        }

        private DataGridViewRow AgregarFila(ProductoProveedor pp)
        {
            int i = grilla.Rows.Add(pp.Producto.Codigo, pp.Producto.Nombre, pp.CodigoProveedor,
                pp.PrecioCosto.ToString("N2", Tema.Cultura), pp.PlazoEntregaDias, Tema.Fecha(pp.FechaActualizacion));
            grilla.Rows[i].Tag = pp;
            return grilla.Rows[i];
        }

        private void FormatearFila(DataGridViewRow fila)
        {
            decimal costo;
            if (Tema.LeerDecimal(Convert.ToString(fila.Cells[colCosto.Index].Value), out costo))
                fila.Cells[colCosto.Index].Value = costo.ToString("N2", Tema.Cultura);
            fila.Cells[colCosto.Index].Style.ForeColor = costo > 0 ? Tema.Texto : Tema.Rojo;
            fila.Cells[colCosto.Index].Style.SelectionForeColor = costo > 0 ? Tema.Texto : Tema.Rojo;
            ActualizarResumen();
        }

        private void Guardar()
        {
            try
            {
                grilla.EndEdit();
                Proveedor.Codigo = txtCodigo.Text.Trim();
                Proveedor.Nombre = txtNombre.Text.Trim();
                Proveedor.Cuit = txtCuit.Text.Trim();
                Proveedor.CondicionIva = Convert.ToString(cboIva.SelectedItem);
                Proveedor.CondicionPago = Convert.ToString(cboPago.SelectedItem);
                Proveedor.Telefono = txtTelefono.Text.Trim();
                Proveedor.Email = txtEmail.Text.Trim();
                Proveedor.Direccion = txtDireccion.Text.Trim();
                Proveedor.Estado = chkActivo.Checked;
                List<ProductoProveedor> lista = new List<ProductoProveedor>();
                foreach (DataGridViewRow r in grilla.Rows)
                {
                    ProductoProveedor pp = (ProductoProveedor)r.Tag;
                    decimal costo;
                    int plazo;
                    Tema.LeerDecimal(Convert.ToString(r.Cells[colCosto.Index].Value), out costo);
                    int.TryParse(Convert.ToString(r.Cells[colPlazo.Index].Value), out plazo);
                    if (costo != pp.PrecioCosto) pp.FechaActualizacion = DateTime.Today;
                    pp.CodigoProveedor = Convert.ToString(r.Cells[colCodProv.Index].Value);
                    pp.PrecioCosto = costo;
                    pp.PlazoEntregaDias = plazo;
                    pp.Proveedor = Proveedor;
                    lista.Add(pp);
                }
                Proveedor.Productos = lista;
                controlador.Guardar(Proveedor);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
