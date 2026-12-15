/* =====================================================================
   ERPyME - Script 02: datos iniciales de prueba
   Ejecutar después de 01_Crear_Base.sql
   Claves de los usuarios de prueba:
     admin / admin123        jcompras / compras123     gerencia / gerencia123
     deposito / deposito123  vendedor / ventas123
   ===================================================================== */
USE ERPyME;
GO
SET NOCOUNT ON;

/* ---------- Parámetros ---------- */
INSERT INTO parametros (clave, valor, descripcion) VALUES
('MONTO_LIMITE_APROBACION', '500000', 'Total a partir del cual una orden de compra requiere aprobación de la gerencia (RN13)');

/* ---------- Seguridad ----------
   Un permiso por acción de cada módulo (MODULO.ACCION), igual que Dominio/CatalogoPermisos.cs.
   Se asignan a grupos (grupo_permiso) y también a cada usuario en particular (usuario_permiso). */
INSERT INTO permisos (codigo, descripcion) VALUES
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
('REPORTES.CUMPLIMIENTO', 'Reportes: Compras y cumplimiento por proveedor'),
('REPORTES.DEUDA', 'Reportes: Antigüedad de la deuda con proveedores'),
('REPORTES.REPOSICION', 'Reportes: Reposición sugerida'),
('REPORTES.SESIONES', 'Reportes: Inicios y cierres de sesión'),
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
('EMPRESA.MODIFICAR', 'Datos de la empresa: Modificar');

INSERT INTO grupos (codigo, nombre, descripcion) VALUES
('ADMIN',    'Administradores',          'Acceso completo al sistema'),
('COMPRAS',  'Responsables de compras',  'Proveedores, órdenes de compra y cuentas corrientes'),
('GERENCIA', 'Gerencia',                 'Aprobación de compras y reportes'),
('DEPOSITO', 'Depósito',                 'Recepción de mercadería y stock'),
('VENTAS',   'Ventas',                   'Ventas y clientes');

INSERT INTO grupo_permiso (id_grupo, id_permiso)
SELECT g.id_grupo, p.id_permiso FROM grupos g CROSS JOIN permisos p WHERE g.codigo = 'ADMIN';
-- Compras: todo lo de proveedores, cuenta corriente, productos y reportes; órdenes de compra salvo aprobar (RN13)
INSERT INTO grupo_permiso (id_grupo, id_permiso)
SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON
     p.codigo LIKE 'PROVEEDORES.%' OR p.codigo LIKE 'CTACTE[_]PROV.%' OR p.codigo LIKE 'STOCK.%'
  OR p.codigo LIKE 'REPORTES.%' OR p.codigo LIKE 'PRODUCTOS.%'
  OR p.codigo IN ('COMPRAS.VER', 'COMPRAS.CREAR', 'COMPRAS.ENVIAR', 'COMPRAS.CERRAR', 'COMPRAS.ANULAR')
WHERE g.codigo = 'COMPRAS';
INSERT INTO grupo_permiso (id_grupo, id_permiso)
SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON
     p.codigo LIKE 'COMPRAS.%' OR p.codigo LIKE 'CTACTE[_]PROV.%' OR p.codigo LIKE 'STOCK.%'
  OR p.codigo LIKE 'REPORTES.%' OR p.codigo LIKE 'AUDITORIA.%'
WHERE g.codigo = 'GERENCIA';
INSERT INTO grupo_permiso (id_grupo, id_permiso)
SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON p.codigo LIKE 'RECEPCION.%' OR p.codigo LIKE 'STOCK.%'
WHERE g.codigo = 'DEPOSITO';
INSERT INTO grupo_permiso (id_grupo, id_permiso)
SELECT g.id_grupo, p.id_permiso FROM grupos g JOIN permisos p ON p.codigo LIKE 'VENTAS.%' OR p.codigo LIKE 'CLIENTES.%' OR p.codigo LIKE 'STOCK.%'
WHERE g.codigo = 'VENTAS';

INSERT INTO usuarios (usuario, nombre, apellido, email, clave_hash) VALUES
('admin',    'Administrador', 'del Sistema', 'admin@erpyme.com',    '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9'),
('jcompras', 'Julián',        'Ferreyra',    'compras@erpyme.com',  '60A48F71A53D8DC2ABFFEC0545E2EB3C1D59AD0E95CCE534CFE12E44582FB5EB'),
('gerencia', 'Laura',         'Gómez',       'gerencia@erpyme.com', '70494370E745AD94DCC33A34500D86A562F2028CCCA2CF77F5BCFF0F3F549CBE'),
('deposito', 'Martín',        'Ríos',        'deposito@erpyme.com', '381B41143187F979FA777B3F65F37A83EFCFFC8C1797868769FAF54527498A7D'),
('vendedor', 'Sofía',         'Pérez',       'ventas@erpyme.com',   'E2151232843FC5EE75D0C8BFC0C74BDCDACE97B001A7DAB658F7A27ECC8D93F5');

