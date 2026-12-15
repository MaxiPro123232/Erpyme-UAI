using System;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    /// <summary>Métodos de ayuda para leer columnas y cargar parámetros con valores nulos.</summary>
    internal static class Utilidades
    {
        public static string Texto(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v == DBNull.Value ? null : Convert.ToString(v);
        }
        /// <summary>La consulta trae la columna (para mapear desde consultas que no la incluyen).</summary>
        public static bool TieneColumna(this SqlDataReader r, string columna)
        {
            for (int i = 0; i < r.FieldCount; i++)
                if (string.Equals(r.GetName(i), columna, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }


        public static int Entero(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        public static decimal Decimal(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        public static bool Booleano(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v != DBNull.Value && Convert.ToBoolean(v);
        }

        public static DateTime Fecha(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(v);
        }

        public static DateTime? FechaNula(this SqlDataReader r, string columna)
        {
            object v = r[columna];
            return v == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(v);
        }

        public static void Parametro(this SqlCommand cmd, string nombre, object valor)
        {
            cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        }

        public static int Escalar(this SqlCommand cmd)
        {
            object v = cmd.ExecuteScalar();
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /// <summary>Genera el próximo número correlativo con el formato PREFIJO-0000.</summary>
        public static string ProximoNumero(string tabla, string prefijo)
        {
            string sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(numero, " + (prefijo.Length + 2) + ", 10) AS INT)), 0) + 1 FROM " + tabla
                       + " WHERE numero LIKE '" + prefijo + "-%'";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                return prefijo + "-" + cmd.Escalar().ToString("0000");
            }
        }
    }
}
