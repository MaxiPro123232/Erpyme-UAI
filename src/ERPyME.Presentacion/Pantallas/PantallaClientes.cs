using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Gestionar clientes: listado con búsqueda, saldo de cuenta corriente y registro de cobros.</summary>
    public partial class PantallaClientes : VistaBase
    {
        private readonly ControladorCliente controlador = new ControladorCliente();

        public PantallaClientes()
        {
            InitializeComponent();
            Titulo = "Clientes";
            Subtitulo = "Alta, modificación, cuenta corriente y cobros de clientes";
            Grillas.Preparar(grilla);
            Grillas.PrepararFiltroEstado(cboEstado);
            cboEstado.SelectedIndexChanged += (s, e) => Cargar();
            Grillas.ActivarInsignias(grilla, colEstado.Name);

            btnNuevo.Visible = Accesos.Puede(CatalogoPermisos.ClientesAgregar);
            btnCobrar.Visible = Accesos.Puede(CatalogoPermisos.ClientesCobrar);
            Accesos.BotonEditar(btnEditar, CatalogoPermisos.ClientesModificar, CatalogoPermisos.ClientesDesactivar);
            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            btnNuevo.Click += (s, e) => Abrir(0);
            btnEditar.Click += (s, e) => { Cliente c = Seleccionado(); if (c != null) Abrir(c.IdCliente); };
            btnCobrar.Click += (s, e) => Cobrar();
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Abrir(((Cliente)grilla.Rows[e.RowIndex].Tag).IdCliente); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                List<Cliente> lista = controlador.Listar(txtBuscar.Text, Grillas.EstadoElegido(cboEstado));
                grilla.Rows.Clear();
                foreach (Cliente c in lista)
                {
                    int i = grilla.Rows.Add(c.Codigo, c.Nombre, c.Cuit, c.Telefono, c.Email,
                        Tema.Moneda(c.CuentaCorriente.SaldoActual), c.Estado ? "Activo" : "Inactivo");
                    grilla.Rows[i].Tag = c;
                    if (c.CuentaCorriente.SaldoActual > 0) grilla.Rows[i].Cells[colSaldo.Index].Style.ForeColor = Tema.Rojo;
                }
                lblResumen.Text = lista.Count + " clientes · " + lista.Count(c => c.Estado) + " activos · Saldo a cobrar: "
                    + Tema.Moneda(lista.Sum(c => c.CuentaCorriente.SaldoActual));
            });
        }

        private Cliente Seleccionado()
        {
            if (grilla.CurrentRow != null) return (Cliente)grilla.CurrentRow.Tag;
            Notificar("Seleccioná un cliente de la lista.", TipoNotificacion.Advertencia);
            return null;
        }

        private void Abrir(int idCliente)
        {
            Ejecutar(() =>
            {
                using (PantallaCliente d = new PantallaCliente(idCliente))
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Cliente " + d.Cliente.Nombre + " guardado correctamente");
                    Cargar();
                }
            });
        }

        private void Cobrar()
        {
            Cliente c = Seleccionado();
            if (c == null) return;
            if (c.CuentaCorriente.SaldoActual <= 0)
            {
                Notificar(c.Nombre + " no tiene saldo pendiente.", TipoNotificacion.Informacion);
                return;
            }
            Ejecutar(() =>
            {
                using (PantallaCobroCliente d = new PantallaCobroCliente(controlador.Obtener(c.IdCliente)))
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Cobro registrado por " + Tema.Moneda(d.Cobro.Importe));
                    Cargar();
                }
            });
        }
    }
}
