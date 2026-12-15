using System;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    public class ParametroRepository
    {
        public decimal ObtenerDecimal(string clave, decimal valorPorDefecto)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT valor FROM parametros WHERE clave = @clave"))
            {
                cmd.Parametro("@clave", clave);
                object v = cmd.ExecuteScalar();
                decimal resultado;
                if (v != null && decimal.TryParse(v.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out resultado))
                    return resultado;
                return valorPorDefecto;
            }
        }

        public string ObtenerTexto(string clave, string valorPorDefecto)
        {
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando("SELECT valor FROM parametros WHERE clave = @clave"))
            {
                cmd.Parametro("@clave", clave);
                object v = cmd.ExecuteScalar();
                return v == null || v == DBNull.Value ? valorPorDefecto : v.ToString();
            }
        }

        /// <summary>Actualiza el valor del parámetro; si todavía no existe, lo crea con la descripción indicada.</summary>
        public void Guardar(string clave, string valor, string descripcion)
        {
            string sql = "UPDATE parametros SET valor = @valor WHERE clave = @clave; "
                       + "IF @@ROWCOUNT = 0 INSERT INTO parametros (clave, valor, descripcion) VALUES (@clave, @valor, @descripcion);";
            using (SqlCommand cmd = ConexionBD.ObtenerInstancia().CrearComando(sql))
            {
                cmd.Parametro("@clave", clave);
                cmd.Parametro("@valor", valor);
                cmd.Parametro("@descripcion", descripcion);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
