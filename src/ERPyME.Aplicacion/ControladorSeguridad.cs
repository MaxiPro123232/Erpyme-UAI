using System;
using System.Security.Cryptography;
using System.Text;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Iniciar y cerrar sesión (CU01). Cada ingreso, exitoso o fallido, queda en la auditoría de sesiones con el equipo y
    /// el motivo del rechazo; al cerrar se registra la hora de salida. El usuario autenticado se informa a la base
    /// (ConexionBD.EstablecerUsuario) para que los triggers de auditoría sepan quién opera (Anexo F).
    /// </summary>
    public class ControladorSeguridad
    {
        public UsuarioRepository UsuarioRepository = new UsuarioRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public Usuario IniciarSesion(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(clave))
                throw new ReglaNegocioException("Ingrese usuario y clave.");
            nombreUsuario = nombreUsuario.Trim();
            Usuario usuario = UsuarioRepository.ObtenerPorNombreUsuario(nombreUsuario);
            if (usuario == null || usuario.ClaveHash != CalcularHash(clave))
                Rechazar(usuario, nombreUsuario, "Usuario o clave incorrectos.");
            if (!usuario.Estado)
                Rechazar(usuario, nombreUsuario, "El usuario está inactivo.");

            Sesion sesion = Sesion.ObtenerInstancia();
            sesion.Usuario = usuario;
            sesion.IdSesionAuditoria = AuditoriaRepository.RegistrarInicioSesion(usuario.IdUsuario, usuario.NombreUsuario, Equipo(), true, null);
            ConexionBD.ObtenerInstancia().EstablecerUsuario(usuario.IdUsuario);
            AuditoriaRepository.Guardar(new Auditoria("Iniciar sesión", "Ingreso de " + usuario.NombreUsuario, usuario));
            return usuario;
        }

        /// <summary>Cierra la sesión: registra la hora de salida y limpia la sesión y el usuario informado a la base.</summary>
        public void CerrarSesion()
        {
            Sesion sesion = Sesion.ObtenerInstancia();
            try
            {
                if (sesion.IdSesionAuditoria != 0) AuditoriaRepository.RegistrarCierreSesion(sesion.IdSesionAuditoria);
            }
            catch (Exception)
            {
                // sin conexión con la base (por ejemplo, al salir después de restaurarla): la sesión queda sin cierre
            }
            finally
            {
                sesion.CerrarSesion();
                try { ConexionBD.ObtenerInstancia().EstablecerUsuario(null); } catch (Exception) { }
            }
        }

        /// <summary>Registra el intento fallido con su motivo y rechaza el ingreso.</summary>
        private void Rechazar(Usuario usuario, string nombreUsuario, string motivo)
        {
            AuditoriaRepository.RegistrarInicioSesion(usuario == null ? (int?)null : usuario.IdUsuario, nombreUsuario, Equipo(), false, motivo);
            throw new ReglaNegocioException(motivo);
        }

        private static string Equipo()
        {
            try { return Environment.MachineName; } catch (Exception) { return null; }
        }

        /// <summary>RNF15: las claves se guardan como hash SHA-256.</summary>
        public static string CalcularHash(string clave)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
    }
}
