namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla usuario_permiso: permisos asignados a un usuario en particular, además de los de sus grupos.</summary>
    public class UsuarioPermiso
    {
        public int IdUsuario { get; set; }
        public int IdPermiso { get; set; }
    }
}
