using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Agrega el permiso PRODUCTOS (ABM de productos y rubros) para administradores y responsables de compras.
    /// No cambia el esquema. En una base nueva el permiso lo carga BD/02_Datos_Iniciales.sql.
    /// </summary>
    [DbContext(typeof(ERPyMEContext))]
    [Migration("20261202000100_PermisoProductos")]
    public partial class PermisoProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos) AND NOT EXISTS (SELECT 1 FROM permisos WHERE codigo = 'PRODUCTOS')
BEGIN
    INSERT INTO permisos (codigo, descripcion) VALUES ('PRODUCTOS', 'Gestionar productos y rubros');
    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON p.codigo = 'PRODUCTOS' WHERE g.codigo IN ('ADMIN', 'COMPRAS');
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso WHERE p.codigo = 'PRODUCTOS';
DELETE FROM permisos WHERE codigo = 'PRODUCTOS';");
        }
    }
}
