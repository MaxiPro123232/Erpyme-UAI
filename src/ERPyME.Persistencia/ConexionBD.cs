using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPyME.Persistencia
{
    /// <summary>Patrón Singleton: conexión única a la base de datos y manejo de transacciones.</summary>
    public class ConexionBD
    {
        private static ConexionBD instancia;
        private SqlConnection conexion;
        private SqlTransaction transaccion;
        private bool baseInicializada;
        private int? idUsuarioSesion;

        /// <summary>
        /// Cadena de conexión. Por defecto usa SQL Server Express local con autenticación de Windows.
        /// Modificarla aquí si la instancia tiene otro nombre (por ejemplo "Server=localhost;...").
        /// </summary>
        public static string CadenaConexion { get; set; } =
            @"Server=.\SQLEXPRESS;Database=ERPyME;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        private ConexionBD() { }

        /// <summary>Instancia única, de solo lectura: cualquier clase puede leerla, pero solo esta clase la crea.</summary>
        public static ConexionBD Instancia
        {
            get { return ObtenerInstancia(); }
        }

        public static ConexionBD ObtenerInstancia()
        {
            if (instancia == null) instancia = new ConexionBD();
            return instancia;
        }

        public SqlConnection ObtenerConexion()
        {
            if (conexion == null) conexion = new SqlConnection(CadenaConexion);
            if (conexion.State != ConnectionState.Open)
            {
                if (conexion.State != ConnectionState.Closed) conexion.Close();
                conexion.Open();
                AplicarContextoUsuario();   // cada conexión nueva (o reabierta) tiene que volver a recibir el usuario
            }
            return conexion;
        }

        /// <summary>
        /// Informa a la base qué usuario del sistema opera (null al cerrar la sesión). Los triggers de auditoría lo leen con
        /// SESSION_CONTEXT(N'id_usuario'), porque todos los puestos se conectan con la misma cadena de conexión (Anexo F.3).
        /// </summary>
        public void EstablecerUsuario(int? idUsuario)
        {
            idUsuarioSesion = idUsuario;
            if (conexion != null && conexion.State == ConnectionState.Open) AplicarContextoUsuario();
        }

        /// <summary>Envía el usuario de la sesión a la conexión abierta con sp_set_session_context.</summary>
        private void AplicarContextoUsuario()
        {
            using (SqlCommand cmd = conexion.CreateCommand())
            {
                cmd.CommandText = "EXEC sp_set_session_context @key = N'id_usuario', @value = @id";
                cmd.Transaction = transaccion;
                cmd.Parametro("@id", idUsuarioSesion);
                cmd.ExecuteNonQuery();
            }
        }

        public void IniciarTransaccion()
        {
            if (transaccion != null) throw new InvalidOperationException("Ya hay una transacción en curso.");
            transaccion = ObtenerConexion().BeginTransaction();
        }

        public void ConfirmarTransaccion()
        {
            if (transaccion == null) return;
            transaccion.Commit();
            transaccion.Dispose();
            transaccion = null;
        }

        public void RevertirTransaccion()
        {
            if (transaccion == null) return;
            try { transaccion.Rollback(); }
            catch (Exception) { /* la conexión pudo haberse cerrado; no hay nada que revertir */ }
            transaccion.Dispose();
            transaccion = null;
        }

        /// <summary>
        /// Descarta la conexión actual y las del pool (por ejemplo, después de restaurar la base, cuando SQL Server
        /// las cortó). La próxima operación abre una conexión nueva y el próximo inicio de sesión vuelve a revisar
        /// las migraciones, por si el backup restaurado era de una versión anterior.
        /// </summary>
        public void Reiniciar()
        {
            try { if (transaccion != null) transaccion.Dispose(); } catch (Exception) { }
            transaccion = null;
            try { if (conexion != null) conexion.Dispose(); } catch (Exception) { }
            conexion = null;
            baseInicializada = false;
            SqlConnection.ClearAllPools();
        }

        /// <summary>Crea un comando asociado a la conexión y, si existe, a la transacción en curso.</summary>
        public SqlCommand CrearComando(string sql)
        {
            SqlCommand cmd = ObtenerConexion().CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = transaccion;
            return cmd;
        }

        /// <summary>
        /// Verifica que se pueda abrir la conexión (se usa al iniciar la aplicación).
        /// La primera vez crea la base o le aplica las migraciones pendientes (InicializadorBD).
        /// </summary>
        public bool ProbarConexion(out string error)
        {
            try
            {
                if (!baseInicializada)
                {
                    InicializadorBD.Inicializar();
                    baseInicializada = true;
                }
                ObtenerConexion();
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                conexion = null;
                return false;
            }
        }
    }
}
