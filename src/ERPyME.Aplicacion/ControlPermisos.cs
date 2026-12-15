using System;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Controles de permisos comunes a los ABM (clientes, proveedores, productos): dar de alta exige la acción
    /// AGREGAR; cambiar datos, MODIFICAR; y activar o desactivar, DESACTIVAR.
    /// </summary>
    internal static class ControlPermisos
    {
        /// <summary>
        /// Controla el guardado de una entidad y devuelve la que corresponde guardar. Quien solo puede activar o desactivar
        /// (sin MODIFICAR) guarda la entidad tal como está en la base con el estado nuevo: así no puede cambiar nada más.
        /// En un alta, sin DESACTIVAR la entidad queda activa.
        /// </summary>
        public static T Abm<T>(T entidad, bool esAlta, string agregar, string modificar, string desactivar,
            Func<T> obtenerGuardada, Func<T, bool> estado, Action<T, bool> fijarEstado)
        {
            Sesion sesion = Sesion.ObtenerInstancia();
            if (esAlta)
            {
                sesion.Exigir(agregar);
                if (!estado(entidad) && !sesion.TienePermiso(desactivar)) fijarEstado(entidad, true);
                return entidad;
            }
            T guardada = obtenerGuardada();
            bool cambiaEstado = estado(guardada) != estado(entidad);
            if (cambiaEstado) sesion.Exigir(desactivar);
            if (sesion.TienePermiso(modificar)) return entidad;
            if (!cambiaEstado) sesion.Exigir(modificar);
            fijarEstado(guardada, estado(entidad));
            return guardada;
        }
    }
}
