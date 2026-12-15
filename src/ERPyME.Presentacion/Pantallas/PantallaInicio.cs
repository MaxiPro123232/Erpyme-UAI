using System;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Tablero de inicio con indicadores del circuito de compras y actividad reciente.</summary>
    public partial class PantallaInicio : VistaBase
    {
        private readonly ControladorInicio controlador = new ControladorInicio();

        public PantallaInicio()
        {
            InitializeComponent();
            Usuario u = Sesion.ObtenerInstancia().ObtenerUsuario();
            Titulo = Saludo() + ", " + u.Nombre;
            Subtitulo = "Este es el resumen del circuito de compras y stock";
            Grillas.Preparar(grilla);

            indPendientes.Click += (s, e) => Principal.IrA("Órdenes de compra", () => new PantallaOrdenesCompra("PENDIENTE_APROBACION"));
            indPorRecibir.Click += (s, e) => Principal.IrA("Recepción");
            indStock.Click += (s, e) => Principal.IrA("Stock", () => new PantallaStock(true));
            indDeuda.Click += (s, e) => Principal.IrA("Cuenta corriente");

            btnNuevaOrden.Visible = Accesos.Puede(CatalogoPermisos.ComprasCrear);
            btnRecepcion.Visible = Accesos.Puede(CatalogoPermisos.RecepcionRegistrar);
            btnPago.Visible = Accesos.Puede(CatalogoPermisos.CuentaCorrientePagar);
            btnNuevaOrden.Click += (s, e) => NuevaOrden();
            btnRecepcion.Click += (s, e) => Principal.IrA("Recepción");
            btnPago.Click += (s, e) => Principal.IrA("Cuenta corriente");
            btnBajoMinimo.Click += (s, e) => Principal.IrA("Stock", () => new PantallaStock(true));
            lista.Resize += (s, e) =>
            {
                int ancho = Math.Max(Tema.E(160), lista.ClientSize.Width - Tema.E(4));
                foreach (Control b in lista.Controls) b.Width = ancho;
            };
        }

        private static string Saludo()
        {
            int h = DateTime.Now.Hour;
            return h < 12 ? "Buen día" : (h < 20 ? "Buenas tardes" : "Buenas noches");
        }

        private void NuevaOrden()
        {
            if (!Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.ComprasCrear))
            {
                Notificar("No tenés permiso para generar órdenes de compra.", TipoNotificacion.Advertencia);
                return;
            }
            using (PantallaNuevaOrdenCompra d = new PantallaNuevaOrdenCompra())
            {
                if (d.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    Notificar("Orden " + d.OrdenRegistrada.Numero + " registrada: " + Tema.EtiquetaEstado(d.OrdenRegistrada.Estado.ObtenerNombre()));
                    Cargar();
                }
            }
        }

        public override void Cargar()
        {
            IndicadoresInicio ind = controlador.ObtenerIndicadores();
            indPendientes.Actualizar(ind.OrdenesPendientesAprobacion.ToString(), ind.OrdenesPendientesAprobacion > 0 ? "Requieren revisión de la gerencia" : "Todo al día");
            indPorRecibir.Actualizar(ind.OrdenesPorRecibir.ToString(), "Enviadas o recibidas en parte");
            indStock.Actualizar(ind.ProductosBajoMinimo.ToString(), ind.ProductosBajoMinimo > 0 ? "Conviene generar una orden" : "Stock en orden");
            indDeuda.Actualizar(Tema.Moneda(ind.DeudaProveedores), "Saldo total de cuentas corrientes");
            grilla.Rows.Clear();
            foreach (Auditoria a in ind.UltimasAcciones)
                grilla.Rows.Add(a.FechaHora.ToString("dd/MM HH:mm"), a.Usuario.NombreUsuario, a.Accion, a.Detalle);
            grilla.ClearSelection();
        }
    }
}
