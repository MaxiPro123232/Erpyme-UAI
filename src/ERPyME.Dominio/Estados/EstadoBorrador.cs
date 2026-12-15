namespace ERPyME.Dominio.Estados
{
    public class EstadoBorrador : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "BORRADOR"; }

        public override void Confirmar(OrdenCompra oc, decimal montoLimite)
        {
            if (oc.Proveedor == null || !oc.Proveedor.EstaActivo())                 // RN10
                throw new ReglaNegocioException("El proveedor no está activo (RN10).");
            if (oc.Detalles.Count == 0)
                throw new ReglaNegocioException("La orden debe tener al menos un ítem.");
            foreach (DetalleOrdenCompra d in oc.Detalles)                             // RN12
                if (d.CantidadPedida <= 0 || d.PrecioUnitario <= 0)
                    throw new ReglaNegocioException("Cantidad y precio de " + d.Producto.Nombre + " deben ser mayores que cero (RN12).");
            if (oc.FechaEntregaEsperada.HasValue && oc.FechaEntregaEsperada.Value.Date < oc.FechaEmision.Date)
                throw new ReglaNegocioException("La fecha de entrega no puede ser anterior a la de emisión.");
            oc.CambiarEstado(oc.RequiereAprobacion(montoLimite)                       // RN13
                ? (EstadoOrdenCompra)new EstadoPendienteAprobacion() : new EstadoAprobada());
        }

        public override void Anular(OrdenCompra oc, string motivo) { AnularConMotivo(oc, motivo); }
    }
}
