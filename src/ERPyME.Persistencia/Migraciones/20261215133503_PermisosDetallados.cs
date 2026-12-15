using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Permisos detallados por acción. Crea la tabla usuario_permiso (permisos individuales de cada usuario, además de
    /// los de sus grupos) y reemplaza los permisos por módulo (CLIENTES, VENTAS…) por permisos por acción
    /// (CLIENTES.VER, CLIENTES.AGREGAR…), según Dominio/CatalogoPermisos.cs. Cada grupo recibe las acciones equivalentes
    /// a lo que ya podía hacer, así nadie pierde ni gana permisos con la actualización. En una base nueva no hay nada
    /// que convertir: los permisos los carga BD/02_Datos_Iniciales.sql.
    /// </summary>
    public partial class PermisosDetallados : Migration
    {
        /// <summary>Todas las acciones del catálogo (código y descripción).</summary>
        private const string Acciones = @"
    ('PROVEEDORES.VER', 'Proveedores: Consultar'),
    ('PROVEEDORES.AGREGAR', 'Proveedores: Agregar'),
    ('PROVEEDORES.MODIFICAR', 'Proveedores: Modificar'),
    ('PROVEEDORES.DESACTIVAR', 'Proveedores: Activar / desactivar'),
    ('COMPRAS.VER', 'Órdenes de compra: Consultar'),
    ('COMPRAS.CREAR', 'Órdenes de compra: Crear y editar'),
    ('COMPRAS.APROBAR', 'Órdenes de compra: Aprobar / rechazar'),
    ('COMPRAS.ENVIAR', 'Órdenes de compra: Enviar al proveedor'),
    ('COMPRAS.CERRAR', 'Órdenes de compra: Cerrar con faltante'),
    ('COMPRAS.ANULAR', 'Órdenes de compra: Anular'),
    ('RECEPCION.REGISTRAR', 'Recepción de mercadería: Registrar recepciones'),
    ('CTACTE_PROV.VER', 'Cuenta corriente de proveedores: Consultar'),
    ('CTACTE_PROV.PAGAR', 'Cuenta corriente de proveedores: Registrar pagos'),
    ('CTACTE_PROV.COMPROBANTES', 'Cuenta corriente de proveedores: Cargar comprobantes pendientes'),
    ('STOCK.VER', 'Stock: Consultar'),
    ('PRODUCTOS.VER', 'Productos y rubros: Consultar'),
    ('PRODUCTOS.AGREGAR', 'Productos y rubros: Agregar'),
    ('PRODUCTOS.MODIFICAR', 'Productos y rubros: Modificar'),
    ('PRODUCTOS.DESACTIVAR', 'Productos y rubros: Activar / desactivar'),
    ('PRODUCTOS.RUBROS', 'Productos y rubros: Gestionar rubros'),
    ('VENTAS.VER', 'Ventas: Consultar'),
    ('VENTAS.REGISTRAR', 'Ventas: Registrar ventas'),
    ('VENTAS.ANULAR', 'Ventas: Anular ventas'),
    ('VENTAS.EXPORTAR', 'Ventas: Exportar listado'),
    ('CLIENTES.VER', 'Clientes: Consultar'),
    ('CLIENTES.AGREGAR', 'Clientes: Agregar'),
    ('CLIENTES.MODIFICAR', 'Clientes: Modificar'),
    ('CLIENTES.DESACTIVAR', 'Clientes: Activar / desactivar'),
    ('CLIENTES.COBRAR', 'Clientes: Registrar cobros'),
    ('REPORTES.COMPRAS_PROV', 'Reportes: Compras por proveedor'),
    ('REPORTES.ORDENES', 'Reportes: Órdenes de compra'),
    ('REPORTES.VENTAS_CLI', 'Reportes: Ventas por cliente'),
    ('REPORTES.PRODUCTOS', 'Reportes: Productos más vendidos'),
    ('REPORTES.STOCK', 'Reportes: Stock valorizado'),
    ('REPORTES.SALDOS', 'Reportes: Saldos de cuentas corrientes'),
    ('REPORTES.EXPORTAR', 'Reportes: Exportar, imprimir y guardar gráficos'),
    ('SEGURIDAD.VER', 'Usuarios y permisos: Consultar'),
    ('SEGURIDAD.AGREGAR', 'Usuarios y permisos: Agregar usuarios'),
    ('SEGURIDAD.MODIFICAR', 'Usuarios y permisos: Modificar usuarios'),
    ('SEGURIDAD.PERMISOS', 'Usuarios y permisos: Asignar grupos y permisos'),
    ('SEGURIDAD.GRUPOS', 'Usuarios y permisos: Gestionar grupos'),
    ('AUDITORIA.VER', 'Auditoría: Consultar'),
    ('AUDITORIA.EXPORTAR', 'Auditoría: Exportar e imprimir'),
    ('BACKUP.VER', 'Backup: Consultar'),
    ('BACKUP.REALIZAR', 'Backup: Hacer backup ahora'),
    ('BACKUP.CONFIGURAR', 'Backup: Configurar el backup automático'),
    ('BACKUP.RESTAURAR', 'Backup: Restaurar un backup'),
    ('EMPRESA.VER', 'Datos de la empresa: Consultar'),
    ('EMPRESA.MODIFICAR', 'Datos de la empresa: Modificar')";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Si la base se creó con BD/01_Crear_Base.sql la tabla ya existe: solo se crea cuando falta
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'usuario_permiso') IS NULL
BEGIN
    CREATE TABLE usuario_permiso (
        id_usuario INT NOT NULL,
        id_permiso INT NOT NULL,
        CONSTRAINT PK_usuario_permiso PRIMARY KEY (id_usuario, id_permiso),
        CONSTRAINT FK_usuario_permiso_permisos_id_permiso FOREIGN KEY (id_permiso) REFERENCES permisos (id_permiso),
        CONSTRAINT FK_usuario_permiso_usuarios_id_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios (id_usuario)
    );
    CREATE INDEX IX_usuario_permiso_id_permiso ON usuario_permiso (id_permiso);
END");

            // Solo en bases con datos y que todavía tienen los permisos por módulo (códigos sin punto)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos) AND NOT EXISTS (SELECT 1 FROM permisos WHERE codigo LIKE '%.%')
BEGIN
    INSERT INTO permisos (codigo, descripcion) VALUES" + Acciones + @";

    -- Equivalencias: permiso viejo -> acciones nuevas (LIKE: 'MODULO.%' son todas las acciones del módulo)
    DECLARE @mapa TABLE (viejo VARCHAR(50), nuevo VARCHAR(50));
    INSERT INTO @mapa (viejo, nuevo) VALUES
    ('PROVEEDORES', 'PROVEEDORES.%'),
    ('COMPRAS', 'COMPRAS.VER'), ('COMPRAS', 'COMPRAS.CREAR'), ('COMPRAS', 'COMPRAS.ENVIAR'),
    ('COMPRAS', 'COMPRAS.CERRAR'), ('COMPRAS', 'COMPRAS.ANULAR'),
    ('APROBAR_OC', 'COMPRAS.VER'), ('APROBAR_OC', 'COMPRAS.APROBAR'),
    ('RECEPCION', 'RECEPCION.%'),
    ('CTACTE_PROV', 'CTACTE_PROV.%'),
    ('STOCK', 'STOCK.%'),
    ('PRODUCTOS', 'PRODUCTOS.%'),
    ('VENTAS', 'VENTAS.%'), ('VENTAS', 'CLIENTES.%'),   -- antes Ventas también daba acceso a clientes y cobros
    ('CLIENTES', 'CLIENTES.%'),
    ('REPORTES', 'REPORTES.%'),
    ('SEGURIDAD', 'SEGURIDAD.%'),
    ('AUDITORIA', 'AUDITORIA.%'),
    ('BACKUP', 'BACKUP.%'),
    ('EMPRESA', 'EMPRESA.%');

    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT DISTINCT gp.id_grupo, n.id_permiso
    FROM grupo_permiso gp
    JOIN permisos v ON v.id_permiso = gp.id_permiso
    JOIN @mapa m ON m.viejo = v.codigo
    JOIN permisos n ON n.codigo LIKE m.nuevo AND n.codigo LIKE '%.%';

    DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso WHERE p.codigo NOT LIKE '%.%';
    DELETE FROM permisos WHERE codigo NOT LIKE '%.%';
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Vuelve a los permisos por módulo: un grupo recibe el módulo si tenía alguna de sus acciones
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM permisos WHERE codigo LIKE '%.%')
BEGIN
    INSERT INTO permisos (codigo, descripcion) VALUES
    ('PROVEEDORES', 'Gestionar proveedores'), ('COMPRAS', 'Gestionar órdenes de compra'),
    ('APROBAR_OC', 'Aprobar órdenes de compra'), ('RECEPCION', 'Registrar recepción de mercadería'),
    ('CTACTE_PROV', 'Gestionar cuenta corriente de proveedores'), ('STOCK', 'Consultar stock'),
    ('VENTAS', 'Registrar ventas'), ('CLIENTES', 'Gestionar clientes'), ('REPORTES', 'Generar reportes'),
    ('SEGURIDAD', 'Gestionar usuarios, grupos y permisos'), ('AUDITORIA', 'Consultar auditoría'),
    ('BACKUP', 'Realizar y configurar el backup de la base de datos'), ('PRODUCTOS', 'Gestionar productos y rubros'),
    ('EMPRESA', 'Configurar los datos de la empresa');

    INSERT INTO grupo_permiso (id_grupo, id_permiso)
    SELECT DISTINCT gp.id_grupo, v.id_permiso
    FROM grupo_permiso gp
    JOIN permisos n ON n.id_permiso = gp.id_permiso AND n.codigo LIKE '%.%'
    JOIN permisos v ON v.codigo = CASE WHEN n.codigo = 'COMPRAS.APROBAR' THEN 'APROBAR_OC'
                                       ELSE LEFT(n.codigo, CHARINDEX('.', n.codigo) - 1) END;

    DELETE gp FROM grupo_permiso gp JOIN permisos p ON p.id_permiso = gp.id_permiso WHERE p.codigo LIKE '%.%';
    DELETE up FROM usuario_permiso up;
    DELETE FROM permisos WHERE codigo LIKE '%.%';
END");

            migrationBuilder.DropTable(
                name: "usuario_permiso");
        }
    }
}
