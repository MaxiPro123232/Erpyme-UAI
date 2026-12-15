using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Grupos compuestos (patrón Composite): crea la tabla grupo_subgrupo, para que un grupo pueda incluir otros grupos
    /// además de sus permisos. Si la base se creó con BD/01_Crear_Base.sql la tabla ya existe y no se vuelve a crear.
    /// </summary>
    public partial class GruposCompuestos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'grupo_subgrupo') IS NULL
BEGIN
    CREATE TABLE grupo_subgrupo (
        id_grupo    INT NOT NULL,
        id_subgrupo INT NOT NULL,
        CONSTRAINT PK_grupo_subgrupo PRIMARY KEY (id_grupo, id_subgrupo),
        CONSTRAINT CK_grupo_subgrupo_distinto CHECK (id_grupo <> id_subgrupo),
        CONSTRAINT FK_grupo_subgrupo_grupos_id_grupo FOREIGN KEY (id_grupo) REFERENCES grupos (id_grupo),
        CONSTRAINT FK_grupo_subgrupo_grupos_id_subgrupo FOREIGN KEY (id_subgrupo) REFERENCES grupos (id_grupo)
    );
    CREATE INDEX IX_grupo_subgrupo_id_subgrupo ON grupo_subgrupo (id_subgrupo);
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "grupo_subgrupo");
        }
    }
}
