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
    /// <summary>Ventas: listado con filtros por período y estado, nueva venta, detalle y anulación.</summary>
    public partial class PantallaVentas : VistaBase
    {
        private readonly ControladorVenta controlador = new ControladorVenta();

        public PantallaVentas()
        {
            InitializeComponent();
            Titulo = "Ventas";
            Subtitulo = "Registro de ventas al contado y en cuenta corriente";
            cboEstado.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Today.AddMonths(-3);
            dtpHasta.Value = DateTime.Today;
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colEstado.Name);

            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            cboEstado.SelectedIndexChanged += (s, e) => Cargar();
            dtpDesde.ValueChanged += (s, e) => Cargar();
            dtpHasta.ValueChanged += (s, e) => Cargar();
            btnNueva.Visible = Accesos.Puede(CatalogoPermisos.VentasRegistrar);
            btnExportar.Visible = Accesos.Puede(CatalogoPermisos.VentasExportar);
            btnNueva.Click += (s, e) => Nueva();
            btnVer.Click += (s, e) => { if (grilla.CurrentRow != null) VerDetalle(((Venta)grilla.CurrentRow.Tag).IdVenta); };
            btnExportar.Click += (s, e) => Ejecutar(() => { if (Grillas.ExportarCsv(grilla, FindForm(), "ventas")) Notificar("Listado exportado"); });
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) VerDetalle(((Venta)grilla.Rows[e.RowIndex].Tag).IdVenta); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                string[] estados = { null, Venta.Pagada, Venta.PendientePago, Venta.Anulada };
                List<Venta> lista = controlador.Listar(dtpDesde.Value.Date, dtpHasta.Value.Date, estados[cboEstado.SelectedIndex], txtBuscar.Text);
                grilla.Rows.Clear();
                foreach (Venta v in lista)
                {
                    int i = grilla.Rows.Add(v.Numero, Tema.Fecha(v.Fecha), v.Cliente.Nombre, v.FormaPago, Tema.Moneda(v.Total),
                        v.SaldoPendiente > 0 ? Tema.Moneda(v.SaldoPendiente) : "", v.Usuario.NombreUsuario, Tema.EtiquetaEstado(v.Estado));
                    grilla.Rows[i].Tag = v;
                    grilla.Rows[i].Cells[colEstado.Index].Tag = v.Estado;
                    grilla.Rows[i].Cells[colPendiente.Index].Style.ForeColor = Tema.Rojo;
                    if (v.Estado == Venta.Anulada) grilla.Rows[i].DefaultCellStyle.ForeColor = Tema.Gris;
                }
                List<Venta> validas = lista.Where(v => v.Estado != Venta.Anulada).ToList();
                lblResumen.Text = lista.Count + " ventas · Total vendido " + Tema.Moneda(validas.Sum(v => v.Total))
                    + " · Pendiente de cobro " + Tema.Moneda(validas.Sum(v => v.SaldoPendiente));
            });
        }

        private void Nueva()
        {
            Ejecutar(() =>
            {
                using (PantallaNuevaVenta d = new PantallaNuevaVenta())
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Venta " + d.Venta.Numero + " registrada por " + Tema.Moneda(d.Venta.Total));
                    Cargar();
                }
            });
        }

        private void VerDetalle(int idVenta)
        {
            Ejecutar(() =>
            {
                using (PantallaDetalleVenta d = new PantallaDetalleVenta(idVenta))
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Venta anulada; el stock fue devuelto", TipoNotificacion.Informacion);
                    Cargar();
                }
            });
        }
    }
}
