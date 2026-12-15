namespace ERPyME.Dominio.Estados
{
    public class EstadoRecibidaParcial : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "RECIBIDA_PARCIAL"; }

        public override bool PuedeRecibir() { return true; }                          // RN14

        public override void Recibir(OrdenCompra oc)                                  // RN16
        {
            if (!oc.TienePendientes()) oc.CambiarEstado(new EstadoRecibida());
        }

        public override void Cerrar(OrdenCompra oc, string motivo)                    // RN17
        {
            ValidarMotivo(motivo);
            oc.Motivo = motivo;
            oc.CambiarEstado(new EstadoCerrada());
        }
    }
}
