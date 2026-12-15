using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Alta y modificación de producto (baja lógica con "Producto activo").</summary>
    public partial class PantallaProducto : DialogoBase
    {
        private readonly ControladorProducto controlador = new ControladorProducto();

        public Producto Producto { get; private set; }

        public PantallaProducto(int idProducto)
        {
            InitializeComponent();
            Producto = idProducto == 0 ? controlador.Nuevo() : controlador.Obtener(idProducto);
            bool esAlta = Producto.IdProducto == 0;
            if (!esAlta) Text = Titulo = "Editar producto";

            // Rubros activos y, si el producto está en un rubro inactivo, también ese
            List<Rubro> rubros = controlador.ListarRubros(null, true);
            if (!esAlta && rubros.All(r => r.IdRubro != Producto.Rubro.IdRubro)) rubros.Add(Producto.Rubro);
            foreach (Rubro r in rubros) cboRubro.Items.Add(r);
            cboRubro.SelectedItem = rubros.FirstOrDefault(r => !esAlta && r.IdRubro == Producto.Rubro.IdRubro);

            txtCodigo.Text = Producto.Codigo ?? "";
            txtNombre.Text = Producto.Nombre ?? "";
            txtDescripcion.Text = Producto.Descripcion ?? "";
            nudPrecio.Value = Math.Min(nudPrecio.Maximum, Producto.Precio);
            nudMinimo.Value = Math.Min(nudMinimo.Maximum, Producto.StockMinimo);
            nudStock.Value = Math.Min(nudStock.Maximum, Producto.StockActual);
            chkActivo.Checked = Producto.Estado;
            foreach (decimal a in Fiscal.Alicuotas) cboAlicuota.Items.Add(Fiscal.DescribirAlicuota(a));
            int indice = Array.IndexOf(Fiscal.Alicuotas, Producto.AlicuotaIva);
            cboAlicuota.SelectedIndex = indice < 0 ? 0 : indice;
            if (!esAlta)
            {
                lblStock.Text = "Stock actual";
                nudStock.Enabled = false;   // lo mueven recepciones y ventas
            }

            Accesos.ConfigurarAbm(this, esAlta, CatalogoPermisos.ProductosModificar, CatalogoPermisos.ProductosDesactivar, chkActivo, btnGuardar, "Datos del producto");
            btnGuardar.Click += (s, e) => Guardar();
        }

        private void Guardar()
        {
            Producto p = new Producto
            {
                IdProducto = Producto.IdProducto,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                Rubro = cboRubro.SelectedItem as Rubro,
                Precio = nudPrecio.Value,
                AlicuotaIva = Fiscal.Alicuotas[Math.Max(0, cboAlicuota.SelectedIndex)],
                StockMinimo = (int)nudMinimo.Value,
                StockActual = (int)nudStock.Value,
                Estado = chkActivo.Checked
            };
            try
            {
                controlador.Guardar(p);
                Producto = p;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
