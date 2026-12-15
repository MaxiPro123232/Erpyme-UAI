namespace ERPyME.Dominio.Estados
{
    public class EstadoAprobada : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "APROBADA"; }

        public override void Enviar(OrdenCompra oc) { oc.CambiarEstado(new EstadoEnviada()); }

        public override void Anular(OrdenCompra oc, string motivo) { AnularConMotivo(oc, motivo); }
    }
}
