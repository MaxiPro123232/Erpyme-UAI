namespace ERPyME.Dominio.Estados
{
    /// <summary>Estado final: no admite operaciones.</summary>
    public class EstadoAnulada : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "ANULADA"; }
    }
}
