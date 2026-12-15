namespace ERPyME.Persistencia.Modelo
{
    /// <summary>Tabla grupo_subgrupo: grupos incluidos dentro de otro grupo (patrón Composite de permisos).</summary>
    public class GrupoSubgrupo
    {
        public int IdGrupo { get; set; }
        public int IdSubgrupo { get; set; }
    }
}
