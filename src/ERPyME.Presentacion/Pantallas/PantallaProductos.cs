using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>ABM de productos: listado con filtros por texto, rubro y estado; alta, modificación y baja lógica.</summary>
    public partial class PantallaProductos : VistaBase
    {
        private readonly ControladorProducto controlador = new ControladorProducto();
        private bool cargandoFiltros;

        public PantallaProductos()
        {
            InitializeComponent();
            Titulo = "Productos";
            Subtitulo = "Alta, modificación y baja lógica de productos y rubros";
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colEstado.Name);
            Grillas.PrepararFiltroEstado(cboEstado);

            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            cboRubro.SelectedIndexChanged += (s, e) => { if (!cargandoFiltros) Cargar(); };
            cboEstado.SelectedIndexChanged += (s, e) => { if (!cargandoFiltros) Cargar(); };
            btnNuevo.Visible = Accesos.Puede(CatalogoPermisos.ProductosAgregar);
            btnRubros.Visible = Accesos.Puede(CatalogoPermisos.ProductosRubros);
            Accesos.BotonEditar(btnEditar, CatalogoPermisos.ProductosModificar, CatalogoPermisos.ProductosDesactivar);
            btnNuevo.Click += (s, e) => Abrir(0);
            btnEditar.Click += (s, e) => { if (grilla.CurrentRow != null) Abrir(((Producto)grilla.CurrentRow.Tag).IdProducto); };
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Abrir(((Producto)grilla.Rows[e.RowIndex].Tag).IdProducto); };
            btnRubros.Click += (s, e) => AbrirRubros();
            CargarRubros();
        }

        /// <summary>Rubros del filtro: "Todos los rubros" y todos los rubros (activos e inactivos).</summary>
        private void CargarRubros()
        {
            Ejecutar(() =>
            {
                cargandoFiltros = true;
                int elegido = cboRubro.SelectedItem is Rubro r ? r.IdRubro : 0;
                cboRubro.Items.Clear();
                cboRubro.Items.Add("Todos los rubros");
                foreach (Rubro rubro in controlador.ListarRubros(null, null)) cboRubro.Items.Add(rubro);
                cboRubro.SelectedItem = cboRubro.Items.OfType<Rubro>().FirstOrDefault(x => x.IdRubro == elegido) ?? cboRubro.Items[0];
                cargandoFiltros = false;
            });
            cargandoFiltros = false;
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                int idRubro = cboRubro.SelectedItem is Rubro r ? r.IdRubro : 0;
                List<Producto> lista = controlador.Listar(txtBuscar.Text, idRubro, Grillas.EstadoElegido(cboEstado));
                grilla.Rows.Clear();
                foreach (Producto p in lista)
                {
                    int i = grilla.Rows.Add(p.Codigo, p.Nombre, p.Rubro.Nombre, Tema.Moneda(p.Precio), p.StockActual, p.StockMinimo,
                        p.Estado ? "Activo" : "Inactivo");
                    grilla.Rows[i].Tag = p;
                    if (p.Estado && p.EstaBajoMinimo()) grilla.Rows[i].Cells[colStock.Index].Style.ForeColor = Tema.Rojo;
                }
                lblResumen.Text = lista.Count + " productos · " + Grillas.DescribirEstado(cboEstado).ToLower()
                    + (idRubro == 0 ? "" : " · rubro " + cboRubro.Text);
            });
        }

        private void Abrir(int idProducto)
        {
            Ejecutar(() =>
            {
                using (PantallaProducto d = new PantallaProducto(idProducto))
                {
                    if (d.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        Notificar("Producto " + d.Producto.Nombre + " guardado correctamente");
                        Cargar();
                    }
                }
            });
        }

        private void AbrirRubros()
        {
            Ejecutar(() =>
            {
                using (PantallaRubros d = new PantallaRubros())
                {
                    d.ShowDialog(FindForm());
                    if (d.HuboCambios)
                    {
                        CargarRubros();
                        Cargar();
                    }
                }
            });
        }
    }
}
