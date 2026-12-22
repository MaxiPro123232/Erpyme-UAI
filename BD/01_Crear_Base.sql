/* =====================================================================
   ERPyME - Sistema Integral de Gestión Empresarial para PyMEs
   Script 01: creación de la base de datos y de las tablas
   Motor: SQL Server (2019 o superior / Express)
   Basado en los DER de las iteraciones 1 (ventas) y 2 (proveedores y compras)
   ===================================================================== */

IF DB_ID('ERPyME') IS NULL
    CREATE DATABASE ERPyME;
GO
USE ERPyME;
GO

/* ---------------------------------------------------------------------
   Seguridad: usuarios, grupos y permisos
   --------------------------------------------------------------------- */
CREATE TABLE permisos (
    id_permiso   INT IDENTITY PRIMARY KEY,
    codigo       VARCHAR(50)  NOT NULL UNIQUE,
    descripcion  VARCHAR(255) NOT NULL
);

CREATE TABLE grupos (
    id_grupo     INT IDENTITY PRIMARY KEY,
    codigo       VARCHAR(20)  NOT NULL UNIQUE,
    nombre       VARCHAR(100) NOT NULL,
    descripcion  VARCHAR(255) NULL,
    estado       BIT NOT NULL DEFAULT 1
);

CREATE TABLE grupo_permiso (
    id_grupo     INT NOT NULL REFERENCES grupos(id_grupo),
    id_permiso   INT NOT NULL REFERENCES permisos(id_permiso),
    CONSTRAINT PK_grupo_permiso PRIMARY KEY (id_grupo, id_permiso)
);

CREATE TABLE usuarios (
    id_usuario   INT IDENTITY PRIMARY KEY,
    usuario      VARCHAR(50)  NOT NULL UNIQUE,
    nombre       VARCHAR(100) NOT NULL,
    apellido     VARCHAR(100) NOT NULL,
    email        VARCHAR(150) NOT NULL UNIQUE,
    clave_hash   VARCHAR(255) NOT NULL,          -- SHA-256 en hexadecimal (RNF15)
    estado       BIT NOT NULL DEFAULT 1
);

CREATE TABLE usuario_grupo (
    id_usuario   INT NOT NULL REFERENCES usuarios(id_usuario),
    id_grupo     INT NOT NULL REFERENCES grupos(id_grupo),
    CONSTRAINT PK_usuario_grupo PRIMARY KEY (id_usuario, id_grupo)
);

-- Grupos incluidos dentro de otro grupo (patrón Composite: un grupo puede contener permisos y otros grupos)
CREATE TABLE grupo_subgrupo (
    id_grupo     INT NOT NULL REFERENCES grupos(id_grupo),
    id_subgrupo  INT NOT NULL REFERENCES grupos(id_grupo),
    CONSTRAINT PK_grupo_subgrupo PRIMARY KEY (id_grupo, id_subgrupo),
    CONSTRAINT CK_grupo_subgrupo_distinto CHECK (id_grupo <> id_subgrupo)
);

-- Permisos asignados a un usuario en particular (además de los de sus grupos)
CREATE TABLE usuario_permiso (
    id_usuario   INT NOT NULL REFERENCES usuarios(id_usuario),
    id_permiso   INT NOT NULL REFERENCES permisos(id_permiso),
    CONSTRAINT PK_usuario_permiso PRIMARY KEY (id_usuario, id_permiso)
);

/* ---------------------------------------------------------------------
   Productos y rubros
   --------------------------------------------------------------------- */
CREATE TABLE rubros (
    id_rubro     INT IDENTITY PRIMARY KEY,
    codigo       VARCHAR(20)  NOT NULL UNIQUE,
    nombre       VARCHAR(100) NOT NULL,
    descripcion  VARCHAR(255) NULL,
    estado       BIT NOT NULL DEFAULT 1
);