INSERT INTO usuario_grupo (id_usuario, id_grupo)
SELECT u.id_usuario, g.id_grupo FROM usuarios u JOIN grupos g ON
     (u.usuario = 'admin' AND g.codigo = 'ADMIN') OR (u.usuario = 'jcompras' AND g.codigo = 'COMPRAS')
  OR (u.usuario = 'gerencia' AND g.codigo = 'GERENCIA') OR (u.usuario = 'deposito' AND g.codigo = 'DEPOSITO')
  OR (u.usuario = 'vendedor' AND g.codigo = 'VENTAS');

/* ---------- Rubros y productos ---------- */
INSERT INTO rubros (codigo, nombre, descripcion) VALUES
('PER', 'Periféricos',            'Teclados, mouse y cámaras'),
('MON', 'Monitores',              'Monitores y pantallas'),
('CAB', 'Cables y conectividad',  'Cables y adaptadores'),
('AUD', 'Audio',                  'Auriculares y parlantes'),
('LIB', 'Librería y papelería',   'Resmas, cuadernos y útiles');

INSERT INTO productos (codigo, nombre, descripcion, precio, stock_actual, stock_minimo, id_rubro)
SELECT v.codigo, v.nombre, v.descripcion, v.precio, v.stock, v.minimo, r.id_rubro
FROM (VALUES
  ('P0001', 'Teclado USB',            'Teclado USB español',            12500,  3, 10, 'PER'),
  ('P0002', 'Mouse Óptico',           'Mouse óptico USB 1200 dpi',       7900,  4, 10, 'PER'),
  ('P0003', 'Auriculares USB',        'Auriculares con micrófono',       9800,  1,  5, 'AUD'),
  ('P0004', 'Webcam HD 1080p',        'Cámara web Full HD',             38000,  6,  4, 'PER'),
  ('P0007', 'Monitor 24"',            'Monitor LED 24 pulgadas',       289000,  2,  3, 'MON'),
  ('P0008', 'Monitor 27"',            'Monitor LED 27 pulgadas',       399000,  5,  2, 'MON'),
  ('P0010', 'Cable HDMI 2 m',         'Cable HDMI 2.0 de 2 metros',      4500, 26, 10, 'CAB'),
  ('P0011', 'Cable de red Cat6 5 m',  'Patch cord Cat6 de 5 metros',     3900, 18, 10, 'CAB'),
  ('P0020', 'Resma A4 75 g',          'Resma de 500 hojas A4',           4200, 35, 20, 'LIB'),
  ('P0021', 'Cuaderno A4 rayado',     'Cuaderno espiralado de 84 hojas', 3100,  8, 15, 'LIB')
) AS v(codigo, nombre, descripcion, precio, stock, minimo, rubro)
JOIN rubros r ON r.codigo = v.rubro;

/* ---------- Proveedores y sus productos ---------- */
INSERT INTO proveedores (codigo, nombre, cuit, condicion_iva, condicion_pago, telefono, email, direccion, estado) VALUES
('PRO001', 'Distribuidora Litoral SA',  '30-71234567-1', 'Responsable Inscripto', '30 días', '341 452-1180', 'ventas@dlitoral.com.ar',   'Av. Pellegrini 1450, Rosario', 1),
('PRO002', 'Tecno Insumos SRL',         '30-70987654-2', 'Responsable Inscripto', '60 días', '341 430-7722', 'pedidos@tecnoinsumos.com', 'Córdoba 2360, Rosario',        1),
('PRO003', 'Papelera Rosario SA',       '30-71122334-3', 'Responsable Inscripto', 'Contado', '341 421-0055', 'info@papelerarosario.com', 'Mitre 845, Rosario',           1),
('PRO004', 'Audio Pro Importadora SA',  '30-69876543-3', 'Responsable Inscripto', '30 días', '11 4780-3300', 'comercial@audiopro.com.ar', 'Av. Cabildo 2890, CABA',       1),
('PRO005', 'Cables del Sur SRL',        '30-71555666-5', 'Monotributo',           'Contado', '341 455-9010', 'cablesdelsur@gmail.com',   'San Martín 3201, Rosario',     0);

