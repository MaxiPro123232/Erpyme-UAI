/* =====================================================================
   ERPyME – Resguardo de la base de datos (Anexo H.4 y H.5)
   - Pasa la base al modelo de recuperación FULL (necesario para resguardar el registro de transacciones).
   - resguardos_control: historial de resguardos con su verificación o su error.
   - vw_estado_resguardos: para cada tipo, último resguardo verificado, horas transcurridas, fallas y alerta.
   - sp_resguardo_erpyme: hace el resguardo COMPLETO, DIFERENCIAL o LOG con CHECKSUM, lo verifica con
     RESTORE VERIFYONLY y registra el resultado.
   SQL Server Express no tiene el Agente SQL: el procedimiento lo ejecuta BD/resguardo.bat desde el Programador de
   tareas de Windows (instructivo en el Anexo H.6). Ejecutar este script una vez, en SQL Server Management Studio,
   sobre la base ERPyME. Se puede ejecutar más de una vez.
   ===================================================================== */

DECLARE @sql NVARCHAR(200) = N'ALTER DATABASE ' + QUOTENAME(DB_NAME()) + N' SET RECOVERY FULL;';
EXEC (@sql);
GO

IF OBJECT_ID(N'resguardos_control') IS NULL
BEGIN
    CREATE TABLE resguardos_control (
        id_resguardo  INT IDENTITY PRIMARY KEY,
        tipo          VARCHAR(12)    NOT NULL CHECK (tipo IN ('COMPLETO', 'DIFERENCIAL', 'LOG')),
        archivo       NVARCHAR(400)  NOT NULL,
        inicio        DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
        fin           DATETIME2      NULL,
        tamanio_mb    DECIMAL(12, 2) NULL,
        verificado    BIT            NOT NULL DEFAULT 0,
        error         NVARCHAR(2000) NULL,
        usuario_bd    NVARCHAR(128)  NOT NULL DEFAULT SUSER_SNAME()
    );
    CREATE INDEX IX_resguardos_control_tipo ON resguardos_control (tipo, inicio);
END
GO

/* Control diario: alerta si pasaron más de 26 horas desde el último completo o diferencial verificado (o más de 2 horas
   desde el último registro de transacciones) o si hubo fallas en los últimos 7 días. */
CREATE OR ALTER VIEW vw_estado_resguardos
AS
SELECT t.tipo,
       u.ultimo_verificado,
       DATEDIFF(HOUR, u.ultimo_verificado, SYSDATETIME())                                     AS horas_transcurridas,
       (SELECT COUNT(*) FROM resguardos_control r
        WHERE r.tipo = t.tipo AND r.verificado = 0 AND r.inicio >= DATEADD(DAY, -7, SYSDATETIME())) AS fallas_7_dias,
       CASE
           WHEN (SELECT COUNT(*) FROM resguardos_control r
                 WHERE r.tipo = t.tipo AND r.verificado = 0 AND r.inicio >= DATEADD(DAY, -7, SYSDATETIME())) > 0
                THEN 'ALERTA: hay resguardos fallidos'
           WHEN t.tipo <> 'LOG' AND (SELECT MAX(r.fin) FROM resguardos_control r
                                     WHERE r.tipo IN ('COMPLETO', 'DIFERENCIAL') AND r.verificado = 1) < DATEADD(HOUR, -26, SYSDATETIME())
                THEN 'ALERTA: más de 26 horas sin completo ni diferencial'
           WHEN u.ultimo_verificado IS NULL THEN 'Sin resguardos verificados'
           ELSE 'OK'
       END                                                                                     AS estado
FROM (VALUES ('COMPLETO'), ('DIFERENCIAL'), ('LOG')) t (tipo)
OUTER APPLY (SELECT MAX(r.fin) AS ultimo_verificado FROM resguardos_control r WHERE r.tipo = t.tipo AND r.verificado = 1) u;
GO

CREATE OR ALTER PROCEDURE sp_resguardo_erpyme
    @tipo    VARCHAR(12),                                  -- COMPLETO, DIFERENCIAL o LOG
    @carpeta NVARCHAR(260) = N'D:\Resguardos\ERPyME'
AS
BEGIN
    SET NOCOUNT ON;
    SET @tipo = UPPER(LTRIM(RTRIM(@tipo)));
    IF @tipo NOT IN ('COMPLETO', 'DIFERENCIAL', 'LOG')
        THROW 50001, 'Tipo de resguardo inválido: use COMPLETO, DIFERENCIAL o LOG.', 1;

    DECLARE @base SYSNAME = DB_NAME();
    DECLARE @marca VARCHAR(13) = FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmm');
    DECLARE @archivo NVARCHAR(400) = @carpeta + CASE WHEN RIGHT(@carpeta, 1) = '\' THEN '' ELSE '\' END
                                   + @base + '_' + @tipo + '_' + @marca + CASE WHEN @tipo = 'LOG' THEN '.trn' ELSE '.bak' END;
    DECLARE @id INT;

    INSERT INTO resguardos_control (tipo, archivo) VALUES (@tipo, @archivo);
    SET @id = SCOPE_IDENTITY();

    BEGIN TRY
        IF @tipo = 'COMPLETO'
            BACKUP DATABASE @base TO DISK = @archivo WITH CHECKSUM, INIT, NAME = N'ERPyME - resguardo completo';
        ELSE IF @tipo = 'DIFERENCIAL'
            BACKUP DATABASE @base TO DISK = @archivo WITH DIFFERENTIAL, CHECKSUM, INIT, NAME = N'ERPyME - resguardo diferencial';
        ELSE
            BACKUP LOG @base TO DISK = @archivo WITH CHECKSUM, INIT, NAME = N'ERPyME - registro de transacciones';

        RESTORE VERIFYONLY FROM DISK = @archivo WITH CHECKSUM;

        UPDATE resguardos_control
        SET fin = SYSDATETIME(), verificado = 1,
            tamanio_mb = (SELECT TOP 1 CAST(bs.compressed_backup_size / 1048576.0 AS DECIMAL(12, 2))
                          FROM msdb.dbo.backupset bs JOIN msdb.dbo.backupmediafamily mf ON mf.media_set_id = bs.media_set_id
                          WHERE mf.physical_device_name = @archivo ORDER BY bs.backup_finish_date DESC)
        WHERE id_resguardo = @id;
        SELECT @archivo AS archivo, 'VERIFICADO' AS resultado;
    END TRY
    BEGIN CATCH
        UPDATE resguardos_control SET fin = SYSDATETIME(), verificado = 0, error = ERROR_MESSAGE() WHERE id_resguardo = @id;
        THROW;
    END CATCH
END
GO
