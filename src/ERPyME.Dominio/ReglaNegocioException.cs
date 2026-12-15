using System;

namespace ERPyME.Dominio
{
    /// <summary>Error que se produce cuando no se cumple una regla de negocio.</summary>
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }
}
