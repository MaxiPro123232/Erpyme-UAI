using System;
using System.IO;

namespace ERPyME.Dominio
{
    /// <summary>Configuración del backup de la base de datos (se guarda en la tabla parametros).</summary>
    public class ConfiguracionBackup
    {
        /// <summary>parametros.valor es VARCHAR(100).</summary>
        public const int LargoMaximoCarpeta = 100;

        public bool Automatico { get; set; } = true;
        public int FrecuenciaHoras { get; set; } = 24;
        public int CopiasAConservar { get; set; } = 10;
        public string Carpeta { get; set; }
        public DateTime? UltimoBackup { get; set; }

        /// <summary>Momento en que corresponde el próximo backup automático (null si está desactivado).</summary>
        public DateTime? ProximoBackup
        {
            get
            {
                if (!Automatico) return null;
                return UltimoBackup.HasValue ? UltimoBackup.Value.AddHours(FrecuenciaHoras) : DateTime.Now;
            }
        }

        public bool CorrespondeBackup(DateTime ahora)
        {
            return Automatico && (!UltimoBackup.HasValue || ahora >= UltimoBackup.Value.AddHours(FrecuenciaHoras));
        }

        public void Validar()
        {
            if (FrecuenciaHoras < 1 || FrecuenciaHoras > 720)
                throw new ReglaNegocioException("La frecuencia del backup debe estar entre 1 hora y 30 días.");
            if (CopiasAConservar < 1 || CopiasAConservar > 365)
                throw new ReglaNegocioException("La cantidad de backups a conservar debe estar entre 1 y 365.");
            if (string.IsNullOrWhiteSpace(Carpeta))
                throw new ReglaNegocioException("Indicá la carpeta donde se guardan los backups.");
            Carpeta = Carpeta.Trim();
            if (Carpeta.Length > LargoMaximoCarpeta)
                throw new ReglaNegocioException("La ruta de la carpeta no puede superar los " + LargoMaximoCarpeta + " caracteres.");
            if (Carpeta.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || !Path.IsPathFullyQualified(Carpeta))
                throw new ReglaNegocioException("La carpeta debe ser una ruta completa, por ejemplo C:\\ERPyME\\Backups.");
        }
    }
}
