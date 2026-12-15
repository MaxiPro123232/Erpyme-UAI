using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Agrega el permiso BACKUP (realizar y configurar el backup de la base) y se lo asigna a los administradores.
    /// No cambia el esquema. En una base nueva la tabla permisos todavía está vacía y el permiso lo carga
    /// BD/02_Datos_Iniciales.sql; en una base existente se inserta acá.
    /// </summary>
    [DbContext(typeof(ERPyMEContext))]
    [Migration("20261202000000_PermisoBackup")]
    public partial class PermisoBackup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos) AND NOT EXISTS (SELECT 1 FROM permisos WHERE codigo = 'BACKUP')
BEGIN
    INSERT INTO permisos (codigo, descripcion) VALUES ('BACKUP', 'Realizar y configurar el backup de la base de datos');
    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON p.codigo = 'BACKUP' WHERE g.codigo = 'ADMIN';
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso WHERE p.codigo = 'BACKUP';
DELETE FROM permisos WHERE codigo = 'BACKUP';");
        }
    }
}
