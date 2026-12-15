namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla usuario_grupo (relación muchos a muchos).</summary>
    public class UsuarioGrupo
    {
        public int IdUsuario { get; set; }
        public int IdGrupo { get; set; }
    }
}
