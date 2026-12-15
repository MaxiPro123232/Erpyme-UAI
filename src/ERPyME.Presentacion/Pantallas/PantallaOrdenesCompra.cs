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
    /// <summary>CU17 - Gestionar órdenes de compra: listado con filtros por estado (prototipo 30).</summary>
    public partial class PantallaOrdenesCompra : VistaBase
    {
        private readonly ControladorOrdenCompra controlador = new ControladorOrdenCompra();
        private readonly BotonModerno[] botonesFiltro;
        private List<OrdenCompra> ordenes = new List<OrdenCompra>();
        private string filtro;

        /// <summary>Estado que filtra cada chip (en el mismo orden que <see cref="botonesFiltro"/>) y su nombre.</summary>
        private static readonly string[][] Filtros =
        {
            new[] { null, "Todas" },
            new[] { "BORRADOR", "Borradores" },
            new[] { "PENDIENTE_APROBACION", "Pendientes" },
            new[] { "APROBADA", "Aprobadas" },
            new[] { "ENVIADA", "Enviadas" },
            new[] { "RECIBIDA_PARCIAL", "Recibidas parcial" },
            new[] { "RECIBIDA", "Recibidas" },
            new[] { "ANULADA", "Anuladas" }
        };

        public PantallaOrdenesCompra() : this(null) { }

        public PantallaOrdenesCompra(string estadoInicial)
        {
            InitializeComponent();
            filtro = estadoInicial;
            Titulo = "Órdenes de compra";
            Subtitulo = "Generación, aprobación, envío y seguimiento de los pedidos a proveedores";
            btnNueva.Visible = Accesos.Puede(CatalogoPermisos.ComprasCrear);
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colEstado.Name);
            Grillas.ActivarProgreso(grilla, colRecibido.Name, Tema.Violeta);

            botonesFiltro = new[] { chipTodas, chipBorradores, chipPendientes, chipAprobadas, chipEnviadas, chipRecibidasParcial, chipRecibidas, chipAnuladas };
            for (int i = 0; i < botonesFiltro.Length; i++)
            {
                string estado = Filtros[i][0];
                botonesFiltro[i].Click += (s, e) => { filtro = estado; DibujarChips(); Mostrar(); };
            }

            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            btnNueva.Click += (s, e) => NuevaOrden();
            btnVer.Click += (s, e) => { if (grilla.CurrentRow != null) VerDetalle((OrdenCompra)grilla.CurrentRow.Tag); };
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) VerDetalle((OrdenCompra)grilla.Rows[e.RowIndex].Tag); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                ordenes = controlador.Listar(null, txtBuscar.Text);
                DibujarChips();
                Mostrar();
            });
        }

        /// <summary>Actualiza la cantidad de órdenes de cada chip y resalta el filtro elegido.</summary>
        private void DibujarChips()
        {
            chips.SuspendLayout();
            for (int i = 0; i < botonesFiltro.Length; i++)
            {
                string estado = Filtros[i][0];
                int cantidad = estado == null ? ordenes.Count : ordenes.Count(o => o.Estado.ObtenerNombre() == estado);
                BotonModerno chip = botonesFiltro[i];
                chip.Text = Filtros[i][1] + "  " + cantidad;
                chip.Estilo = estado == filtro ? EstiloBoton.Primario : EstiloBoton.Secundario;
                chip.Width = chip.MedirAncho() - Tema.E(8);
            }
            chips.ResumeLayout();
        }

        private void Mostrar()
        {
            grilla.Rows.Clear();
            List<OrdenCompra> visibles = ordenes.Where(o => filtro == null || o.Estado.ObtenerNombre() == filtro).ToList();
            foreach (OrdenCompra oc in visibles)
            {
                string estado = oc.Estado.ObtenerNombre();
                bool abierta = estado == "ENVIADA" || estado == "RECIBIDA_PARCIAL" || estado == "APROBADA";
                bool atrasada = abierta && oc.FechaEntregaEsperada.HasValue && oc.FechaEntregaEsperada.Value.Date < DateTime.Today;
                int i = grilla.Rows.Add(oc.Numero, Tema.Fecha(oc.FechaEmision), oc.Proveedor.Nombre, oc.Emisor.NombreUsuario,
                    Tema.Moneda(oc.Total), Tema.EtiquetaEstado(estado), oc.PorcentajeRecibido,
                    Tema.Fecha(oc.FechaEntregaEsperada) + (atrasada ? " (atrasada)" : ""));
                DataGridViewRow fila = grilla.Rows[i];
                fila.Tag = oc;
                fila.Cells[colEstado.Index].Tag = estado;
                fila.Cells[colNumero.Index].Style.Font = Tema.FuenteNegrita;
                if (atrasada) fila.Cells[colEntrega.Index].Style.ForeColor = Tema.Rojo;
            }
            grilla.ClearSelection();
            lblResumen.Text = visibles.Count + " órdenes · Total " + Tema.Moneda(visibles.Sum(o => o.Total))
                + "   ·   Doble clic para ver el detalle, aprobar, enviar o anular";
        }

        private void NuevaOrden()
        {
            Ejecutar(() =>
            {
                using (PantallaNuevaOrdenCompra d = new PantallaNuevaOrdenCompra())
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Orden " + d.OrdenRegistrada.Numero + " registrada · " + Tema.EtiquetaEstado(d.OrdenRegistrada.Estado.ObtenerNombre()));
                    filtro = null;
                    Cargar();
                }
            });
        }

        private void VerDetalle(OrdenCompra oc)
        {
            Ejecutar(() =>
            {
                using (PantallaDetalleOrden d = new PantallaDetalleOrden(oc.IdOrdenCompra))
                {
                    DialogResult r = d.ShowDialog(FindForm());
                    if (d.IrARecepcion)
                    {
                        int id = oc.IdOrdenCompra;
                        Principal.IrA("Recepción", () => new PantallaRecepcion(id));
                        return;
                    }
                    if (r == DialogResult.OK)
                    {
                        Notificar(d.Resultado);
                        Cargar();
                    }
                }
            });
        }
    }
}
