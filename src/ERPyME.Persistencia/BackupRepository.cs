using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ERPyME.Dominio;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    /// <summary>
    /// Copias de seguridad de la base con BACKUP DATABASE. El archivo .bak lo escribe el servicio de SQL Server,
    /// por eso la carpeta tiene que existir en el equipo del servidor y el servicio tiene que poder escribir en ella.
    /// </summary>
    public class BackupRepository
    {
        private const string FormatoFechaArchivo = "yyyyMMdd_HHmmss";

        /// <summary>Nombre de la base de la cadena de conexión (se usa como prefijo de los archivos).</summary>
        public string NombreBase()
        {
            string nombre = new SqlConnectionStringBuilder(ConexionBD.CadenaConexion).InitialCatalog;
            return string.IsNullOrEmpty(nombre) ? "ERPyME" : nombre;
        }

        /// <summary>Nombre del archivo de un backup hecho en la fecha indicada, por ejemplo ERPyME_20261202_173000.bak.</summary>
        public string NombreArchivo(DateTime fecha)
        {
            return NombreBase() + "_" + fecha.ToString(FormatoFechaArchivo) + ".bak";
        }

        /// <summary>
        /// Hace un backup completo de la base en la ruta indicada. Usa una conexión propia (no la de ConexionBD)
        /// para poder ejecutarse en segundo plano sin interferir con la pantalla ni con una transacción en curso.
        /// </summary>
        public void Realizar(string ruta, string descripcion)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(ConexionBD.CadenaConexion))
                {
                    cn.Open();
                    using (SqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "DECLARE @base sysname = DB_NAME(); "
                                        + "BACKUP DATABASE @base TO DISK = @ruta WITH INIT, CHECKSUM, NAME = @nombre";
                        cmd.CommandTimeout = 0;   // una base grande puede tardar varios minutos
                        cmd.Parametro("@ruta", ruta);
                        cmd.Parametro("@nombre", descripcion);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                // 3201: SQL Server no pudo crear el archivo (la carpeta no existe en el servidor o no tiene permiso de escritura)
                SqlError errorArchivo = ex.Errors.Cast<SqlError>().FirstOrDefault(e => e.Number == 3201);
                if (errorArchivo != null)
                    throw new ReglaNegocioException("SQL Server no pudo crear el archivo de backup en " + Path.GetDirectoryName(ruta)
                        + ". Verificá que la carpeta exista en el equipo del servidor y que el servicio de SQL Server tenga permiso "
                        + "para escribir en ella.\n\nDetalle: " + errorArchivo.Message);
                throw new ApplicationException("No se pudo hacer el backup de la base de datos. " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Comprueba que el archivo sea un backup completo y sano (RESTORE VERIFYONLY con CHECKSUM)
        /// y devuelve el nombre de la base de la que se hizo.
        /// </summary>
        public string Verificar(string ruta)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(ConexionMaster()))
                {
                    cn.Open();
                    string baseDelArchivo = null;
                    int tipo = 0;
                    using (SqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "RESTORE HEADERONLY FROM DISK = @ruta";
                        cmd.CommandTimeout = 0;
                        cmd.Parametro("@ruta", ruta);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            if (r.Read())
                            {
                                baseDelArchivo = Convert.ToString(r["DatabaseName"]);
                                tipo = Convert.ToInt32(r["BackupType"]);
                            }
                    }
                    if (baseDelArchivo == null) throw new ReglaNegocioException("El archivo no contiene ningún backup.");
                    if (tipo != 1) throw new ReglaNegocioException("El archivo no es un backup completo de la base de datos.");
                    using (SqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "RESTORE VERIFYONLY FROM DISK = @ruta WITH CHECKSUM";
                        cmd.CommandTimeout = 0;
                        cmd.Parametro("@ruta", ruta);
                        cmd.ExecuteNonQuery();
                    }
                    return baseDelArchivo;
                }
            }
            catch (SqlException ex)
            {
                throw new ReglaNegocioException("El archivo " + Path.GetFileName(ruta) + " no se puede usar para restaurar: "
                    + "no es un backup válido, está dañado o SQL Server no puede leerlo.\n\nDetalle: " + ex.Errors[0].Message);
            }
        }

        /// <summary>
        /// Reemplaza la base de datos con el contenido del backup. Desconecta a todos los usuarios (SINGLE_USER con
        /// ROLLBACK IMMEDIATE), restaura y la vuelve a dejar en MULTI_USER aunque la restauración falle.
        /// </summary>
        public void Restaurar(string ruta)
        {
            const string sql =
                "DECLARE @sql nvarchar(400) = N'ALTER DATABASE ' + QUOTENAME(@base) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE'; "
              + "EXEC (@sql); "
              + "RESTORE DATABASE @base FROM DISK = @ruta WITH REPLACE, CHECKSUM; "
              + "SET @sql = N'ALTER DATABASE ' + QUOTENAME(@base) + N' SET MULTI_USER'; "
              + "EXEC (@sql);";
            using (SqlConnection cn = new SqlConnection(ConexionMaster()))
            {
                cn.Open();
                try
                {
                    using (SqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.CommandTimeout = 0;
                        cmd.Parametro("@base", NombreBase());
                        cmd.Parametro("@ruta", ruta);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    try
                    {
                        using (SqlCommand cmd = cn.CreateCommand())
                        {
                            cmd.CommandText = "DECLARE @sql nvarchar(400) = N'ALTER DATABASE ' + QUOTENAME(@base) + N' SET MULTI_USER'; EXEC (@sql);";
                            cmd.Parametro("@base", NombreBase());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (SqlException) { /* se informa el error original */ }
                    throw new ApplicationException("No se pudo restaurar la base de datos. " + ex.Errors[0].Message, ex);
                }
            }
        }

        /// <summary>Misma cadena de conexión pero sobre master y sin pool (la base a restaurar no puede estar en uso).</summary>
        private static string ConexionMaster()
        {
            SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(ConexionBD.CadenaConexion) { InitialCatalog = "master", Pooling = false };
            return b.ConnectionString;
        }

        /// <summary>Backups hechos por el sistema que hay en la carpeta, del más nuevo al más viejo.</summary>
        public List<ArchivoBackup> Listar(string carpeta)
        {
            DirectoryInfo directorio = new DirectoryInfo(carpeta);
            if (!directorio.Exists) return new List<ArchivoBackup>();
            Regex propios = new Regex("^" + Regex.Escape(NombreBase()) + @"_\d{8}_\d{6}\.bak$", RegexOptions.IgnoreCase);
            return directorio.GetFiles(NombreBase() + "_*.bak")
                             .Where(f => propios.IsMatch(f.Name))
                             .OrderByDescending(f => f.LastWriteTime)
                             .Select(f => new ArchivoBackup { Nombre = f.Name, Ruta = f.FullName, Fecha = f.LastWriteTime, Tamano = f.Length })
                             .ToList();
        }

        /// <summary>Datos del archivo recién creado (el tamaño queda vacío si no se puede leer desde este equipo).</summary>
        public ArchivoBackup Obtener(string ruta, DateTime fecha)
        {
            ArchivoBackup archivo = new ArchivoBackup { Nombre = Path.GetFileName(ruta), Ruta = ruta, Fecha = fecha };
            try
            {
                FileInfo info = new FileInfo(ruta);
                if (info.Exists) archivo.Tamano = info.Length;
            }
            catch (Exception) { /* la carpeta puede estar en otro equipo o sin permiso de lectura */ }
            return archivo;
        }

        public void Eliminar(string ruta)
        {
            File.Delete(ruta);
        }
    }
}