INSERT INTO producto_proveedor (id_proveedor, id_producto, codigo_proveedor, precio_costo, plazo_entrega_dias, fecha_actualizacion)
SELECT pv.id_proveedor, p.id_producto, v.cod, v.costo, v.plazo, v.fecha
FROM (VALUES
  ('PRO001', 'P0001', 'DL-TK-01',     7000,  5, '2026-09-12'),
  ('PRO001', 'P0002', 'DL-MO-22',     4100,  5, '2026-09-12'),
  ('PRO001', 'P0003', 'DL-AU-10',     5050,  7, '2026-09-12'),
  ('PRO001', 'P0007', 'DL-MN-24',   185000, 10, '2026-09-12'),
  ('PRO001', 'P0010', 'DL-HD-02',     2300,  3, '2026-09-12'),
  ('PRO002', 'P0002', 'TI-MO-USB',    4300,  4, '2026-09-01'),
  ('PRO002', 'P0004', 'TI-WC-1080',  24000,  5, '2026-09-01'),
  ('PRO002', 'P0007', 'TI-M24',     185000,  7, '2026-09-01'),
  ('PRO002', 'P0008', 'TI-M27',     255000, 10, '2026-09-01'),
  ('PRO003', 'P0020', 'PR-A4-75',     2260,  2, '2026-08-20'),
  ('PRO003', 'P0021', 'PR-CU-A4',     1800,  2, '2026-08-20'),
  ('PRO004', 'P0003', 'AP-USB-H',     4800, 15, '2026-10-05'),
  ('PRO005', 'P0011', 'CS-C6-5',      2100,  4, '2026-07-15')
) AS v(prov, prod, cod, costo, plazo, fecha)
JOIN proveedores pv ON pv.codigo = v.prov
JOIN productos p ON p.codigo = v.prod;

/* Cuenta corriente de cada proveedor (se crea en el alta, CU12) */
INSERT INTO cuentas_corrientes_proveedor (id_proveedor) SELECT id_proveedor FROM proveedores;

/* ---------- Órdenes de compra ---------- */
DECLARE @compras INT = (SELECT id_usuario FROM usuarios WHERE usuario = 'jcompras');
DECLARE @deposito INT = (SELECT id_usuario FROM usuarios WHERE usuario = 'deposito');
DECLARE @admin INT = (SELECT id_usuario FROM usuarios WHERE usuario = 'admin');

INSERT INTO ordenes_compra (numero, fecha_emision, fecha_entrega_esperada, total, estado, motivo, observaciones, id_proveedor, id_usuario_emisor)
SELECT v.numero, v.emision, v.entrega, v.total, v.estado, v.motivo, v.obs, pv.id_proveedor, @compras
FROM (VALUES
  ('OC-0008', '2026-09-10', '2026-09-12',   45200, 'RECIBIDA',             NULL, NULL,                                          'PRO003'),
  ('OC-0009', '2026-09-14', '2026-09-24',  120000, 'APROBADA',             NULL, 'Webcams para el sector de videoconferencias', 'PRO002'),
  ('OC-0010', '2026-09-15', '2026-09-22',   96500, 'RECIBIDA_PARCIAL',     NULL, NULL,                                          'PRO001'),
  ('OC-0011', '2026-09-18', '2026-09-25',   43000, 'ANULADA',              'Se consiguió mejor precio con otro proveedor', NULL, 'PRO002'),
  ('OC-0012', '2026-09-21', '2026-10-06',  152000, 'ENVIADA',              NULL, NULL,                                          'PRO001'),
  ('OC-0013', '2026-09-22', '2026-10-02', 1480000, 'PENDIENTE_APROBACION', NULL, 'Recambio de monitores de administración',     'PRO002'),
  ('OC-0014', '2026-10-28', '2026-11-12',   72000, 'BORRADOR',             NULL, NULL,                                          'PRO004')
) AS v(numero, emision, entrega, total, estado, motivo, obs, prov)
JOIN proveedores pv ON pv.codigo = v.prov;

INSERT INTO detalle_orden_compra (id_orden_compra, id_producto, cantidad_pedida, cantidad_recibida, precio_unitario, subtotal)
SELECT oc.id_orden_compra, p.id_producto, v.pedida, v.recibida, v.precio, v.pedida * v.precio
FROM (VALUES
  ('OC-0008', 'P0020', 20, 20,   2260),
  ('OC-0009', 'P0004',  5,  0,  24000),
  ('OC-0010', 'P0010', 20, 20,   2300),
  ('OC-0010', 'P0003', 10,  0,   5050),
  ('OC-0011', 'P0002', 10,  0,   4300),
  ('OC-0012', 'P0001', 10,  0,   7000),
  ('OC-0012', 'P0002', 20,  0,   4100),
  ('OC-0013', 'P0007',  8,  0, 185000),
  ('OC-0014', 'P0003', 15,  0,   4800)
) AS v(oc, prod, pedida, recibida, precio)
JOIN ordenes_compra oc ON oc.numero = v.oc
JOIN productos p ON p.codigo = v.prod;

