using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Agrega el permiso EMPRESA (configurar los datos de la empresa) para los administradores.
    /// No cambia el esquema. En una base nueva el permiso lo carga BD/02_Datos_Iniciales.sql.
    /// </summary>
    [DbContext(typeof(ERPyMEContext))]
    [Migration("20261207000100_PermisoEmpresa")]
    public partial class PermisoEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos) AND NOT EXISTS (SELECT 1 FROM permisos WHERE codigo = 'EMPRESA')
BEGIN
    INSERT INTO permisos (codigo, descripcion) VALUES ('EMPRESA', 'Configurar los datos de la empresa');
    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON p.codigo = 'EMPRESA' WHERE g.codigo = 'ADMIN';
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso WHERE p.codigo = 'EMPRESA';
DELETE FROM permisos WHERE codigo = 'EMPRESA';");
        }
    }
}
