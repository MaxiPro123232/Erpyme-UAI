using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Auditoría y reportes de compras (Anexos F y G). Ejecuta los scripts BD/03_Auditoria.sql (tablas
    /// auditoria_cambios y auditoria_sesiones, triggers de la orden de compra y procedimientos de los reportes A1 y A2)
    /// y BD/06_Reportes.sql (procedimientos de los reportes R1, R2 y R3), embebidos en el ensamblado. Los scripts se
    /// pueden ejecutar más de una vez, así que también sirven en bases creadas con los scripts SQL. Además agrega los
    /// permisos de los reportes nuevos y se los da a los grupos que ya veían el reporte de compras por proveedor.
    /// </summary>
    public partial class AuditoriaYReportes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (string lote in Lotes("ERPyME.Persistencia.Auditoria.sql").Concat(Lotes("ERPyME.Persistencia.Reportes.sql")))
                migrationBuilder.Sql(lote);

            // En una base nueva no hay permisos todavía: los carga BD/02_Datos_Iniciales.sql
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos)
BEGIN
    INSERT INTO permisos (codigo, descripcion)
    SELECT v.codigo, v.descripcion
    FROM (VALUES
        ('REPORTES.CUMPLIMIENTO', 'Reportes: Compras y cumplimiento por proveedor'),
        ('REPORTES.DEUDA', 'Reportes: Antigüedad de la deuda con proveedores'),
        ('REPORTES.REPOSICION', 'Reportes: Reposición sugerida'),
        ('REPORTES.SESIONES', 'Reportes: Inicios y cierres de sesión')) v (codigo, descripcion)
    WHERE NOT EXISTS (SELECT 1 FROM permisos p WHERE p.codigo = v.codigo);

    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT DISTINCT gp.id_grupo, n.id_permiso
    FROM grupo_permiso gp
    JOIN permisos v ON v.id_permiso = gp.id_permiso AND v.codigo = 'REPORTES.COMPRAS_PROV'
    JOIN permisos n ON n.codigo IN ('REPORTES.CUMPLIMIENTO', 'REPORTES.DEUDA', 'REPORTES.REPOSICION')
    WHERE NOT EXISTS (SELECT 1 FROM grupo_permiso x WHERE x.id_grupo = gp.id_grupo AND x.id_permiso = n.id_permiso);

    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT DISTINCT gp.id_grupo, n.id_permiso
    FROM grupo_permiso gp
    JOIN permisos v ON v.id_permiso = gp.id_permiso AND v.codigo = 'AUDITORIA.VER'
    JOIN permisos n ON n.codigo = 'REPORTES.SESIONES'
    WHERE NOT EXISTS (SELECT 1 FROM grupo_permiso x WHERE x.id_grupo = gp.id_grupo AND x.id_permiso = n.id_permiso);
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso
WHERE p.codigo IN ('REPORTES.CUMPLIMIENTO', 'REPORTES.DEUDA', 'REPORTES.REPOSICION', 'REPORTES.SESIONES');
DELETE up FROM usuario_permiso up JOIN permisos p ON p.id_permiso = up.id_permiso
WHERE p.codigo IN ('REPORTES.CUMPLIMIENTO', 'REPORTES.DEUDA', 'REPORTES.REPOSICION', 'REPORTES.SESIONES');
DELETE FROM permisos WHERE codigo IN ('REPORTES.CUMPLIMIENTO', 'REPORTES.DEUDA', 'REPORTES.REPOSICION', 'REPORTES.SESIONES');
DROP PROCEDURE IF EXISTS sp_reporte_compras_proveedor, sp_reporte_antiguedad_deuda, sp_reporte_reposicion,
                         sp_reporte_trazabilidad_orden, sp_reporte_sesiones;
DROP TRIGGER IF EXISTS TR_ordenes_compra_auditoria, TR_detalle_orden_compra_auditoria;
DROP TABLE IF EXISTS auditoria_cambios, auditoria_sesiones;");
        }

        /// <summary>Lee un script embebido y lo separa en lotes por las líneas GO (como SQL Server Management Studio).</summary>
        private static IEnumerable<string> Lotes(string recurso)
        {
            string script;
            using (Stream s = typeof(AuditoriaYReportes).Assembly.GetManifestResourceStream(recurso))
            using (StreamReader lector = new StreamReader(s))
                script = lector.ReadToEnd();
            return Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
                        .Where(l => !string.IsNullOrWhiteSpace(l) && Regex.IsMatch(l, @"^\s*[^/\s-]", RegexOptions.Multiline));
        }
    }
}
