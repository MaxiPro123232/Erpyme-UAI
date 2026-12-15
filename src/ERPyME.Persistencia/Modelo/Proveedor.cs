namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla proveedores.</summary>
    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string CondicionIva { get; set; }
        public string CondicionPago { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; } = true;
    }
}