/* ---------- Recepciones ---------- */
INSERT INTO recepciones (numero, fecha, numero_remito, tipo_comprobante, numero_comprobante, importe, observaciones, id_orden_compra, id_usuario)
SELECT v.numero, v.fecha, v.remito, 'Factura A', v.comprobante, v.importe, v.obs, oc.id_orden_compra, @deposito
FROM (VALUES
  ('REC-0018', '2026-09-12', '0002-00001877', '0005-00004410', 45200, NULL,                                         'OC-0008'),
  ('REC-0019', '2026-09-17', '0001-00004388', '0003-00012650', 46000, 'Los auriculares llegan en la próxima entrega', 'OC-0010')
) AS v(numero, fecha, remito, comprobante, importe, obs, oc)
JOIN ordenes_compra oc ON oc.numero = v.oc;

INSERT INTO detalle_recepcion (id_recepcion, id_detalle_orden, cantidad_recibida, subtotal)
SELECT r.id_recepcion, d.id_detalle_orden, d.cantidad_recibida, d.cantidad_recibida * d.precio_unitario
FROM recepciones r
JOIN detalle_orden_compra d ON d.id_orden_compra = r.id_orden_compra AND d.cantidad_recibida > 0;

/* ---------- Pagos y cuenta corriente de proveedores ---------- */
INSERT INTO pagos_proveedor (numero, fecha, importe, forma_pago, referencia, observaciones, id_proveedor, id_usuario)
SELECT v.numero, v.fecha, v.importe, 'Transferencia', v.ref, v.obs, pv.id_proveedor, @admin
FROM (VALUES
  ('PAG-0007', '2026-09-05', 100000, '000451233', 'Pago a cuenta de facturas de agosto', 'PRO001'),
  ('PAG-0008', '2026-09-20',  45200, '000452890', 'Cancela factura 0005-00004410',       'PRO003')
) AS v(numero, fecha, importe, ref, obs, prov)
JOIN proveedores pv ON pv.codigo = v.prov;

UPDATE c SET saldo_anterior = 186500
FROM cuentas_corrientes_proveedor c JOIN proveedores p ON p.id_proveedor = c.id_proveedor WHERE p.codigo = 'PRO001';

INSERT INTO movimientos_cuenta_proveedor (fecha, tipo, importe, saldo_resultante, descripcion, id_cuenta_proveedor, id_recepcion, id_pago_proveedor)
SELECT v.fecha, v.tipo, v.importe, v.saldo, v.descr, c.id_cuenta_proveedor, r.id_recepcion, pg.id_pago_proveedor
FROM (VALUES
  ('2026-09-05 10:15', 'CREDITO', 100000,  86500, 'Pago PAG-0007 - Transferencia',              'PRO001', NULL,       'PAG-0007'),
  ('2026-09-17 16:40', 'DEBITO',   46000, 132500, 'Recepción REC-0019 - Factura A 0003-00012650', 'PRO001', 'REC-0019', NULL),
  ('2026-09-12 11:05', 'DEBITO',   45200,  45200, 'Recepción REC-0018 - Factura A 0005-00004410', 'PRO003', 'REC-0018', NULL),
  ('2026-09-20 09:30', 'CREDITO',  45200,      0, 'Pago PAG-0008 - Transferencia',              'PRO003', NULL,       'PAG-0008')
) AS v(fecha, tipo, importe, saldo, descr, prov, rec, pago)
JOIN proveedores p ON p.codigo = v.prov
JOIN cuentas_corrientes_proveedor c ON c.id_proveedor = p.id_proveedor
LEFT JOIN recepciones r ON r.numero = v.rec
LEFT JOIN pagos_proveedor pg ON pg.numero = v.pago;

/* Totales de cada cuenta a partir de sus movimientos */
UPDATE c SET
    debitos  = ISNULL((SELECT SUM(importe) FROM movimientos_cuenta_proveedor m WHERE m.id_cuenta_proveedor = c.id_cuenta_proveedor AND m.tipo = 'DEBITO'), 0),
    creditos = ISNULL((SELECT SUM(importe) FROM movimientos_cuenta_proveedor m WHERE m.id_cuenta_proveedor = c.id_cuenta_proveedor AND m.tipo = 'CREDITO'), 0)
FROM cuentas_corrientes_proveedor c;
UPDATE cuentas_corrientes_proveedor SET saldo_actual = saldo_anterior + debitos - creditos;

