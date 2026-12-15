/* =====================================================================
   ERPyME – Reportes del circuito de compras (Anexo G)
   R1 sp_reporte_compras_proveedor   Compras y cumplimiento por proveedor
   R2 sp_reporte_antiguedad_deuda    Antigüedad de la deuda con proveedores
   R3 sp_reporte_reposicion          Reposición sugerida
   La aplicación los crea sola con la migración AuditoriaYReportes y los usa desde la pantalla Reportes
   (ReporteRepository, creados por FabricaReportes). Se pueden ejecutar también desde SQL Server Management Studio.
   El script se puede ejecutar más de una vez.
   ===================================================================== */

/* R1 – Compras y cumplimiento por proveedor.
   Órdenes emitidas en el período (sin borradores, rechazadas ni anuladas). Una entrega es en término cuando la primera
   recepción de la orden llega hasta la fecha de entrega esperada (o, si la orden no la tiene, hasta la fecha de emisión
   más el plazo pactado con el proveedor). Una orden está cumplida cuando se recibió completa. */
CREATE OR ALTER PROCEDURE sp_reporte_compras_proveedor
    @desde DATE,
    @hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH oc AS (
        SELECT o.id_orden_compra, o.id_proveedor, o.fecha_emision, o.estado, pz.plazo,
               COALESCE(o.fecha_entrega_esperada, DATEADD(DAY, ISNULL(pz.plazo, 0), o.fecha_emision)) AS fecha_esperada,
               (SELECT MIN(r.fecha) FROM recepciones r WHERE r.id_orden_compra = o.id_orden_compra) AS primera_recepcion,
               (SELECT ISNULL(SUM(r.importe), 0) FROM recepciones r WHERE r.id_orden_compra = o.id_orden_compra) AS recibido
        FROM ordenes_compra o
        OUTER APPLY (SELECT MAX(pp.plazo_entrega_dias) AS plazo
                     FROM detalle_orden_compra d
                     JOIN producto_proveedor pp ON pp.id_producto = d.id_producto AND pp.id_proveedor = o.id_proveedor
                     WHERE d.id_orden_compra = o.id_orden_compra) pz
        WHERE o.fecha_emision BETWEEN @desde AND @hasta
          AND o.estado NOT IN ('BORRADOR', 'RECHAZADA', 'ANULADA')
    ),
    por_proveedor AS (
        SELECT id_proveedor,
               COUNT(*)                                                                    AS emitidas,
               SUM(recibido)                                                               AS recibido,
               SUM(CASE WHEN primera_recepcion IS NOT NULL THEN 1 ELSE 0 END)              AS con_recepcion,
               SUM(CASE WHEN primera_recepcion <= fecha_esperada THEN 1 ELSE 0 END)        AS en_termino,
               SUM(CASE WHEN estado = 'RECIBIDA' THEN 1 ELSE 0 END)                        AS cumplidas,
               AVG(CAST(DATEDIFF(DAY, fecha_emision, primera_recepcion) AS FLOAT))         AS plazo_real,
               AVG(CAST(plazo AS FLOAT))                                                   AS plazo_pactado
        FROM oc
        GROUP BY id_proveedor
    )
    SELECT p.nombre                                                                              AS [Proveedor],
           pp.emitidas                                                                           AS [OC emitidas],
           CAST(pp.recibido AS DECIMAL(12, 2))                                                   AS [Total recibido],
           ROUND(CAST(100.0 * pp.recibido / NULLIF(SUM(pp.recibido) OVER (), 0) AS FLOAT), 1)     AS [Participación (%)],
           ROUND(CAST(100.0 * pp.en_termino / NULLIF(pp.con_recepcion, 0) AS FLOAT), 1)           AS [Entregas en término (%)],
           ROUND(CAST(100.0 * pp.cumplidas / pp.emitidas AS FLOAT), 1)                           AS [Órdenes cumplidas (%)],
           ROUND(pp.plazo_real, 1)                                                               AS [Plazo real (días)],
           ROUND(pp.plazo_pactado, 1)                                                            AS [Plazo pactado (días)]
    FROM por_proveedor pp
    JOIN proveedores p ON p.id_proveedor = pp.id_proveedor
    ORDER BY pp.recibido DESC, p.nombre;
