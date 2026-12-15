namespace ERPyME.Dominio
{
    public class Rubro
    {
        public int IdRubro { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; } = true;

        public void Validar()
        {
            Codigo = (Codigo ?? "").Trim().ToUpper();
            Nombre = (Nombre ?? "").Trim();
            if (Codigo.Length == 0) throw new ReglaNegocioException("El código del rubro es obligatorio.");
            if (Codigo.Length > 20) throw new ReglaNegocioException("El código del rubro no puede superar los 20 caracteres.");
            if (Nombre.Length == 0) throw new ReglaNegocioException("El nombre del rubro es obligatorio.");
            if (Nombre.Length > 100) throw new ReglaNegocioException("El nombre del rubro no puede superar los 100 caracteres.");
            if (Descripcion != null && Descripcion.Length > 255) throw new ReglaNegocioException("La descripción no puede superar los 255 caracteres.");
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
