namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla rubros.</summary>
    public class Rubro
    {
        public int IdRubro { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; } = true;
    }
}
