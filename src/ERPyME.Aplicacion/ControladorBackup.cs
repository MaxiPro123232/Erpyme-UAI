using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>
    /// Backup de la base de datos: configuración, backup automático programado y backup manual.
    /// El backup corre en segundo plano y, al terminar, se registra la fecha del último backup, la auditoría
    /// y se borran los backups más viejos que exceden la cantidad a conservar.
    /// </summary>
    public class ControladorBackup
    {
        private const string ClaveAutomatico = "BACKUP_AUTOMATICO";
        private const string ClaveFrecuencia = "BACKUP_FRECUENCIA_HORAS";
        private const string ClaveCopias = "BACKUP_COPIAS";
        private const string ClaveCarpeta = "BACKUP_CARPETA";
        private const string ClaveUltimo = "BACKUP_ULTIMO";
        private const string FormatoFecha = "yyyy-MM-ddTHH:mm:ss";
        private const int LargoDetalleAuditoria = AuditoriaRepository.LargoDetalle;

        /// <summary>
        /// Acciones que cambian quién puede entrar al sistema y con qué permisos. Si hubo alguna desde el último backup,
        /// el backup automático no espera a que se cumpla la frecuencia: se hace en los próximos minutos.
        /// </summary>
        private static readonly string[] AccionesDeSeguridad =
            { "Alta de usuario", "Modificar usuario", "Alta de grupo", "Modificar grupo", "Cambiar clave" };

        public ParametroRepository ParametroRepository = new ParametroRepository();
        public UsuarioRepository UsuarioRepository = new UsuarioRepository();
        public BackupRepository BackupRepository = new BackupRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        private static bool enCurso;

        /// <summary>Hay un backup ejecutándose (manual o automático). Se comparte entre todas las pantallas.</summary>
        public static bool EnCurso
        {
            get { return enCurso; }
            private set
            {
                enCurso = value;
                EstadoCambiado?.Invoke(null, EventArgs.Empty);
            }
        }

        /// <summary>La operación en curso es una restauración (no un backup).</summary>
        public static bool Restaurando { get; private set; }

        /// <summary>Se dispara (en el hilo de la pantalla) cuando un backup o una restauración empieza o termina.</summary>
        public static event EventHandler EstadoCambiado;

        /// <summary>Carpeta que se usa si no se configuró otra: C:\ERPyME\Backups (en la unidad de Windows).</summary>
        public static string CarpetaPorDefecto
        {
            get { return Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "ERPyME", "Backups"); }
        }

        public ConfiguracionBackup ObtenerConfiguracion()
        {
            ConfiguracionBackup c = new ConfiguracionBackup
            {
                Automatico = ParametroRepository.ObtenerTexto(ClaveAutomatico, "1") != "0",
                FrecuenciaHoras = (int)ParametroRepository.ObtenerDecimal(ClaveFrecuencia, 24),
                CopiasAConservar = (int)ParametroRepository.ObtenerDecimal(ClaveCopias, 10)
            };
            string carpeta = ParametroRepository.ObtenerTexto(ClaveCarpeta, null);
            c.Carpeta = string.IsNullOrWhiteSpace(carpeta) ? CarpetaPorDefecto : carpeta;
            DateTime ultimo;
            if (DateTime.TryParseExact(ParametroRepository.ObtenerTexto(ClaveUltimo, null), FormatoFecha,
                                       CultureInfo.InvariantCulture, DateTimeStyles.None, out ultimo))
                c.UltimoBackup = ultimo;
            return c;
        }

        public void GuardarConfiguracion(ConfiguracionBackup c)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.BackupConfigurar);
            c.Validar();
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            Operacion.EnTransaccion("guardar la configuración del backup", () =>
            {
                ParametroRepository.Guardar(ClaveAutomatico, c.Automatico ? "1" : "0", "Hacer backups automáticos de la base de datos (1 = sí, 0 = no)");
                ParametroRepository.Guardar(ClaveFrecuencia, c.FrecuenciaHoras.ToString(CultureInfo.InvariantCulture), "Cada cuántas horas se hace el backup automático");
                ParametroRepository.Guardar(ClaveCopias, c.CopiasAConservar.ToString(CultureInfo.InvariantCulture), "Cantidad de backups que se conservan en la carpeta");
                ParametroRepository.Guardar(ClaveCarpeta, c.Carpeta, "Carpeta del servidor de base de datos donde se guardan los backups");
                AuditoriaRepository.Guardar(new Auditoria("Configurar backup",
                    Recortar((c.Automatico ? "Automático cada " + c.FrecuenciaHoras + " h" : "Automático desactivado")
                             + ", conservar " + c.CopiasAConservar + ", carpeta " + c.Carpeta), usuario));
            });
        }

        /// <summary>Indica si ya pasó el tiempo configurado desde el último backup y no hay otro en curso.</summary>
        public bool CorrespondeBackupAutomatico()
        {
            if (EnCurso) return false;
            ConfiguracionBackup c = ObtenerConfiguracion();
            return c.CorrespondeBackup(DateTime.Now) || (c.Automatico && HayCambiosDeSeguridadSinRespaldar(c));
        }

        /// <summary>Hubo altas o cambios de usuarios, grupos o claves después del último backup (todavía no están respaldados).</summary>
        public bool HayCambiosDeSeguridadSinRespaldar()
        {
            return HayCambiosDeSeguridadSinRespaldar(ObtenerConfiguracion());
        }

        private bool HayCambiosDeSeguridadSinRespaldar(ConfiguracionBackup c)
        {
            return AuditoriaRepository.HuboCambiosDesde(c.UltimoBackup, AccionesDeSeguridad);
        }

        public List<ArchivoBackup> ListarBackups(string carpeta)
        {
            return BackupRepository.Listar(carpeta);
        }

        /// <summary>
        /// Hace el backup en segundo plano (la pantalla sigue respondiendo mientras tanto). Debe llamarse desde
        /// el hilo de la pantalla: al terminar continúa en ese hilo y usa la conexión compartida para registrar.
        /// </summary>
        public async Task<ArchivoBackup> RealizarBackupAsync(bool automatico)
        {
            if (!automatico) Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.BackupRealizar);
            if (EnCurso) throw new ReglaNegocioException("Ya se está haciendo un backup o una restauración. Esperá a que termine.");
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            string accion = !automatico ? "Backup manual"
                : !ObtenerConfiguracion().CorrespondeBackup(DateTime.Now) && HayCambiosDeSeguridadSinRespaldar()
                    ? "Backup automático por cambios de usuarios"
                    : "Backup automático";
            EnCurso = true;
            try
            {
                return await HacerYRegistrarBackup(accion, usuario, true);
            }
            catch (Exception ex)
            {
                RegistrarError(accion, ex, usuario);
                throw;
            }
            finally
            {
                EnCurso = false;
            }
        }

        /// <summary>
        /// Reemplaza la base de datos con el backup indicado. Antes verifica el archivo y hace un backup del estado
        /// actual (para poder volver atrás). Todos los usuarios conectados quedan desconectados; al terminar, la
        /// conexión de este equipo se reinicia y hay que volver a iniciar sesión.
        /// Devuelve el backup previo que se hizo por seguridad.
        /// </summary>
        public async Task<ArchivoBackup> RestaurarAsync(ArchivoBackup archivo)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.BackupRestaurar);
            if (EnCurso) throw new ReglaNegocioException("Ya se está haciendo un backup o una restauración. Esperá a que termine.");
            Usuario usuario = Sesion.ObtenerInstancia().ObtenerUsuario();
            Restaurando = true;
            EnCurso = true;
            bool restaurada = false;
            try
            {
                string baseDelArchivo = await Task.Run(() => BackupRepository.Verificar(archivo.Ruta));
                if (!string.Equals(baseDelArchivo, BackupRepository.NombreBase(), StringComparison.OrdinalIgnoreCase))
                    throw new ReglaNegocioException("El archivo es un backup de la base " + baseDelArchivo + ", no de "
                        + BackupRepository.NombreBase() + ".");

                // Copia del estado actual; no se borran backups viejos para no eliminar el que se va a restaurar
                ArchivoBackup previo = await HacerYRegistrarBackup("Backup antes de restaurar", usuario, false);

                try { await Task.Run(() => BackupRepository.Restaurar(archivo.Ruta)); }
                finally { ConexionBD.ObtenerInstancia().Reiniciar(); }
                restaurada = true;

                // La base ahora tiene los datos del backup: se registra la restauración y el backup previo
                try
                {
                    ParametroRepository.Guardar(ClaveUltimo, previo.Fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture), "Fecha y hora del último backup realizado");
                }
                catch (Exception) { /* la restauración ya se hizo; la fecha se corrige con el próximo backup */ }
                RegistrarRestauracion(archivo, previo, usuario);
                return previo;
            }
            catch (Exception ex)
            {
                if (!restaurada) RegistrarError("Restaurar backup", ex, usuario);
                throw;
            }
            finally
            {
                Restaurando = false;
                EnCurso = false;
            }
        }

        /// <summary>
        /// Audita la restauración en la base ya restaurada. Las auditorías posteriores al backup (incluido el
        /// "Backup antes de restaurar") se reemplazaron junto con la base, así que se resumen en el detalle. Si el usuario
        /// que restauró se creó después del backup ya no existe: se registra a nombre de un administrador activo,
        /// aclarando quién lo hizo, para que la restauración nunca quede sin auditar.
        /// </summary>
        private void RegistrarRestauracion(ArchivoBackup archivo, ArchivoBackup previo, Usuario usuario)
        {
            try
            {
                Usuario autor = usuario;
                string aclaracion = "";
                Usuario enBackup = UsuarioRepository.ObtenerPorNombreUsuario(usuario.NombreUsuario);
                if (enBackup != null) autor = enBackup;
                else
                {
                    autor = UsuarioRepository.Listar(null, true).OrderBy(u => u.IdUsuario).FirstOrDefault(u => u.Grupos.Any(g => g.Codigo == "ADMIN"))
                         ?? UsuarioRepository.Listar(null, null).First();
                    aclaracion = " - restauró " + usuario.NombreUsuario + ", que no existe en el backup (se registra a nombre de "
                               + autor.NombreUsuario + ")";
                }
                AuditoriaRepository.Guardar(new Auditoria("Restaurar backup",
                    Recortar(archivo.Nombre + " (estado anterior guardado en " + previo.Nombre
                             + "; los movimientos y auditorías posteriores a " + archivo.Fecha.ToString("dd/MM/yyyy HH:mm")
                             + " quedaron solo en ese backup)" + aclaracion), autor));
            }
            catch (Exception) { /* la restauración ya se hizo; si la base no responde no se puede auditar */ }
        }

        /// <summary>Hace el backup en segundo plano y, al terminar, registra la fecha, la auditoría y (si corresponde) borra los viejos.</summary>
        private async Task<ArchivoBackup> HacerYRegistrarBackup(string accion, Usuario usuario, bool borrarViejos)
        {
            ConfiguracionBackup c = ObtenerConfiguracion();
            DateTime inicio = DateTime.Now;
            string ruta = Path.Combine(c.Carpeta, BackupRepository.NombreArchivo(inicio));
            // Dos backups en el mismo segundo (por ejemplo, restaurar uno recién hecho) pisarían el archivo: WITH INIT
            // reemplazaría el backup que se va a restaurar por el estado actual.
            while (File.Exists(ruta))
            {
                inicio = inicio.AddSeconds(1);
                ruta = Path.Combine(c.Carpeta, BackupRepository.NombreArchivo(inicio));
            }
            try { Directory.CreateDirectory(c.Carpeta); }
            catch (Exception) { /* si es una carpeta del servidor que no se ve desde acá, SQL Server informa el error */ }

            await Task.Run(() => BackupRepository.Realizar(ruta, "ERPyME - " + accion));

            ArchivoBackup archivo = BackupRepository.Obtener(ruta, inicio);
            Operacion.EnTransaccion("registrar el backup", () =>
            {
                ParametroRepository.Guardar(ClaveUltimo, inicio.ToString(FormatoFecha, CultureInfo.InvariantCulture), "Fecha y hora del último backup realizado");
                AuditoriaRepository.Guardar(new Auditoria(accion, Recortar(ruta + DescribirTamano(archivo.Tamano)), usuario));
            });
            if (borrarViejos) EliminarBackupsViejos(c);
            return archivo;
        }

        /// <summary>Deja en la carpeta solo los últimos N backups hechos por el sistema; los demás archivos no se tocan.</summary>
        private void EliminarBackupsViejos(ConfiguracionBackup c)
        {
            List<ArchivoBackup> archivos;
            try { archivos = BackupRepository.Listar(c.Carpeta); }
            catch (Exception) { return; }   // carpeta del servidor que no se puede leer desde este equipo
            foreach (ArchivoBackup viejo in archivos.Skip(c.CopiasAConservar))
            {
                try { BackupRepository.Eliminar(viejo.Ruta); }
                catch (Exception) { /* si está en uso o sin permiso se intenta en el próximo backup */ }
            }
        }

        private void RegistrarError(string accion, Exception ex, Usuario usuario)
        {
            try
            {
                AuditoriaRepository.Guardar(new Auditoria(accion + " fallido", Recortar(ex.Message), usuario));
            }
            catch (Exception) { /* si la base no responde tampoco se puede auditar; el error se informa igual */ }
        }

        private static string DescribirTamano(long? bytes)
        {
            if (!bytes.HasValue) return "";
            return " (" + (bytes.Value / 1048576m).ToString("0.0", CultureInfo.GetCultureInfo("es-AR")) + " MB)";
        }

        /// <summary>Deja el texto en una sola línea y lo acorta al largo de auditorias.detalle.</summary>
        private static string Recortar(string texto)
        {
            texto = texto.Replace("\r", "").Replace("\n\n", " ").Replace("\n", " ");
            return texto.Length <= LargoDetalleAuditoria ? texto : texto.Substring(0, LargoDetalleAuditoria - 3) + "...";
        }
    }
}
