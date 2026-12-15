using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Confirmación de la recepción: estado de la orden, stock actualizado y cuenta corriente (prototipo 34).</summary>
    public partial class PantallaRecepcionRegistrada : DialogoBase
    {
        public PantallaRecepcionRegistrada(Recepcion rec, Dictionary<int, int> stockAntes)
        {
            InitializeComponent();
            string estado = rec.OrdenCompra.Estado.ObtenerNombre();
            Text = Titulo = "Recepción " + rec.Numero + " registrada";
            Subtitulo = Tema.Fecha(rec.Fecha) + " · Remito " + rec.NumeroRemito + " · " + rec.ComprobanteCompleto;

            exito.Detalle = "Orden " + rec.OrdenCompra.Numero + " → " + Tema.EtiquetaEstado(estado);
            exito.ColorDetalle = Tema.ColorEstado(estado);

            Grillas.Preparar(grilla);
            foreach (DetalleRecepcion d in rec.Detalles)
            {
                Producto p = d.DetalleOrden.Producto;
                int antes = stockAntes.ContainsKey(p.IdProducto) ? stockAntes[p.IdProducto] : p.StockActual - d.CantidadRecibida;
                int i = grilla.Rows.Add(p.Nombre, antes, "+" + d.CantidadRecibida, p.StockActual);
                grilla.Rows[i].Cells[colRecibido.Index].Style.ForeColor = Tema.VerdeOscuro;
                grilla.Rows[i].Cells[colAhora.Index].Style.Font = Tema.FuenteNegrita;
            }
            grilla.ClearSelection();
            Shown += (s, e) => grilla.ClearSelection();

            lblCuenta.Text = rec.Movimiento != null
                ? "Cuenta corriente de " + rec.OrdenCompra.Proveedor.Nombre + ": débito de " + Tema.Moneda(rec.Importe)
                  + " · saldo actual " + Tema.Moneda(rec.Movimiento.SaldoResultante)
                : "Sin comprobante: la deuda de " + Tema.Moneda(rec.Importe) + " se registrará al cargar la factura.";
        }
    }
}
