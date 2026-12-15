namespace ERPyME.Dominio.Estados
{
    public class EstadoEnviada : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "ENVIADA"; }

        public override bool PuedeRecibir() { return true; }                          // RN14

        public override void Recibir(OrdenCompra oc)                                  // RN16
        {
            oc.CambiarEstado(oc.TienePendientes()
                ? (EstadoOrdenCompra)new EstadoRecibidaParcial() : new EstadoRecibida());
        }

        public override void Anular(OrdenCompra oc, string motivo) { AnularConMotivo(oc, motivo); }
    }
}
