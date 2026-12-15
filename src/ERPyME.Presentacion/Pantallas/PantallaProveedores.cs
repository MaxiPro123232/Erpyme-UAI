using System.Collections.Generic;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>CU12 - Gestionar proveedores: listado con búsqueda en vivo (prototipo 12).</summary>
    public partial class PantallaProveedores : VistaBase
    {
        private readonly ControladorProveedor controlador = new ControladorProveedor();

        public PantallaProveedores()
        {
            InitializeComponent();
            Titulo = "Proveedores";
            Subtitulo = "Alta, modificación y productos que provee cada proveedor";
            Grillas.Preparar(grilla);
            Grillas.PrepararFiltroEstado(cboEstado);
            cboEstado.SelectedIndexChanged += (s, e) => Cargar();
            Grillas.ActivarInsignias(grilla, colEstado.Name);

            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            btnNuevo.Visible = Accesos.Puede(CatalogoPermisos.ProveedoresAgregar);
            Accesos.BotonEditar(btnEditar, CatalogoPermisos.ProveedoresModificar, CatalogoPermisos.ProveedoresDesactivar);
            btnNuevo.Click += (s, e) => Abrir(0);
            btnEditar.Click += (s, e) => { if (grilla.CurrentRow != null) Abrir(((Proveedor)grilla.CurrentRow.Tag).IdProveedor); };
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Abrir(((Proveedor)grilla.Rows[e.RowIndex].Tag).IdProveedor); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                List<Proveedor> lista = controlador.Listar(txtBuscar.Text, Grillas.EstadoElegido(cboEstado));
                grilla.Rows.Clear();
                int activos = 0;
                foreach (Proveedor p in lista)
                {
                    int i = grilla.Rows.Add(p.Codigo, p.Nombre, p.Cuit, p.CondicionIva, p.CondicionPago, p.Telefono,
                        Tema.Moneda(p.CuentaCorriente.SaldoActual), p.Estado ? "Activo" : "Inactivo");
                    grilla.Rows[i].Tag = p;
                    if (p.CuentaCorriente.SaldoActual > 0) grilla.Rows[i].Cells[colSaldo.Index].Style.ForeColor = Tema.Rojo;
                    if (p.Estado) activos++;
                }
                lblResumen.Text = lista.Count + " proveedores · " + activos + " activos";
            });
        }

        private void Abrir(int idProveedor)
        {
            Ejecutar(() =>
            {
                using (PantallaProveedor d = new PantallaProveedor(idProveedor))
                {
                    if (d.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        Notificar("Proveedor " + d.Proveedor.Nombre + " guardado correctamente");
                        Cargar();
                    }
                }
            });
        }
    }
}
