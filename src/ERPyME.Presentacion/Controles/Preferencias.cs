using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Preferencias de la interfaz de cada usuario de Windows (por ejemplo, si el menú lateral está contraído).
    /// Se guardan en %LocalAppData%\ERPyME\preferencias.txt como líneas "clave=valor"; si no se pueden leer
    /// o guardar se usan los valores por defecto, sin molestar al usuario.
    /// </summary>
    public static class Preferencias
    {
        private static readonly string Archivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ERPyME", "preferencias.txt");

        public static bool LeerBool(string clave, bool porDefecto)
        {
            string valor;
            return Leer().TryGetValue(clave, out valor) ? valor == "1" : porDefecto;
        }

        public static void Guardar(string clave, bool valor)
        {
            try
            {
                Dictionary<string, string> datos = Leer();
                datos[clave] = valor ? "1" : "0";
                Directory.CreateDirectory(Path.GetDirectoryName(Archivo));
                File.WriteAllLines(Archivo, datos.Select(d => d.Key + "=" + d.Value));
            }
            catch (Exception) { /* sin permiso de escritura: la preferencia vale solo para esta sesión */ }
        }

        private static Dictionary<string, string> Leer()
        {
            Dictionary<string, string> datos = new Dictionary<string, string>();
            try
            {
                if (!File.Exists(Archivo)) return datos;
                foreach (string linea in File.ReadAllLines(Archivo))
                {
                    int i = linea.IndexOf('=');
                    if (i > 0) datos[linea.Substring(0, i).Trim()] = linea.Substring(i + 1).Trim();
                }
            }
            catch (Exception) { /* archivo dañado o sin permiso: valores por defecto */ }
            return datos;
        }
    }
}