CREATE TABLE productos (
    id_producto  INT IDENTITY PRIMARY KEY,
    codigo       VARCHAR(20)  NOT NULL UNIQUE,
    nombre       VARCHAR(150) NOT NULL,
    descripcion  VARCHAR(255) NULL,
    precio       DECIMAL(12,2) NOT NULL CHECK (precio >= 0),
    stock_actual INT NOT NULL DEFAULT 0 CHECK (stock_actual >= 0),
    stock_minimo INT NOT NULL DEFAULT 0 CHECK (stock_minimo >= 0),
    alicuota_iva DECIMAL(5,2) NOT NULL DEFAULT 21,   -- IVA: 21, 10.5, 27 o 0
    estado       BIT NOT NULL DEFAULT 1,
    id_rubro     INT NOT NULL REFERENCES rubros(id_rubro)
);

/* ---------------------------------------------------------------------
   Iteración 1: clientes, ventas y cuentas corrientes de clientes
   --------------------------------------------------------------------- */
CREATE TABLE clientes (
    id_cliente   INT IDENTITY PRIMARY KEY,
    codigo       VARCHAR(20)  NOT NULL UNIQUE,
    nombre       VARCHAR(150) NOT NULL,
    cuit         VARCHAR(20)  NOT NULL UNIQUE,
    telefono     VARCHAR(30)  NULL,
    email        VARCHAR(150) NULL,
    direccion    VARCHAR(200) NULL,
    condicion_iva VARCHAR(30) NOT NULL DEFAULT 'Consumidor Final',
    porcentaje_descuento DECIMAL(5,2) NOT NULL DEFAULT 0,   -- RN22: descuento en cada venta
    estado       BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_clientes_descuento CHECK (porcentaje_descuento >= 0 AND porcentaje_descuento < 100)
);

CREATE TABLE cuentas_corrientes (
    id_cuenta_corriente INT IDENTITY PRIMARY KEY,
    saldo_anterior DECIMAL(12,2) NOT NULL DEFAULT 0,
    debitos        DECIMAL(12,2) NOT NULL DEFAULT 0,
    creditos       DECIMAL(12,2) NOT NULL DEFAULT 0,
    saldo_actual   DECIMAL(12,2) NOT NULL DEFAULT 0,
    estado         VARCHAR(30)   NOT NULL DEFAULT 'ACTIVA',
    id_cliente     INT NOT NULL UNIQUE REFERENCES clientes(id_cliente)
);

CREATE TABLE pagos (
    id_pago        INT IDENTITY PRIMARY KEY,
    fecha          DATE NOT NULL,
    importe        DECIMAL(12,2) NOT NULL CHECK (importe > 0),
    forma_pago     VARCHAR(50)  NOT NULL,
    observaciones  VARCHAR(255) NULL,
    id_cuenta_corriente INT NOT NULL REFERENCES cuentas_corrientes(id_cuenta_corriente)
);

CREATE TABLE ventas (
    id_venta       INT IDENTITY PRIMARY KEY,
    numero         VARCHAR(30) NOT NULL UNIQUE,
    fecha          DATE NOT NULL,
    total          DECIMAL(12,2) NOT NULL,
    estado         VARCHAR(30) NOT NULL,
    forma_pago     VARCHAR(50) NOT NULL,
    importe_pagado DECIMAL(12,2) NOT NULL DEFAULT 0,
    tipo_factura   VARCHAR(1)    NULL,              -- A, B o C
    importe_neto   DECIMAL(12,2) NULL,
    importe_iva    DECIMAL(12,2) NULL,
    porcentaje_descuento DECIMAL(5,2)  NOT NULL DEFAULT 0,   -- RN22: el del cliente al vender
    importe_descuento    DECIMAL(12,2) NOT NULL DEFAULT 0,
    id_cliente     INT NOT NULL REFERENCES clientes(id_cliente),
    id_usuario     INT NOT NULL REFERENCES usuarios(id_usuario)
);

CREATE TABLE detalle_venta (
    id_detalle_venta INT IDENTITY PRIMARY KEY,
    cantidad         INT NOT NULL CHECK (cantidad > 0),
    precio_unitario  DECIMAL(12,2) NOT NULL,
    subtotal         DECIMAL(12,2) NOT NULL,
    alicuota_iva     DECIMAL(5,2)  NOT NULL DEFAULT 21,
    id_venta         INT NOT NULL REFERENCES ventas(id_venta),
    id_producto      INT NOT NULL REFERENCES productos(id_producto)
);

/* ---------------------------------------------------------------------
   Iteración 2: proveedores y compras a proveedores
   --------------------------------------------------------------------- */
