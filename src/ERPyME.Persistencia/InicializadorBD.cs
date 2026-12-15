using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace ERPyME.Persistencia
{
    /// <summary>
    /// Crea la base de datos (si no existe) y aplica las migraciones pendientes de Entity Framework
    /// usando ConexionBD.CadenaConexion. Si la base queda vacía, carga los datos de prueba (BD/02_Datos_Iniciales.sql).
    /// </summary>
    public static class InicializadorBD
    {
        private const string RecursoDatosIniciales = "ERPyME.Persistencia.DatosIniciales.sql";

        public static void Inicializar()
        {
            using (ERPyMEContext db = new ERPyMEContext())
            {
                RegistrarBaseCreadaConScripts(db);
                db.Database.Migrate();
                if (!db.Usuarios.Any()) CargarDatosIniciales(db);
            }
        }

        /// <summary>
        /// Si la base ya fue creada antes con BD/01_Crear_Base.sql (sin EF), marca la migración inicial
        /// como aplicada para que Migrate() no intente volver a crear las tablas.
        /// </summary>
        private static void RegistrarBaseCreadaConScripts(ERPyMEContext db)
        {
            if (!db.Database.CanConnect()) return;   // la base no existe: Migrate() la crea
            if (db.Database.GetAppliedMigrations().Any()) return;
            int tablas = db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM sys.tables WHERE name = 'usuarios'").AsEnumerable().First();
            if (tablas == 0) return;

            string migracionInicial = db.Database.GetMigrations().First();
            db.Database.ExecuteSqlRaw(
                "IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL "
                + "CREATE TABLE [__EFMigrationsHistory] ([MigrationId] nvarchar(150) NOT NULL, [ProductVersion] nvarchar(32) NOT NULL, "
                + "CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId]));");
            db.Database.ExecuteSqlRaw(
                "INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES ({0}, {1})",
                migracionInicial, ProductInfo.GetVersion());
        }

        /// <summary>Ejecuta el script de datos de prueba (embebido en el ensamblado) dentro de una transacción.</summary>
        private static void CargarDatosIniciales(ERPyMEContext db)
        {
            string script;
            using (Stream recurso = typeof(InicializadorBD).Assembly.GetManifestResourceStream(RecursoDatosIniciales))
            using (StreamReader lector = new StreamReader(recurso))
            {
                script = lector.ReadToEnd();
            }

            // El script se escribió para SSMS: se quitan los USE (la base es la de la cadena de conexión) y se separa por GO
            script = Regex.Replace(script, @"^\s*USE\s+\S+\s*;?\s*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            IEnumerable<string> lotes = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
                                             .Where(l => !string.IsNullOrWhiteSpace(l));

            using (IDbContextTransaction transaccion = db.Database.BeginTransaction())
            {
                foreach (string lote in lotes)
                    db.Database.ExecuteSqlRaw(lote.Replace("{", "{{").Replace("}", "}}"));
                transaccion.Commit();
            }
        }
    }
}
