namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla clientes (iteración 1).</summary>
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; } = true;
        public string CondicionIva { get; set; } = "Consumidor Final";
        public decimal PorcentajeDescuento { get; set; }
    }
}
