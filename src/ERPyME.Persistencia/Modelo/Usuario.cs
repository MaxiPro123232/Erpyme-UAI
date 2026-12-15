namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla usuarios. La columna "usuario" se mapea a NombreUsuario.</summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string ClaveHash { get; set; }
        public bool Estado { get; set; } = true;
    }
}