/* ---------- Iteración 1: clientes y ventas de ejemplo ---------- */
INSERT INTO clientes (codigo, nombre, cuit, telefono, email, direccion) VALUES
('CLI001', 'Comercial Centro SRL',   '30-70444555-1', '341 440-1200', 'compras@comercialcentro.com', 'Sarmiento 920, Rosario'),
('CLI002', 'Estudio Contable Paz',   '20-28456789-8', '341 425-6611', 'estudiopaz@gmail.com',        'Paraguay 1750, Rosario'),
('CLI003', 'Librería La Plaza',      '27-31222333-9', '341 448-3030', 'laplaza@libreria.com.ar',     'Córdoba 1120, Rosario');
UPDATE clientes SET condicion_iva = 'Responsable Inscripto' WHERE codigo = 'CLI001';
UPDATE clientes SET condicion_iva = 'Monotributo' WHERE codigo = 'CLI002';
UPDATE clientes SET porcentaje_descuento = 5 WHERE codigo = 'CLI001';   -- RN22: cliente con descuento para probar
INSERT INTO cuentas_corrientes (id_cliente) SELECT id_cliente FROM clientes;

DECLARE @vendedor INT = (SELECT id_usuario FROM usuarios WHERE usuario = 'vendedor');
INSERT INTO ventas (numero, fecha, total, estado, forma_pago, importe_pagado, id_cliente, id_usuario)
SELECT v.numero, v.fecha, v.total, v.estado, v.forma, v.pagado, c.id_cliente, @vendedor
FROM (VALUES
  ('V-0001', '2026-10-20', 40800, 'PAGADA',        'Efectivo',          40800, 'CLI001'),
  ('V-0002', '2026-10-24', 25000, 'PENDIENTE_PAGO', 'Cuenta corriente',  10000, 'CLI002')
) AS v(numero, fecha, total, estado, forma, pagado, cli)
JOIN clientes c ON c.codigo = v.cli;
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, subtotal)
SELECT ve.id_venta, p.id_producto, v.cant, v.precio, v.cant * v.precio
FROM (VALUES ('V-0001', 'P0001', 2, 12500), ('V-0001', 'P0002', 2, 7900), ('V-0002', 'P0001', 2, 12500)) AS v(venta, prod, cant, precio)
JOIN ventas ve ON ve.numero = v.venta
JOIN productos p ON p.codigo = v.prod;
UPDATE cc SET debitos = 15000, saldo_actual = 15000
FROM cuentas_corrientes cc JOIN clientes c ON c.id_cliente = cc.id_cliente WHERE c.codigo = 'CLI002';

/* ---------- Auditoría ---------- */
INSERT INTO auditorias (fecha_hora, accion, detalle, id_usuario, id_orden_compra, id_recepcion)
SELECT v.fh, v.accion, v.detalle, u.id_usuario, oc.id_orden_compra, r.id_recepcion
FROM (VALUES
  ('2026-09-12 11:05', 'Registrar recepción',   'REC-0018 de la orden OC-0008', 'deposito', 'OC-0008', 'REC-0018'),
  ('2026-09-17 16:40', 'Registrar recepción',   'REC-0019 de la orden OC-0010', 'deposito', 'OC-0010', 'REC-0019'),
  ('2026-09-18 12:20', 'Anular orden de compra', 'OC-0011: Se consiguió mejor precio con otro proveedor', 'jcompras', 'OC-0011', NULL),
  ('2026-09-21 09:45', 'Enviar orden de compra', 'OC-0012 enviada a Distribuidora Litoral SA', 'jcompras', 'OC-0012', NULL),
  ('2026-09-22 15:10', 'Confirmar orden de compra', 'OC-0013 pendiente de aprobación', 'jcompras', 'OC-0013', NULL)
) AS v(fh, accion, detalle, usr, oc, rec)
JOIN usuarios u ON u.usuario = v.usr
LEFT JOIN ordenes_compra oc ON oc.numero = v.oc
LEFT JOIN recepciones r ON r.numero = v.rec;


/* ---------- Datos fiscales de las ventas de prueba (empresa Responsable Inscripto, IVA 21 %) ---------- */
UPDATE v SET tipo_factura = CASE WHEN c.condicion_iva IN ('Responsable Inscripto', 'Monotributo') THEN 'A' ELSE 'B' END,
             importe_neto = ROUND(v.total / 1.21, 2), importe_iva = v.total - ROUND(v.total / 1.21, 2)
FROM ventas v JOIN clientes c ON c.id_cliente = v.id_cliente;

PRINT 'Datos iniciales cargados correctamente.';
GO