CREATE TABLE proveedores (
    id_proveedor   INT IDENTITY PRIMARY KEY,
    codigo         VARCHAR(20)  NOT NULL UNIQUE,
    nombre         VARCHAR(150) NOT NULL,
    cuit           VARCHAR(20)  NOT NULL UNIQUE,                     -- RN20
    condicion_iva  VARCHAR(30)  NULL,
    condicion_pago VARCHAR(30)  NULL,
    telefono       VARCHAR(30)  NULL,
    email          VARCHAR(150) NULL,
    direccion      VARCHAR(200) NULL,
    estado         BIT NOT NULL DEFAULT 1
);

CREATE TABLE producto_proveedor (
    id_proveedor        INT NOT NULL REFERENCES proveedores(id_proveedor),
    id_producto         INT NOT NULL REFERENCES productos(id_producto),
    codigo_proveedor    VARCHAR(30) NULL,
    precio_costo        DECIMAL(12,2) NOT NULL CHECK (precio_costo > 0),
    plazo_entrega_dias  INT NOT NULL DEFAULT 0 CHECK (plazo_entrega_dias >= 0),
    fecha_actualizacion DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT PK_producto_proveedor PRIMARY KEY (id_proveedor, id_producto)
);

CREATE TABLE ordenes_compra (
    id_orden_compra        INT IDENTITY PRIMARY KEY,
    numero                 VARCHAR(30) NOT NULL UNIQUE,
    fecha_emision          DATE NOT NULL,
    fecha_entrega_esperada DATE NULL,
    total                  DECIMAL(12,2) NOT NULL DEFAULT 0,
    estado                 VARCHAR(30) NOT NULL DEFAULT 'BORRADOR'
        CHECK (estado IN ('BORRADOR','PENDIENTE_APROBACION','APROBADA','RECHAZADA',
                          'ENVIADA','RECIBIDA_PARCIAL','RECIBIDA','CERRADA','ANULADA')),
    motivo                 VARCHAR(255) NULL,
    observaciones          VARCHAR(255) NULL,
    id_proveedor           INT NOT NULL REFERENCES proveedores(id_proveedor),
    id_usuario_emisor      INT NOT NULL REFERENCES usuarios(id_usuario),
    id_usuario_aprobador   INT NULL REFERENCES usuarios(id_usuario),
    fecha_aprobacion       DATETIME2 NULL,
    CONSTRAINT CK_oc_aprobador CHECK (id_usuario_aprobador IS NULL
                                      OR id_usuario_aprobador <> id_usuario_emisor)   -- RN13
);

CREATE TABLE detalle_orden_compra (
    id_detalle_orden  INT IDENTITY PRIMARY KEY,
    cantidad_pedida   INT NOT NULL CHECK (cantidad_pedida > 0),                      -- RN12
    cantidad_recibida INT NOT NULL DEFAULT 0,
    precio_unitario   DECIMAL(12,2) NOT NULL CHECK (precio_unitario > 0),            -- RN12
    subtotal          DECIMAL(12,2) NOT NULL,
    id_orden_compra   INT NOT NULL REFERENCES ordenes_compra(id_orden_compra),
    id_producto       INT NOT NULL REFERENCES productos(id_producto),
    CONSTRAINT CK_doc_recibida CHECK (cantidad_recibida BETWEEN 0 AND cantidad_pedida),  -- RN15
    CONSTRAINT UQ_doc_producto UNIQUE (id_orden_compra, id_producto)
);

CREATE TABLE recepciones (
    id_recepcion       INT IDENTITY PRIMARY KEY,
    numero             VARCHAR(30) NOT NULL UNIQUE,
    fecha              DATE NOT NULL,
    numero_remito      VARCHAR(30) NOT NULL,
    tipo_comprobante   VARCHAR(20) NULL,
    numero_comprobante VARCHAR(30) NULL,
    importe            DECIMAL(12,2) NOT NULL,
    observaciones      VARCHAR(255) NULL,
    id_orden_compra    INT NOT NULL REFERENCES ordenes_compra(id_orden_compra),
    id_usuario         INT NOT NULL REFERENCES usuarios(id_usuario)
);

