namespace ERPyME.Dominio.Estados
{
    /// <summary>Estado final: no admite operaciones.</summary>
    public class EstadoCerrada : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "CERRADA"; }
    }
}
