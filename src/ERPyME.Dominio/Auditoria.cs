using System;

namespace ERPyME.Dominio
{
    public class Auditoria
    {
        public int IdAuditoria { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        public string Detalle { get; set; }
        public Usuario Usuario { get; set; }
        public OrdenCompra OrdenCompra { get; set; }
        public Recepcion Recepcion { get; set; }
        public PagoProveedor Pago { get; set; }
        public Venta Venta { get; set; }

        public Auditoria() { }

        public Auditoria(string accion, string detalle, Usuario usuario)
        {
            Accion = accion;
            Detalle = detalle;
            Usuario = usuario;
            FechaHora = DateTime.Now;
        }

        public string GenerarDetalle()
        {
            return FechaHora.ToString("dd/MM/yyyy HH:mm") + " - " + Usuario.NombreUsuario + " - " + Accion + ": " + Detalle;
        }
    }
}