END
GO

/* R2 – Antigüedad de la deuda con proveedores a una fecha de corte.
   Cada débito (recepción con comprobante) se reparte en tramos de antigüedad; los pagos cancelan primero los
   comprobantes más antiguos (FIFO). El saldo anterior de la cuenta, si lo hay, se toma como el comprobante más antiguo.
   "Vencido" es lo que supera la condición de pago del proveedor (los días del texto "30 días"; "Contado" = 0 días)
   y "A pagar en 30 días" lo que vence hasta 30 días después de la fecha de corte (incluye lo vencido). */
CREATE OR ALTER PROCEDURE sp_reporte_antiguedad_deuda
    @fecha_corte DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH debitos AS (
        SELECT c.id_cuenta_proveedor, CAST(m.fecha AS DATE) AS fecha, m.importe, m.id_movimiento AS orden
        FROM movimientos_cuenta_proveedor m
        JOIN cuentas_corrientes_proveedor c ON c.id_cuenta_proveedor = m.id_cuenta_proveedor
        WHERE m.tipo = 'DEBITO' AND CAST(m.fecha AS DATE) <= @fecha_corte
        UNION ALL
        SELECT c.id_cuenta_proveedor,
               ISNULL(DATEADD(DAY, -1, (SELECT CAST(MIN(m.fecha) AS DATE) FROM movimientos_cuenta_proveedor m
                                         WHERE m.id_cuenta_proveedor = c.id_cuenta_proveedor)), @fecha_corte),
               c.saldo_anterior, 0
        FROM cuentas_corrientes_proveedor c
        WHERE c.saldo_anterior > 0
    ),
    creditos AS (
        SELECT m.id_cuenta_proveedor, SUM(m.importe) AS total
        FROM movimientos_cuenta_proveedor m
        WHERE m.tipo = 'CREDITO' AND CAST(m.fecha AS DATE) <= @fecha_corte
        GROUP BY m.id_cuenta_proveedor
    ),
    acumulado AS (
        SELECT d.id_cuenta_proveedor, d.fecha, d.importe, ISNULL(cr.total, 0) AS pagado,
               SUM(d.importe) OVER (PARTITION BY d.id_cuenta_proveedor ORDER BY d.fecha, d.orden
                                    ROWS UNBOUNDED PRECEDING) AS acumulado
        FROM debitos d
        LEFT JOIN creditos cr ON cr.id_cuenta_proveedor = d.id_cuenta_proveedor
    ),
    pendientes AS (
        SELECT a.id_cuenta_proveedor, a.fecha, DATEDIFF(DAY, a.fecha, @fecha_corte) AS dias,
               CASE WHEN a.acumulado <= a.pagado THEN 0
                    WHEN a.acumulado - a.importe >= a.pagado THEN a.importe
                    ELSE a.acumulado - a.pagado END AS pendiente
        FROM acumulado a
    )
    SELECT p.nombre                                                                         AS [Proveedor],
           ISNULL(p.condicion_pago, '')                                                     AS [Condición de pago],
           CAST(SUM(CASE WHEN x.dias <= 30 THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))               AS [0 a 30 días],
           CAST(SUM(CASE WHEN x.dias BETWEEN 31 AND 60 THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))   AS [31 a 60 días],
           CAST(SUM(CASE WHEN x.dias BETWEEN 61 AND 90 THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))   AS [61 a 90 días],
           CAST(SUM(CASE WHEN x.dias > 90 THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))                AS [Más de 90 días],
           CAST(SUM(CASE WHEN x.dias > cp.dias THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))           AS [Vencido],
           CAST(SUM(CASE WHEN DATEADD(DAY, cp.dias, x.fecha) <= DATEADD(DAY, 30, @fecha_corte)
                         THEN x.pendiente ELSE 0 END) AS DECIMAL(12, 2))                                 AS [A pagar en 30 días],
           CAST(SUM(x.pendiente) AS DECIMAL(12, 2))                                                      AS [Saldo]
    FROM pendientes x
    JOIN cuentas_corrientes_proveedor c ON c.id_cuenta_proveedor = x.id_cuenta_proveedor
    JOIN proveedores p ON p.id_proveedor = c.id_proveedor
    CROSS APPLY (SELECT ISNULL(TRY_CAST(LEFT(p.condicion_pago, PATINDEX('%[^0-9]%', p.condicion_pago + 'x') - 1) AS INT), 0) AS dias) cp
    GROUP BY p.nombre, p.condicion_pago
    HAVING SUM(x.pendiente) > 0
    ORDER BY [Vencido] DESC, [Saldo] DESC;
