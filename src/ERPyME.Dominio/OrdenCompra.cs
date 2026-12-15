using System;
using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio.Estados;

namespace ERPyME.Dominio
{
    public class OrdenCompra
    {
        public int IdOrdenCompra { get; set; }
        public string Numero { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.Today;
        public DateTime? FechaEntregaEsperada { get; set; }
        public decimal Total { get; set; }
        public string Motivo { get; set; }
        public string Observaciones { get; set; }
        public Proveedor Proveedor { get; set; }
        public Usuario Emisor { get; set; }
        public Usuario Aprobador { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public EstadoOrdenCompra Estado { get; set; } = new EstadoBorrador();
        public List<DetalleOrdenCompra> Detalles { get; set; } = new List<DetalleOrdenCompra>();
        public List<Recepcion> Recepciones { get; set; } = new List<Recepcion>();

        public void AgregarDetalle(DetalleOrdenCompra detalle)
        {
            if (Detalles.Any(d => d.Producto.IdProducto == detalle.Producto.IdProducto))
                throw new ReglaNegocioException("El producto " + detalle.Producto.Nombre + " ya está en la orden.");
            detalle.OrdenCompra = this;
            Detalles.Add(detalle);
            CalcularTotal();
        }

        public decimal CalcularTotal()
        {
            Total = Detalles.Sum(d => d.CalcularSubtotal());
            return Total;
        }

        public bool RequiereAprobacion(decimal montoLimite)                       // RN13
        {
            return CalcularTotal() > montoLimite;
        }

        public bool PuedeRecibir()                                                // RN14
        {
            return Estado.PuedeRecibir();
        }

        public List<DetalleOrdenCompra> ObtenerDetallesPendientes()
        {
            return Detalles.Where(d => d.ObtenerPendiente() > 0).ToList();
        }

        public bool TienePendientes()
        {
            return ObtenerDetallesPendientes().Count > 0;
        }

        public DetalleOrdenCompra BuscarDetalle(int idDetalle)
        {
            DetalleOrdenCompra detalle = Detalles.FirstOrDefault(d => d.IdDetalle == idDetalle);
            if (detalle == null)
                throw new ReglaNegocioException("El ítem " + idDetalle + " no pertenece a la orden " + Numero + ".");
            return detalle;
        }

        public void ActualizarEstadoPorRecepcion()                                // RN16 (patrón State)
        {
            Estado.Recibir(this);
        }

        public void CambiarEstado(EstadoOrdenCompra nuevo)
        {
            Estado = nuevo;
        }

        public override string ToString()
        {
            return Numero + (Proveedor != null ? " · " + Proveedor.Nombre : "");
        }

        /// <summary>Porcentaje de unidades recibidas sobre las pedidas (para mostrar en pantalla).</summary>
        public int PorcentajeRecibido
        {
            get
            {
                int pedidas = Detalles.Sum(d => d.CantidadPedida);
                return pedidas == 0 ? 0 : (int)Math.Round(100m * Detalles.Sum(d => d.CantidadRecibida) / pedidas);
            }
        }
    }
}
