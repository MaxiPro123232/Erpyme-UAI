/* =====================================================================
   ERPyME – Plantilla de restauración (Anexo H.7)
   Secuencia: cola del registro -> completo -> diferencial -> registros de transacciones en orden -> en línea.
   Antes de ejecutar:
     1. Avisar a los usuarios y cerrar ERPyME en todos los puestos.
     2. Identificar en resguardos_control (o en la carpeta de resguardos) el último COMPLETO, el último DIFERENCIAL
        posterior a ese completo y todos los LOG posteriores al diferencial, en orden.
     3. Reemplazar abajo los nombres de archivo por los identificados (si el disco local se perdió, copiarlos del NAS
        o de la nube). Ejecutar desde la base master, paso por paso.
   ===================================================================== */
USE master;
GO

/* ---------- Paso 1: cola del registro (solo si la base todavía responde) ----------
   Guarda las últimas transacciones que todavía no estaban resguardadas y deja la base en estado de restauración. */
BACKUP LOG ERPyME
    TO DISK = N'D:\Resguardos\ERPyME\ERPyME_COLA_aaaammdd_hhmm.trn'
    WITH NO_TRUNCATE, NORECOVERY, CHECKSUM;
GO

/* ---------- Paso 2: último completo (queda en espera, sin poner en línea) ---------- */
RESTORE DATABASE ERPyME
    FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_COMPLETO_aaaammdd_hhmm.bak'
    WITH NORECOVERY, REPLACE, CHECKSUM, STATS = 10;
GO

/* ---------- Paso 3: último diferencial posterior al completo ---------- */
RESTORE DATABASE ERPyME
    FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_DIFERENCIAL_aaaammdd_hhmm.bak'
    WITH NORECOVERY, CHECKSUM, STATS = 10;
GO

/* ---------- Paso 4: registros de transacciones posteriores al diferencial, en orden ----------
   Repetir una sentencia por archivo. El último lleva la cola del registro del paso 1 (si se hizo). */
RESTORE LOG ERPyME FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_LOG_aaaammdd_hhmm.trn' WITH NORECOVERY, CHECKSUM;
RESTORE LOG ERPyME FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_LOG_aaaammdd_hhmm.trn' WITH NORECOVERY, CHECKSUM;
RESTORE LOG ERPyME FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_COLA_aaaammdd_hhmm.trn' WITH NORECOVERY, CHECKSUM;
/* Para volver a un momento exacto (por ejemplo, antes de un error de carga), en el último registro que se aplica
   agregar STOPAT con la fecha y hora:
   RESTORE LOG ERPyME FROM DISK = N'...trn' WITH NORECOVERY, STOPAT = '2026-12-05T09:39:00';                      */
GO

/* ---------- Paso 5: poner la base en línea ---------- */
RESTORE DATABASE ERPyME WITH RECOVERY;
GO

/* ---------- Paso 6: verificación ---------- */
USE ERPyME;
GO
DBCC CHECKDB (ERPyME) WITH NO_INFOMSGS;
SELECT (SELECT COUNT(*) FROM ordenes_compra)                         AS ordenes_compra,
       (SELECT COUNT(*) FROM recepciones)                            AS recepciones,
       (SELECT MAX(fecha_hora) FROM auditorias)                      AS ultima_operacion;
GO

/* =====================================================================
   Prueba mensual de restauración (Anexo H.5): el primer lunes de cada mes se restaura el último completo en la base
   ERPyME_Prueba, sin tocar la base de producción. Los nombres lógicos de los archivos se consultan con
   RESTORE FILELISTONLY FROM DISK = N'...bak';  (por defecto ERPyME y ERPyME_log).
   ===================================================================== */
USE master;
GO
RESTORE DATABASE ERPyME_Prueba
    FROM DISK = N'D:\Resguardos\ERPyME\ERPyME_COMPLETO_aaaammdd_hhmm.bak'
    WITH MOVE N'ERPyME'     TO N'D:\Resguardos\Prueba\ERPyME_Prueba.mdf',
         MOVE N'ERPyME_log' TO N'D:\Resguardos\Prueba\ERPyME_Prueba_log.ldf',
         REPLACE, RECOVERY, CHECKSUM, STATS = 10;
GO
DBCC CHECKDB (ERPyME_Prueba) WITH NO_INFOMSGS;
/* Comparar con la base de producción y registrar el resultado en la hoja de control de resguardos */
SELECT 'Prueba' AS base,
       (SELECT COUNT(*) FROM ERPyME_Prueba.dbo.ordenes_compra)    AS ordenes_compra,
       (SELECT COUNT(*) FROM ERPyME_Prueba.dbo.recepciones)       AS recepciones,
       (SELECT MAX(fecha_hora) FROM ERPyME_Prueba.dbo.auditorias) AS ultima_operacion
UNION ALL
SELECT 'Producción',
       (SELECT COUNT(*) FROM ERPyME.dbo.ordenes_compra),
       (SELECT COUNT(*) FROM ERPyME.dbo.recepciones),
       (SELECT MAX(fecha_hora) FROM ERPyME.dbo.auditorias);
GO
