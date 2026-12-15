using System;

namespace ERPyME.Dominio
{
    /// <summary>Archivo .bak generado por un backup de la base de datos.</summary>
    public class ArchivoBackup
    {
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public DateTime Fecha { get; set; }

        /// <summary>Tamaño en bytes (null si el archivo no se puede leer desde este equipo).</summary>
        public long? Tamano { get; set; }
    }
}
