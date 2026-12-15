using System;
using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>Consultar la auditoría del sistema.</summary>
    public class ControladorAuditoria
    {
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();
        public UsuarioRepository UsuarioRepository = new UsuarioRepository();

        public List<Auditoria> Consultar(DateTime desde, DateTime hasta, int idUsuario, string texto)
        {
            if (desde.Date > hasta.Date) throw new ReglaNegocioException("La fecha desde no puede ser posterior a la fecha hasta.");
            return AuditoriaRepository.Listar(desde, hasta, idUsuario, texto, 2000);
        }

        public List<Usuario> Usuarios()
        {
            return UsuarioRepository.Listar(null);
        }
    }
}
