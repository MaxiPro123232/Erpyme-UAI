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
            foreach (ProductoProveedor pp in Proveedor.Productos) AgregarFila(pp);

            grilla.CellEndEdit += (s, e) => FormatearFila(grilla.Rows[e.RowIndex]);
            txtCuit.TextoCambiado += (s, e) => ValidarCuitEnVivo();
            btnAgregar.Click += (s, e) => AgregarProducto();
            btnQuitar.Click += (s, e) => { if (grilla.CurrentRow != null) grilla.Rows.Remove(grilla.CurrentRow); };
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
