/* =====================================================================
   ERPyME – Auditoría (Anexo F)
   - auditoria_cambios: trazabilidad campo por campo de la orden de compra y sus renglones (valor anterior y nuevo),
     cargada por los triggers TR_ordenes_compra_auditoria y TR_detalle_orden_compra_auditoria.
   - auditoria_sesiones: inicios y cierres de sesión, con los intentos fallidos y su motivo.
   - sp_reporte_trazabilidad_orden y sp_reporte_sesiones: reportes A1 y A2.
   Los triggers no conocen al usuario de la aplicación (todos los puestos usan la misma cadena de conexión): lo leen
   de SESSION_CONTEXT(N'id_usuario'), que ConexionBD informa con sp_set_session_context (EstablecerUsuario y
   AplicarContextoUsuario).
   El script se puede ejecutar más de una vez. La aplicación lo aplica sola con la migración AuditoriaYReportes;
   desde SQL Server Management Studio, ejecutarlo sobre la base ERPyME.
   ===================================================================== */

IF OBJECT_ID(N'auditoria_cambios') IS NULL
BEGIN
    CREATE TABLE auditoria_cambios (
        id_cambio      INT IDENTITY PRIMARY KEY,
        fecha_hora     DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
        id_usuario     INT            NULL REFERENCES usuarios(id_usuario),   -- usuario del sistema (SESSION_CONTEXT)
        usuario_bd     NVARCHAR(128)  NOT NULL DEFAULT SUSER_SNAME(),         -- login de SQL Server
        tabla          VARCHAR(50)    NOT NULL,
        id_registro    INT            NOT NULL,                               -- identificador de la orden de compra
        referencia     VARCHAR(200)   NOT NULL,                               -- "OC-0012" o "OC-0012 / Teclado USB"
        operacion      VARCHAR(12)    NOT NULL CHECK (operacion IN ('ALTA','MODIFICACION','BAJA')),
        campo          VARCHAR(50)    NOT NULL,
        valor_anterior NVARCHAR(400)  NULL,
        valor_nuevo    NVARCHAR(400)  NULL
    );
    CREATE INDEX IX_auditoria_cambios_registro ON auditoria_cambios (tabla, id_registro, fecha_hora);
END
GO

IF OBJECT_ID(N'auditoria_sesiones') IS NULL
BEGIN
    CREATE TABLE auditoria_sesiones (
        id_sesion    INT IDENTITY PRIMARY KEY,
        id_usuario   INT           NULL REFERENCES usuarios(id_usuario),     -- NULL si el usuario ingresado no existe
        usuario      VARCHAR(50)   NOT NULL,                                 -- lo que se escribió en el ingreso
        fecha_inicio DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        fecha_fin    DATETIME2     NULL,                                     -- NULL: sesión sin cierre o intento fallido
        equipo       VARCHAR(100)  NULL,
        resultado    VARCHAR(10)   NOT NULL CHECK (resultado IN ('EXITOSO','FALLIDO')),
        motivo       VARCHAR(200)  NULL
    );
    CREATE INDEX IX_auditoria_sesiones_fecha ON auditoria_sesiones (fecha_inicio);
END
GO

/* Trazabilidad de la orden de compra: una fila por cada campo que cambió (los que no cambiaron no se registran). */
CREATE OR ALTER TRIGGER TR_ordenes_compra_auditoria ON ordenes_compra
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    DECLARE @operacion VARCHAR(12) =
        CASE WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN 'MODIFICACION'
             WHEN EXISTS (SELECT 1 FROM inserted) THEN 'ALTA'
             ELSE 'BAJA' END;
    DECLARE @id_usuario INT = TRY_CAST(SESSION_CONTEXT(N'id_usuario') AS INT);

    INSERT INTO auditoria_cambios (id_usuario, tabla, id_registro, referencia, operacion, campo, valor_anterior, valor_nuevo)
    SELECT @id_usuario, 'ordenes_compra', COALESCE(i.id_orden_compra, d.id_orden_compra), COALESCE(i.numero, d.numero),
           @operacion, c.campo, c.anterior, c.nuevo
    FROM inserted i
    FULL OUTER JOIN deleted d ON d.id_orden_compra = i.id_orden_compra
    CROSS APPLY (VALUES
        ('estado',                 CONVERT(NVARCHAR(400), d.estado),                          CONVERT(NVARCHAR(400), i.estado)),
        ('total',                  CONVERT(NVARCHAR(400), d.total),                           CONVERT(NVARCHAR(400), i.total)),
        ('fecha_entrega_esperada', CONVERT(NVARCHAR(400), d.fecha_entrega_esperada, 103),     CONVERT(NVARCHAR(400), i.fecha_entrega_esperada, 103)),
        ('aprobador',              (SELECT CONVERT(NVARCHAR(400), u.usuario) FROM usuarios u WHERE u.id_usuario = d.id_usuario_aprobador),
                                   (SELECT CONVERT(NVARCHAR(400), u.usuario) FROM usuarios u WHERE u.id_usuario = i.id_usuario_aprobador)),
        ('motivo',                 CONVERT(NVARCHAR(400), d.motivo),                          CONVERT(NVARCHAR(400), i.motivo)),
        ('observaciones',          CONVERT(NVARCHAR(400), d.observaciones),                   CONVERT(NVARCHAR(400), i.observaciones))
    ) c (campo, anterior, nuevo)
    WHERE (c.anterior IS NULL AND c.nuevo IS NOT NULL)
       OR (c.anterior IS NOT NULL AND c.nuevo IS NULL)
       OR c.anterior <> c.nuevo;
