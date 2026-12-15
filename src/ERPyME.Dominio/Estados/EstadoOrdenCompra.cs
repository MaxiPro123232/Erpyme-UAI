using System;

namespace ERPyME.Dominio.Estados
{
    /// <summary>Patrón State: cada estado define qué operaciones admite la orden de compra.</summary>
    public abstract class EstadoOrdenCompra
    {
        public abstract string ObtenerNombre();

        public virtual void Confirmar(OrdenCompra oc, decimal montoLimite) { NoPermitido("confirmar"); }
        public virtual void Aprobar(OrdenCompra oc, Usuario aprobador) { NoPermitido("aprobar"); }
        public virtual void Rechazar(OrdenCompra oc, string motivo) { NoPermitido("rechazar"); }
        public virtual void Enviar(OrdenCompra oc) { NoPermitido("enviar"); }
        public virtual void Recibir(OrdenCompra oc) { NoPermitido("recibir"); }
        public virtual void Cerrar(OrdenCompra oc, string motivo) { NoPermitido("cerrar"); }
        public virtual void Anular(OrdenCompra oc, string motivo) { NoPermitido("anular"); }

        public virtual bool PuedeRecibir()
        {
            return false;
        }

        protected void NoPermitido(string operacion)
        {
            throw new ReglaNegocioException("No se puede " + operacion + " una orden en estado " + ObtenerNombre() + ".");
        }

        protected void ValidarMotivo(string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new ReglaNegocioException("Debe indicar el motivo.");
        }

        protected void AnularConMotivo(OrdenCompra oc, string motivo)               // RN17
        {
            if (oc.Recepciones.Count > 0)
                throw new ReglaNegocioException("La orden tiene recepciones registradas y no puede anularse (RN17).");
            ValidarMotivo(motivo);
            oc.Motivo = motivo;
            oc.CambiarEstado(new EstadoAnulada());
        }

        /// <summary>Reconstruye el estado a partir del valor guardado en la base de datos.</summary>
        public static EstadoOrdenCompra DesdeNombre(string nombre)
        {
            switch (nombre)
            {
                case "BORRADOR": return new EstadoBorrador();
                case "PENDIENTE_APROBACION": return new EstadoPendienteAprobacion();
                case "APROBADA": return new EstadoAprobada();
                case "RECHAZADA": return new EstadoRechazada();
                case "ENVIADA": return new EstadoEnviada();
                case "RECIBIDA_PARCIAL": return new EstadoRecibidaParcial();
                case "RECIBIDA": return new EstadoRecibida();
                case "CERRADA": return new EstadoCerrada();
                case "ANULADA": return new EstadoAnulada();
                default: throw new ArgumentException("Estado desconocido: " + nombre);
            }
        }

        public override string ToString()
        {
            return ObtenerNombre();
        }
    }
}
