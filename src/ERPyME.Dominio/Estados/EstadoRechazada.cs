namespace ERPyME.Dominio.Estados
{
    /// <summary>Estado final: no admite operaciones.</summary>
    public class EstadoRechazada : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "RECHAZADA"; }
    }
}