END
GO

/* Trazabilidad de los renglones: cantidad pedida, cantidad recibida y precio unitario. */
CREATE OR ALTER TRIGGER TR_detalle_orden_compra_auditoria ON detalle_orden_compra
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    DECLARE @operacion VARCHAR(12) =
        CASE WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN 'MODIFICACION'
             WHEN EXISTS (SELECT 1 FROM inserted) THEN 'ALTA'
             ELSE 'BAJA' END;
    DECLARE @id_usuario INT = TRY_CAST(SESSION_CONTEXT(N'id_usuario') AS INT);

    INSERT INTO auditoria_cambios (id_usuario, tabla, id_registro, referencia, operacion, campo, valor_anterior, valor_nuevo)
    SELECT @id_usuario, 'detalle_orden_compra', oc.id_orden_compra, LEFT(oc.numero + ' / ' + p.nombre, 200),
           @operacion, c.campo, c.anterior, c.nuevo
    FROM inserted i
    FULL OUTER JOIN deleted d ON d.id_detalle_orden = i.id_detalle_orden
    JOIN ordenes_compra oc ON oc.id_orden_compra = COALESCE(i.id_orden_compra, d.id_orden_compra)
    JOIN productos p ON p.id_producto = COALESCE(i.id_producto, d.id_producto)
    CROSS APPLY (VALUES
        ('cantidad_pedida',   CONVERT(NVARCHAR(400), d.cantidad_pedida),   CONVERT(NVARCHAR(400), i.cantidad_pedida)),
        ('cantidad_recibida', CONVERT(NVARCHAR(400), d.cantidad_recibida), CONVERT(NVARCHAR(400), i.cantidad_recibida)),
        ('precio_unitario',   CONVERT(NVARCHAR(400), d.precio_unitario),   CONVERT(NVARCHAR(400), i.precio_unitario))
    ) c (campo, anterior, nuevo)
    WHERE (c.anterior IS NULL AND c.nuevo IS NOT NULL)
       OR (c.anterior IS NOT NULL AND c.nuevo IS NULL)
       OR c.anterior <> c.nuevo;
END
GO

/* A1 – Trazabilidad de una orden de compra: historia completa de la orden y sus renglones en orden cronológico. */
CREATE OR ALTER PROCEDURE sp_reporte_trazabilidad_orden
    @numero VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ac.fecha_hora                                 AS [Fecha y hora],
           ISNULL(u.usuario, CONVERT(VARCHAR(128), ac.usuario_bd)) AS [Usuario],
           ac.operacion                                  AS [Operación],
           ac.referencia                                 AS [Referencia],
           ac.campo                                      AS [Campo],
           ISNULL(ac.valor_anterior, N'—')               AS [Valor anterior],
           ISNULL(ac.valor_nuevo, N'—')                  AS [Valor nuevo]
    FROM auditoria_cambios ac
    LEFT JOIN usuarios u ON u.id_usuario = ac.id_usuario
    WHERE ac.referencia = @numero OR ac.referencia LIKE @numero + ' / %'
    ORDER BY ac.fecha_hora, ac.id_cambio;
END
GO

/* A2 – Inicios y cierres de sesión: detalle de cada sesión y resumen por usuario. */
CREATE OR ALTER PROCEDURE sp_reporte_sesiones
    @desde   DATE,
    @hasta   DATE,
    @usuario VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.usuario                                             AS [Usuario],
           s.fecha_inicio                                        AS [Inicio],
           s.fecha_fin                                           AS [Fin],
           DATEDIFF(MINUTE, s.fecha_inicio, s.fecha_fin)         AS [Minutos],
           ISNULL(s.equipo, '')                                  AS [Equipo],
           s.resultado                                           AS [Resultado],
           ISNULL(s.motivo, '')                                  AS [Motivo]
    FROM auditoria_sesiones s
    WHERE CAST(s.fecha_inicio AS DATE) BETWEEN @desde AND @hasta
      AND (@usuario IS NULL OR s.usuario = @usuario)
    ORDER BY s.fecha_inicio DESC;

    SELECT s.usuario                                                                     AS [Usuario],
           SUM(CASE WHEN s.resultado = 'EXITOSO' THEN 1 ELSE 0 END)                       AS [Ingresos],
           SUM(CASE WHEN s.resultado = 'FALLIDO' THEN 1 ELSE 0 END)                       AS [Intentos fallidos],
           SUM(CASE WHEN s.resultado = 'EXITOSO' AND s.fecha_fin IS NULL THEN 1 ELSE 0 END) AS [Sesiones sin cierre]
    FROM auditoria_sesiones s
    WHERE CAST(s.fecha_inicio AS DATE) BETWEEN @desde AND @hasta
      AND (@usuario IS NULL OR s.usuario = @usuario)
    GROUP BY s.usuario
    ORDER BY [Intentos fallidos] DESC, s.usuario;
END
GO