CREATE TABLE detalle_recepcion (
    id_detalle_recepcion INT IDENTITY PRIMARY KEY,
    cantidad_recibida    INT NOT NULL CHECK (cantidad_recibida > 0),
    subtotal             DECIMAL(12,2) NOT NULL,
    id_recepcion         INT NOT NULL REFERENCES recepciones(id_recepcion),
    id_detalle_orden     INT NOT NULL REFERENCES detalle_orden_compra(id_detalle_orden)
);

CREATE TABLE cuentas_corrientes_proveedor (
    id_cuenta_proveedor INT IDENTITY PRIMARY KEY,
    saldo_anterior      DECIMAL(12,2) NOT NULL DEFAULT 0,
    debitos             DECIMAL(12,2) NOT NULL DEFAULT 0,
    creditos            DECIMAL(12,2) NOT NULL DEFAULT 0,
    saldo_actual        DECIMAL(12,2) NOT NULL DEFAULT 0,
    estado              VARCHAR(30)   NOT NULL DEFAULT 'ACTIVA',
    id_proveedor        INT NOT NULL UNIQUE REFERENCES proveedores(id_proveedor)
);

CREATE TABLE pagos_proveedor (
    id_pago_proveedor INT IDENTITY PRIMARY KEY,
    numero            VARCHAR(30) NOT NULL UNIQUE,
    fecha             DATE NOT NULL,
    importe           DECIMAL(12,2) NOT NULL CHECK (importe > 0),                    -- RN19
    forma_pago        VARCHAR(50)  NOT NULL,
    referencia        VARCHAR(50)  NULL,
    observaciones     VARCHAR(255) NULL,
    id_proveedor      INT NOT NULL REFERENCES proveedores(id_proveedor),
    id_usuario        INT NOT NULL REFERENCES usuarios(id_usuario)
);

CREATE TABLE movimientos_cuenta_proveedor (
    id_movimiento       INT IDENTITY PRIMARY KEY,
    fecha               DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    tipo                VARCHAR(10) NOT NULL CHECK (tipo IN ('DEBITO','CREDITO')),
    importe             DECIMAL(12,2) NOT NULL CHECK (importe > 0),
    saldo_resultante    DECIMAL(12,2) NOT NULL,
    descripcion         VARCHAR(255) NULL,
    id_cuenta_proveedor INT NOT NULL REFERENCES cuentas_corrientes_proveedor(id_cuenta_proveedor),
    id_recepcion        INT NULL REFERENCES recepciones(id_recepcion),
    id_pago_proveedor   INT NULL REFERENCES pagos_proveedor(id_pago_proveedor),
    CONSTRAINT CK_mov_origen CHECK ((tipo = 'DEBITO'  AND id_recepcion IS NOT NULL)
                                 OR (tipo = 'CREDITO' AND id_pago_proveedor IS NOT NULL))
);

/* ---------------------------------------------------------------------
   Auditoría y parámetros generales
   --------------------------------------------------------------------- */
CREATE TABLE auditorias (
    id_auditoria      INT IDENTITY PRIMARY KEY,
    fecha_hora        DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    accion            VARCHAR(100) NOT NULL,
    detalle           VARCHAR(1000) NULL,
    id_usuario        INT NOT NULL REFERENCES usuarios(id_usuario),
    id_venta          INT NULL REFERENCES ventas(id_venta),
    id_orden_compra   INT NULL REFERENCES ordenes_compra(id_orden_compra),
    id_recepcion      INT NULL REFERENCES recepciones(id_recepcion),
    id_pago_proveedor INT NULL REFERENCES pagos_proveedor(id_pago_proveedor)
);

CREATE TABLE parametros (
    clave        VARCHAR(50)  PRIMARY KEY,
    valor        VARCHAR(100) NOT NULL,
    descripcion  VARCHAR(255) NULL
);
GO

/* Índices de apoyo para las consultas más frecuentes */
CREATE INDEX IX_oc_estado      ON ordenes_compra (estado);
CREATE INDEX IX_oc_proveedor   ON ordenes_compra (id_proveedor);
CREATE INDEX IX_rec_orden      ON recepciones (id_orden_compra);
CREATE INDEX IX_mov_cuenta     ON movimientos_cuenta_proveedor (id_cuenta_proveedor, fecha);
CREATE INDEX IX_aud_fecha      ON auditorias (fecha_hora DESC);
GO