END
GO

/* R3 – Reposición sugerida.
   Productos activos por debajo del stock mínimo. Lo pendiente de recibir en órdenes abiertas (pendientes de aprobación,
   aprobadas, enviadas o recibidas en parte) cubre la reposición si alcanza el mínimo; si no, se sugiere pedir lo que
   falta para llegar al doble del mínimo al proveedor activo de menor costo (a igual costo, el de menor plazo). */
CREATE OR ALTER PROCEDURE sp_reporte_reposicion
AS
BEGIN
    SET NOCOUNT ON;
    WITH abiertas AS (
        SELECT d.id_producto, SUM(d.cantidad_pedida - d.cantidad_recibida) AS pendiente,
               STRING_AGG(CONVERT(VARCHAR(MAX), o.numero), ', ') WITHIN GROUP (ORDER BY o.numero) AS ordenes
        FROM detalle_orden_compra d
        JOIN ordenes_compra o ON o.id_orden_compra = d.id_orden_compra
        WHERE o.estado IN ('PENDIENTE_APROBACION', 'APROBADA', 'ENVIADA', 'RECIBIDA_PARCIAL')
          AND d.cantidad_pedida > d.cantidad_recibida
        GROUP BY d.id_producto
    ),
    calculo AS (
        SELECT pr.id_producto, pr.nombre, pr.stock_actual, pr.stock_minimo,
               ISNULL(a.pendiente, 0) AS pendiente, ISNULL(a.ordenes, '') AS ordenes,
               CASE WHEN pr.stock_actual + ISNULL(a.pendiente, 0) >= pr.stock_minimo THEN 0
                    ELSE 2 * pr.stock_minimo - pr.stock_actual - ISNULL(a.pendiente, 0) END AS sugerido
        FROM productos pr
        LEFT JOIN abiertas a ON a.id_producto = pr.id_producto
        WHERE pr.estado = 1 AND pr.stock_actual < pr.stock_minimo
    )
    SELECT c.nombre                                                         AS [Producto],
           c.stock_actual                                                   AS [Stock],
           c.stock_minimo                                                   AS [Mínimo],
           c.pendiente                                                      AS [Pendiente en OC],
           c.ordenes                                                        AS [Órdenes abiertas],
           CASE WHEN c.sugerido = 0 THEN 'Cubierto por OC abiertas' ELSE 'Reponer' END AS [Situación],
           c.sugerido                                                       AS [Sugerido],
           ISNULL(mejor.nombre, 'Sin proveedor asociado')                   AS [Proveedor sugerido],
           mejor.precio_costo                                               AS [Costo],
           mejor.plazo_entrega_dias                                         AS [Plazo (días)],
           CAST(c.sugerido * ISNULL(mejor.precio_costo, 0) AS DECIMAL(12, 2)) AS [Importe estimado]
    FROM calculo c
    OUTER APPLY (SELECT TOP 1 pv.nombre, pp.precio_costo, pp.plazo_entrega_dias
                 FROM producto_proveedor pp
                 JOIN proveedores pv ON pv.id_proveedor = pp.id_proveedor AND pv.estado = 1
                 WHERE pp.id_producto = c.id_producto
                 ORDER BY pp.precio_costo, pp.plazo_entrega_dias, pv.nombre) mejor
    ORDER BY CASE WHEN c.sugerido = 0 THEN 1 ELSE 0 END, [Importe estimado] DESC, c.nombre;
END
GO
