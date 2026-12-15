using System;

namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla recepciones.</summary>
    public class Recepcion
    {
        public int IdRecepcion { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroRemito { get; set; }
        public string TipoComprobante { get; set; }
        public string NumeroComprobante { get; set; }
        public decimal Importe { get; set; }
        public string Observaciones { get; set; }
        public int IdOrdenCompra { get; set; }
        public int IdUsuario { get; set; }
    }
}
