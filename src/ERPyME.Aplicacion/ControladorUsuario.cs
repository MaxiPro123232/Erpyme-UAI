using System.Collections.Generic;
using System.Linq;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Gestionar usuarios, grupos y permisos (seguridad).</summary>
    public class ControladorUsuario
    {
        public UsuarioRepository UsuarioRepository = new UsuarioRepository();
        public GrupoRepository GrupoRepository = new GrupoRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<Usuario> Listar(string texto, bool? activos = null)
        {
            return UsuarioRepository.Listar(texto, activos);
        }

        public Usuario Obtener(int idUsuario)
        {
            return idUsuario == 0 ? new Usuario { Estado = true } : UsuarioRepository.ObtenerPorId(idUsuario);
        }

        public List<Grupo> Grupos()
        {
            return GrupoRepository.Listar();
        }

        public List<Permiso> Permisos()
        {
            return GrupoRepository.ListarPermisos();
        }

        /// <summary>
        /// Guarda el usuario. En el alta la clave es obligatoria; en la modificación, si viene vacía, se conserva.
        /// Dar de alta requiere SEGURIDAD.AGREGAR; cambiar datos, clave o estado, SEGURIDAD.MODIFICAR; y cambiar grupos
        /// y permisos individuales, SEGURIDAD.PERMISOS (sin ese permiso se conservan los que tenía).
        /// </summary>
        public void Guardar(Usuario usuario, string clave)
        {
            Sesion sesion = Sesion.ObtenerInstancia();
            bool esAlta = usuario.IdUsuario == 0;
            bool puedeAsignar = sesion.TienePermiso(CatalogoPermisos.SeguridadPermisos);
            if (esAlta) sesion.Exigir(CatalogoPermisos.SeguridadAgregar);
            else
            {
                if (!sesion.TienePermiso(CatalogoPermisos.SeguridadModificar) && !puedeAsignar)
                    sesion.Exigir(CatalogoPermisos.SeguridadModificar);
                Usuario guardado = UsuarioRepository.ObtenerPorId(usuario.IdUsuario);
                if (!sesion.TienePermiso(CatalogoPermisos.SeguridadModificar))
                {
                    // solo puede tocar los accesos: los datos quedan como estaban
                    usuario.NombreUsuario = guardado.NombreUsuario;
                    usuario.Nombre = guardado.Nombre;
                    usuario.Apellido = guardado.Apellido;
                    usuario.Email = guardado.Email;
                    usuario.Estado = guardado.Estado;
                    clave = null;
                }
                if (!puedeAsignar)
                {
                    usuario.Grupos = guardado.Grupos;
                    usuario.Permisos = guardado.Permisos;
                }
            }
            usuario.Validar();
            if (puedeAsignar) usuario.ValidarAccesos();
            usuario.Permisos = usuario.Permisos.GroupBy(p => p.IdPermiso).Select(x => x.First()).ToList();
            if (esAlta || !string.IsNullOrEmpty(clave))
            {
                Usuario.ValidarClave(clave);
                if (!esAlta && UsuarioRepository.ObtenerPorId(usuario.IdUsuario).ClaveHash == ControladorSeguridad.CalcularHash(clave))
                    throw new ReglaNegocioException("La clave nueva tiene que ser distinta de la anterior.");
                usuario.ClaveHash = ControladorSeguridad.CalcularHash(clave);
            }
            else
            {
                usuario.ClaveHash = null;
            }
            Usuario actual = Sesion.ObtenerInstancia().ObtenerUsuario();
            Operacion.EnTransaccion("guardar el usuario", () =>
            {
                if (UsuarioRepository.Existe("usuario", usuario.NombreUsuario, usuario.IdUsuario))
                    throw new ReglaNegocioException("Ya existe el usuario " + usuario.NombreUsuario + ".");
                if (UsuarioRepository.Existe("email", usuario.Email, usuario.IdUsuario))
                    throw new ReglaNegocioException("Ya existe un usuario con el email " + usuario.Email + ".");
                if (usuario.IdUsuario == actual.IdUsuario && !usuario.Estado)
                    throw new ReglaNegocioException("No podés desactivar tu propio usuario.");
                if (!esAlta && (!usuario.Estado || !usuario.EsAdministrador)
                    && UsuarioRepository.ObtenerPorId(usuario.IdUsuario).EsAdministrador
                    && UsuarioRepository.OtrosAdministradoresActivos(usuario.IdUsuario) == 0)
                    throw new ReglaNegocioException("Debe quedar al menos un administrador activo en el sistema.");
                UsuarioRepository.Guardar(usuario);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de usuario" : "Modificar usuario",
                    usuario.NombreUsuario + " - grupos: " + string.Join(", ", usuario.Grupos.Select(g => g.Nombre))
                    + (usuario.Permisos.Count == 0 ? "" : " - permisos individuales: " + string.Join(", ", usuario.Permisos.Select(p => p.Codigo))),
                    actual));
            });
        }

        public void GuardarGrupo(Grupo grupo)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.SeguridadGrupos);
            grupo.Validar();
            if (grupo.Codigo == "ADMIN" && !grupo.Estado)
                throw new ReglaNegocioException("El grupo de administradores no puede desactivarse.");
            Operacion.EnTransaccion("guardar el grupo", () =>
            {
                if (GrupoRepository.ExisteCodigo(grupo.Codigo, grupo.IdGrupo))
                    throw new ReglaNegocioException("Ya existe un grupo con el código " + grupo.Codigo + ".");
                bool esAlta = grupo.IdGrupo == 0;
                GrupoRepository.Guardar(grupo);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de grupo" : "Modificar grupo",
                    grupo.Nombre + " - permisos: " + string.Join(", ", grupo.Permisos.Select(p => p.Codigo))
                    + (grupo.Subgrupos.Count == 0 ? "" : " - incluye los grupos: " + string.Join(", ", grupo.Subgrupos.Select(s => s.Nombre))),
                    Sesion.ObtenerInstancia().ObtenerUsuario()));
            });
        }

        /// <summary>Cambio de clave del usuario de la sesión (requiere la clave actual).</summary>
        public void CambiarMiClave(string claveActual, string claveNueva, string repeticion)
        {
            Usuario u = Sesion.ObtenerInstancia().ObtenerUsuario();
            Usuario guardado = UsuarioRepository.ObtenerPorId(u.IdUsuario);
            if (guardado.ClaveHash != ControladorSeguridad.CalcularHash(claveActual ?? ""))
                throw new ReglaNegocioException("La clave actual no es correcta.");
            if (claveNueva != repeticion) throw new ReglaNegocioException("La clave nueva y su repetición no coinciden.");
            Usuario.ValidarClave(claveNueva);
            if (claveNueva == claveActual) throw new ReglaNegocioException("La clave nueva tiene que ser distinta de la anterior.");
            Operacion.EnTransaccion("cambiar la clave", () =>
            {
                UsuarioRepository.CambiarClave(u.IdUsuario, ControladorSeguridad.CalcularHash(claveNueva));
                AuditoriaRepository.Guardar(new Auditoria("Cambiar clave", "Cambio de clave de " + u.NombreUsuario, u));
            });
        }
    }
}
