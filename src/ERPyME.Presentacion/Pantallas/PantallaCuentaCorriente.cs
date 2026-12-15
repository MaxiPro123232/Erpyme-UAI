using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>CU20 - Gestionar cuenta corriente de proveedor: consulta de movimientos y pagos (prototipo 35).</summary>
    public partial class PantallaCuentaCorriente : VistaBase
    {
        private readonly ControladorCuentaCorriente controlador = new ControladorCuentaCorriente();
        private List<Proveedor> proveedores = new List<Proveedor>();
        private Proveedor seleccionado;
        private CuentaCorrienteProveedor cuenta;

        public PantallaCuentaCorriente()
        {
            InitializeComponent();
            Titulo = "Cuenta corriente de proveedores";
            Subtitulo = "Deuda con cada proveedor, movimientos y registro de pagos";
            Grillas.Preparar(lista);
            lista.RowTemplate.Height = Tema.E(44);
            Grillas.Preparar(movimientos);
            Grillas.ActivarInsignias(movimientos, colTipo.Name);

            btnComprobantes.Visible = Accesos.Puede(CatalogoPermisos.CuentaCorrienteComprobantes);
            btnComprobantes.Click += (s, e) => Ejecutar(() =>
            {
                using (PantallaComprobantesPendientes d = new PantallaComprobantesPendientes())
                    if (d.ShowDialog(FindForm()) == DialogResult.OK) Cargar();
            });
            txtBuscar.TextoCambiado += (s, e) => MostrarLista();
            lista.SelectionChanged += (s, e) =>
            {
                Proveedor p = lista.CurrentRow == null ? null : lista.CurrentRow.Tag as Proveedor;
                if (p == null) return;
                if (seleccionado == null || p.IdProveedor != seleccionado.IdProveedor) Ejecutar(() => MostrarCuenta(p));
            };
            btnPagar.Click += (s, e) => Pagar();
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                int idActual = seleccionado == null ? 0 : seleccionado.IdProveedor;
                proveedores = controlador.Proveedores().OrderByDescending(p => p.CuentaCorriente.SaldoActual).ThenBy(p => p.Nombre).ToList();
                seleccionado = null;
                MostrarLista();
                foreach (DataGridViewRow r in lista.Rows)
                    if (((Proveedor)r.Tag).IdProveedor == idActual) { lista.CurrentCell = r.Cells[0]; break; }
                if (lista.CurrentRow != null) MostrarCuenta((Proveedor)lista.CurrentRow.Tag);
            });
        }

        private void MostrarLista()
        {
            string texto = txtBuscar.Text.Trim().ToLower();
            lista.Rows.Clear();
            foreach (Proveedor p in proveedores.Where(x => texto == "" || x.Nombre.ToLower().Contains(texto)))
            {
                // El Tag se asigna antes de agregar la fila: Rows.Add dispara SelectionChanged con la fila nueva
                DataGridViewRow fila = new DataGridViewRow { Tag = p };
                fila.CreateCells(lista, p.Nombre, Tema.Moneda(p.CuentaCorriente.SaldoActual));
                int i = lista.Rows.Add(fila);
                lista.Rows[i].Cells[colListaSaldo.Index].Style.ForeColor = p.CuentaCorriente.SaldoActual > 0 ? Tema.Rojo : Tema.TextoSuave;
                if (!p.Estado) lista.Rows[i].Cells[colListaNombre.Index].Style.ForeColor = Tema.Gris;
            }
        }

        private void MostrarCuenta(Proveedor p)
        {
            seleccionado = p;
            cuenta = controlador.Consultar(p.IdProveedor);
            lblProveedor.Text = p.Nombre + (p.Estado ? "" : "  (inactivo)");
            indAnterior.Actualizar(Tema.Moneda(cuenta.SaldoAnterior), "Antes de los movimientos registrados");
            indDebitos.Actualizar(Tema.Moneda(cuenta.Debitos), cuenta.Movimientos.Count(m => m.Tipo == "DEBITO") + " recepciones con factura");
            indCreditos.Actualizar(Tema.Moneda(cuenta.Creditos), cuenta.Movimientos.Count(m => m.Tipo == "CREDITO") + " pagos registrados");
            indSaldo.Actualizar(Tema.Moneda(cuenta.SaldoActual), cuenta.SaldoActual > 0 ? "Deuda pendiente" : "Sin deuda");
            movimientos.Rows.Clear();
            int fila = movimientos.Rows.Add(cuenta.Movimientos.Count > 0 ? Tema.Fecha(cuenta.Movimientos[0].Fecha) : "—", "", "Saldo anterior", "", "", Tema.Moneda(cuenta.SaldoAnterior));
            movimientos.Rows[fila].DefaultCellStyle.ForeColor = Tema.TextoSuave;
            foreach (MovimientoCuentaProveedor m in cuenta.Movimientos)
            {
                int i = movimientos.Rows.Add(m.Fecha.ToString("dd/MM/yyyy HH:mm"), m.Tipo == "DEBITO" ? "Débito" : "Crédito", m.Descripcion,
                    m.Debito > 0 ? Tema.Moneda(m.Debito) : "", m.Credito > 0 ? Tema.Moneda(m.Credito) : "", Tema.Moneda(m.SaldoResultante));
                movimientos.Rows[i].Cells[colDebito.Index].Style.ForeColor = Tema.Rojo;
                movimientos.Rows[i].Cells[colCredito.Index].Style.ForeColor = Tema.VerdeOscuro;
                movimientos.Rows[i].Cells[colSaldo.Index].Style.Font = Tema.FuenteNegrita;
            }
            movimientos.ClearSelection();
            btnPagar.Enabled = cuenta.SaldoActual > 0 && Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.CuentaCorrientePagar);
        }

        private void Pagar()
        {
            if (seleccionado == null || cuenta == null) return;
            using (PantallaPagoProveedor d = new PantallaPagoProveedor(seleccionado, cuenta))
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                Notificar("Pago " + d.PagoRegistrado.Numero + " registrado por " + Tema.Moneda(d.PagoRegistrado.Importe));
                Cargar();
            }
        }
    }
}
