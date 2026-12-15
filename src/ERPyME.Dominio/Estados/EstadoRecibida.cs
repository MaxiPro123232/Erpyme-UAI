namespace ERPyME.Dominio.Estados
{
    /// <summary>Estado final: no admite operaciones.</summary>
    public class EstadoRecibida : EstadoOrdenCompra
    {
        public override string ObtenerNombre() { return "RECIBIDA"; }
    }
}
