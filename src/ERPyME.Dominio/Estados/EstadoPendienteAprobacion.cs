using System;

namespace ERPyME.Dominio.Estados
{
    public class EstadoPendienteAprobacion : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "PENDIENTE_APROBACION"; }

        public override void Aprobar(OrdenCompra oc, Usuario aprobador)               // RN13
        {
            if (oc.Emisor != null && aprobador.IdUsuario == oc.Emisor.IdUsuario)
                throw new ReglaNegocioException("Quien emitió la orden no puede aprobarla (RN13).");
            oc.Aprobador = aprobador;
            oc.FechaAprobacion = DateTime.Now;
            oc.CambiarEstado(new EstadoAprobada());
        }

        public override void Rechazar(OrdenCompra oc, string motivo)
        {
            ValidarMotivo(motivo);
            oc.Motivo = motivo;
            oc.CambiarEstado(new EstadoRechazada());
        }

        public override void Anular(OrdenCompra oc, string motivo) { AnularConMotivo(oc, motivo); }
    }
}
