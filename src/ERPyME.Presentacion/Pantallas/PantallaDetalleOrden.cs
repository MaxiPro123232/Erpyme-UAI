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
    /// <summary>
    /// Detalle de una orden de compra con las acciones que permite su estado:
    /// CU18 - Aprobar orden (prototipo 32), enviar, anular, cerrar con faltante o ir a recepción.
    /// </summary>
    public partial class PantallaDetalleOrden : DialogoBase
    {
        private readonly ControladorOrdenCompra controlador = new ControladorOrdenCompra();
        private readonly OrdenCompra oc;

        public string Resultado { get; private set; }
        public bool IrARecepcion { get; private set; }

        public PantallaDetalleOrden(int idOrden)
        {
            InitializeComponent();
            oc = controlador.Obtener(idOrden);
            AgregarBotonHistorial();
            string estado = oc.Estado.ObtenerNombre();
            Text = "Orden de compra " + oc.Numero;
            Subtitulo = oc.Proveedor.Nombre + " · Emitida por " + oc.Emisor.NombreCompleto + " el " + Tema.Fecha(oc.FechaEmision)
                + (oc.Aprobador != null ? " · Aprobada por " + oc.Aprobador.NombreCompleto : "");

            // ---------- Resumen ----------
            lblNumero.Text = oc.Numero;
            lblEstado.Text = Tema.EtiquetaEstado(estado);
            lblEstado.ForeColor = Tema.ColorEstado(estado);
            lblTotal.Text = Tema.Moneda(oc.Total);
            lblEntrega.Text = Tema.Fecha(oc.FechaEntregaEsperada) + " · " + oc.PorcentajeRecibido + " %";

            // ---------- Aviso según estado ----------
            decimal limite = controlador.ObtenerMontoLimite();
            if (estado == "PENDIENTE_APROBACION")
                MostrarAviso("El total supera el monto límite de " + Tema.Moneda(limite) + ". La orden requiere la aprobación de la gerencia (RN13).", Tema.Naranja);
            else if (!string.IsNullOrEmpty(oc.Motivo))
                MostrarAviso("Motivo: " + oc.Motivo, Tema.Gris);
            else if (!string.IsNullOrEmpty(oc.Observaciones))
                MostrarAviso("Observaciones: " + oc.Observaciones, Tema.Azul);
            else
            {
                aviso.Visible = false;
                sepAviso.Visible = false;
            }

            // ---------- Detalle ----------
            Grillas.Preparar(grilla);
            foreach (DetalleOrdenCompra d in oc.Detalles)
            {
                int i = grilla.Rows.Add(d.Producto.Nombre, d.CantidadPedida, d.CantidadRecibida, d.ObtenerPendiente(),
                    Tema.Moneda(d.PrecioUnitario), Tema.Moneda(d.Subtotal));
                if (d.ObtenerPendiente() == 0) grilla.Rows[i].Cells[colPendiente.Index].Style.ForeColor = Tema.VerdeOscuro;
            }
            grilla.ClearSelection();
            lblRecepciones.Text = oc.Recepciones.Count == 0 ? "Sin recepciones registradas."
                : "Recepciones: " + string.Join("   ·   ", oc.Recepciones.Select(r => r.Numero + " (" + Tema.Fecha(r.Fecha) + ", " + r.ComprobanteCompleto + ", " + Tema.Moneda(r.Importe) + ")"));

            ConfigurarAcciones(estado);
        }

        private void MostrarAviso(string texto, Color color)
        {
            aviso.BackColor = Tema.Aclarar(color, 0.86f);
            lblAviso.ForeColor = Tema.Oscurecer(color, 0.25f);
            lblAviso.Text = texto;
        }

        /// <summary>
        /// Botón "Historial" (reporte A1 – Trazabilidad de la orden, Anexo F.7): lo ven quienes tienen acceso a la auditoría.
        /// </summary>
        private void AgregarBotonHistorial()
        {
            if (!Accesos.Puede(CatalogoPermisos.Auditoria)) return;
            BotonModerno btnHistorial = new BotonModerno
            {
                Text = "Historial", Estilo = EstiloBoton.Secundario, Size = new System.Drawing.Size(Tema.E(110), Tema.E(36)),
                Margin = new Padding(Tema.E(8), 0, 0, 0)
            };
            btnHistorial.Click += (s, e) =>
            {
                try
                {
                    using (PantallaTrazabilidadOrden d = new PantallaTrazabilidadOrden(oc.Numero)) d.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    Mensajes.Error(this, ex);
                }
            };
            Botonera.Controls.Add(btnHistorial);
            Botonera.Controls.SetChildIndex(btnHistorial, Botonera.Controls.IndexOf(btnCerrar) + 1);
        }

        /// <summary>Muestra solo los botones que permiten el estado de la orden y los permisos del usuario.</summary>
        private void ConfigurarAcciones(string estado)
        {
            Sesion sesion = Sesion.ObtenerInstancia();
            bool crear = sesion.TienePermiso(CatalogoPermisos.ComprasCrear);
            bool aprobar = sesion.TienePermiso(CatalogoPermisos.ComprasAprobar);
            bool recibir = sesion.TienePermiso(CatalogoPermisos.RecepcionRegistrar);

            btnAprobar.Visible = btnRechazar.Visible = estado == "PENDIENTE_APROBACION" && aprobar;
            btnConfirmar.Visible = btnEditar.Visible = estado == "BORRADOR" && crear;
            btnEnviar.Visible = estado == "APROBADA" && sesion.TienePermiso(CatalogoPermisos.ComprasEnviar);
            btnRecepcion.Visible = (estado == "ENVIADA" || estado == "RECIBIDA_PARCIAL") && recibir;
            btnCerrarFaltante.Visible = estado == "RECIBIDA_PARCIAL" && sesion.TienePermiso(CatalogoPermisos.ComprasCerrar);
            btnAnular.Visible = (estado == "BORRADOR" || estado == "PENDIENTE_APROBACION" || estado == "APROBADA" || estado == "ENVIADA") && sesion.TienePermiso(CatalogoPermisos.ComprasAnular);

            Accion(btnAprobar, () =>
            {
                if (!Mensajes.Confirmar(this, "¿Aprobar la orden " + oc.Numero + " por " + Tema.Moneda(oc.Total) + "?")) return null;
                controlador.Aprobar(oc.IdOrdenCompra);
                return "Orden " + oc.Numero + " aprobada";
            });
            Accion(btnRechazar, () =>
            {
                string motivo = Mensajes.PedirTexto(this, "Rechazar orden " + oc.Numero, "Indicá el motivo del rechazo (obligatorio).", "Motivo del rechazo");
                if (motivo == null) return null;
                controlador.Rechazar(oc.IdOrdenCompra, motivo);
                return "Orden " + oc.Numero + " rechazada";
            });
            Accion(btnConfirmar, () =>
            {
                OrdenCompra r = controlador.Confirmar(oc.IdOrdenCompra);
                return "Orden " + oc.Numero + " confirmada · " + Tema.EtiquetaEstado(r.Estado.ObtenerNombre());
            });
            Accion(btnEditar, () =>
            {
                using (PantallaNuevaOrdenCompra d = new PantallaNuevaOrdenCompra(oc))
                {
                    if (d.ShowDialog(this) != DialogResult.OK) return null;
                    return "Orden " + oc.Numero + " actualizada · " + Tema.EtiquetaEstado(d.OrdenRegistrada.Estado.ObtenerNombre());
                }
            });
            Accion(btnEnviar, () =>
            {
                controlador.Enviar(oc.IdOrdenCompra);
                return "Orden " + oc.Numero + " enviada al proveedor";
            });
            Accion(btnRecepcion, () =>
            {
                IrARecepcion = true;
                return "";
            });
            Accion(btnCerrarFaltante, () =>
            {
                string motivo = Mensajes.PedirTexto(this, "Cerrar orden " + oc.Numero, "Lo pendiente no se recibirá. Indicá el motivo (RN17).", "Motivo del cierre");
                if (motivo == null) return null;
                controlador.CerrarConFaltante(oc.IdOrdenCompra, motivo);
                return "Orden " + oc.Numero + " cerrada con faltante";
            });
            Accion(btnAnular, () =>
            {
                string motivo = Mensajes.PedirTexto(this, "Anular orden " + oc.Numero, "La anulación no se puede deshacer. Indicá el motivo (RN17).", "Motivo de la anulación");
                if (motivo == null) return null;
                controlador.Anular(oc.IdOrdenCompra, motivo);
                return "Orden " + oc.Numero + " anulada";
            });
        }

        private void Accion(BotonModerno boton, Func<string> accion)
        {
            boton.Click += (s, e) =>
            {
                try
                {
                    string r = accion();
                    if (r == null) return;
                    Resultado = r;
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    Mensajes.Error(this, ex);
                }
            };
        }
    }
}
