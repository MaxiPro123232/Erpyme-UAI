using ERPyME.Dominio;

namespace ERPyME.Aplicacion
{
    /// <summary>Patrón Singleton: única sesión del usuario autenticado.</summary>
    public class Sesion
    {
        private static Sesion instancia;
        public Usuario Usuario { get; set; }

        /// <summary>Identificador de la sesión en la auditoría de sesiones (auditoria_sesiones); 0 si no hay sesión.</summary>
        public int IdSesionAuditoria { get; set; }

        private Sesion() { }

        /// <summary>Instancia única, de solo lectura: cualquier clase puede leerla, pero solo esta clase la crea.</summary>
        public static Sesion Instancia
        {
            get { return ObtenerInstancia(); }
        }

        public static Sesion ObtenerInstancia()
        {
            if (instancia == null) instancia = new Sesion();
            return instancia;
        }

        public Usuario ObtenerUsuario()
        {
            if (Usuario == null) throw new ReglaNegocioException("No hay una sesión iniciada.");
            return Usuario;
        }

        public bool TienePermiso(string codigo)
        {
            return Usuario != null && Usuario.TienePermiso(codigo);
        }

        /// <summary>
        /// Controla que el usuario de la sesión tenga el permiso (acción o módulo) antes de una operación; si no lo tiene,
        /// lanza una excepción con un mensaje claro. Las pantallas ya ocultan lo que no se puede hacer: esto protege igual
        /// la operación aunque se llegue a ella por otro camino.
        /// </summary>
        public void Exigir(string codigo)
        {
            if (!TienePermiso(codigo))
                throw new ReglaNegocioException("No tenés permiso para esta acción (" + CatalogoPermisos.Describir(codigo)
                    + "). Pedile a un administrador que te lo habilite.");
        }

        public void CerrarSesion()
        {
            Usuario = null;
            IdSesionAuditoria = 0;
        }
    }
}
