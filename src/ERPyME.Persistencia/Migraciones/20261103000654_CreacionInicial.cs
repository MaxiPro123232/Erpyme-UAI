using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class CreacionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id_cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    cuit = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    telefono = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    direccion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id_cliente);
                });

            migrationBuilder.CreateTable(
                name: "grupos",
                columns: table => new
                {
                    id_grupo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupos", x => x.id_grupo);
                });

            migrationBuilder.CreateTable(
                name: "parametros",
                columns: table => new
                {
                    clave = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    valor = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parametros", x => x.clave);
                });

            migrationBuilder.CreateTable(
                name: "permisos",
                columns: table => new
                {
                    id_permiso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permisos", x => x.id_permiso);
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    id_proveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    cuit = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    condicion_iva = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    condicion_pago = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    telefono = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    direccion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proveedores", x => x.id_proveedor);
                });

            migrationBuilder.CreateTable(
                name: "rubros",
                columns: table => new
                {
                    id_rubro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rubros", x => x.id_rubro);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    usuario = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    apellido = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    clave_hash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id_usuario);
                });

            migrationBuilder.CreateTable(
                name: "cuentas_corrientes",
                columns: table => new
                {
                    id_cuenta_corriente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    saldo_anterior = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    debitos = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    creditos = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    saldo_actual = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    estado = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false, defaultValue: "ACTIVA"),
                    id_cliente = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cuentas_corrientes", x => x.id_cuenta_corriente);
                    table.ForeignKey(
                        name: "FK_cuentas_corrientes_clientes_id_cliente",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id_cliente",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "grupo_permiso",
                columns: table => new
                {
                    id_grupo = table.Column<int>(type: "int", nullable: false),
                    id_permiso = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupo_permiso", x => new { x.id_grupo, x.id_permiso });
                    table.ForeignKey(
                        name: "FK_grupo_permiso_grupos_id_grupo",
                        column: x => x.id_grupo,
                        principalTable: "grupos",
                        principalColumn: "id_grupo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_grupo_permiso_permisos_id_permiso",
                        column: x => x.id_permiso,
                        principalTable: "permisos",
                        principalColumn: "id_permiso",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cuentas_corrientes_proveedor",
                columns: table => new
                {
                    id_cuenta_proveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    saldo_anterior = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    debitos = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    creditos = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    saldo_actual = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    estado = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false, defaultValue: "ACTIVA"),
                    id_proveedor = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cuentas_corrientes_proveedor", x => x.id_cuenta_proveedor);
                    table.ForeignKey(
                        name: "FK_cuentas_corrientes_proveedor_proveedores_id_proveedor",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id_proveedor",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "productos",
                columns: table => new
                {
                    id_producto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    precio = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    stock_actual = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    stock_minimo = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    estado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    id_rubro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos", x => x.id_producto);
                    table.CheckConstraint("CK_productos_precio", "precio >= 0");
                    table.CheckConstraint("CK_productos_stock_actual", "stock_actual >= 0");
                    table.CheckConstraint("CK_productos_stock_minimo", "stock_minimo >= 0");
                    table.ForeignKey(
                        name: "FK_productos_rubros_id_rubro",
                        column: x => x.id_rubro,
                        principalTable: "rubros",
                        principalColumn: "id_rubro",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordenes_compra",
                columns: table => new
                {
                    id_orden_compra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    fecha_emision = table.Column<DateTime>(type: "date", nullable: false),
                    fecha_entrega_esperada = table.Column<DateTime>(type: "date", nullable: true),
                    total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    estado = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false, defaultValue: "BORRADOR"),
                    motivo = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    observaciones = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_proveedor = table.Column<int>(type: "int", nullable: false),
                    id_usuario_emisor = table.Column<int>(type: "int", nullable: false),
                    id_usuario_aprobador = table.Column<int>(type: "int", nullable: true),
                    fecha_aprobacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ordenes_compra", x => x.id_orden_compra);
                    table.CheckConstraint("CK_oc_aprobador", "id_usuario_aprobador IS NULL OR id_usuario_aprobador <> id_usuario_emisor");
                    table.CheckConstraint("CK_ordenes_compra_estado", "estado IN ('BORRADOR','PENDIENTE_APROBACION','APROBADA','RECHAZADA','ENVIADA','RECIBIDA_PARCIAL','RECIBIDA','CERRADA','ANULADA')");
                    table.ForeignKey(
                        name: "FK_ordenes_compra_proveedores_id_proveedor",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id_proveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenes_compra_usuarios_id_usuario_aprobador",
                        column: x => x.id_usuario_aprobador,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenes_compra_usuarios_id_usuario_emisor",
                        column: x => x.id_usuario_emisor,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagos_proveedor",
                columns: table => new
                {
                    id_pago_proveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    fecha = table.Column<DateTime>(type: "date", nullable: false),
                    importe = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    forma_pago = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    referencia = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    observaciones = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_proveedor = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagos_proveedor", x => x.id_pago_proveedor);
                    table.CheckConstraint("CK_pagos_proveedor_importe", "importe > 0");
                    table.ForeignKey(
                        name: "FK_pagos_proveedor_proveedores_id_proveedor",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id_proveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pagos_proveedor_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usuario_grupo",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    id_grupo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_grupo", x => new { x.id_usuario, x.id_grupo });
                    table.ForeignKey(
                        name: "FK_usuario_grupo_grupos_id_grupo",
                        column: x => x.id_grupo,
                        principalTable: "grupos",
                        principalColumn: "id_grupo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_usuario_grupo_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ventas",
                columns: table => new
                {
                    id_venta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    fecha = table.Column<DateTime>(type: "date", nullable: false),
                    total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    estado = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    forma_pago = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    importe_pagado = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                    id_cliente = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ventas", x => x.id_venta);
                    table.ForeignKey(
                        name: "FK_ventas_clientes_id_cliente",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id_cliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ventas_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagos",
                columns: table => new
                {
                    id_pago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha = table.Column<DateTime>(type: "date", nullable: false),
                    importe = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    forma_pago = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    observaciones = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_cuenta_corriente = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagos", x => x.id_pago);
                    table.CheckConstraint("CK_pagos_importe", "importe > 0");
                    table.ForeignKey(
                        name: "FK_pagos_cuentas_corrientes_id_cuenta_corriente",
                        column: x => x.id_cuenta_corriente,
                        principalTable: "cuentas_corrientes",
                        principalColumn: "id_cuenta_corriente",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "producto_proveedor",
                columns: table => new
                {
                    id_proveedor = table.Column<int>(type: "int", nullable: false),
                    id_producto = table.Column<int>(type: "int", nullable: false),
                    codigo_proveedor = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    precio_costo = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    plazo_entrega_dias = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    fecha_actualizacion = table.Column<DateTime>(type: "date", nullable: false, defaultValueSql: "CAST(GETDATE() AS DATE)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto_proveedor", x => new { x.id_proveedor, x.id_producto });
                    table.CheckConstraint("CK_producto_proveedor_plazo", "plazo_entrega_dias >= 0");
                    table.CheckConstraint("CK_producto_proveedor_precio_costo", "precio_costo > 0");
                    table.ForeignKey(
                        name: "FK_producto_proveedor_productos_id_producto",
                        column: x => x.id_producto,
                        principalTable: "productos",
                        principalColumn: "id_producto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_producto_proveedor_proveedores_id_proveedor",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id_proveedor",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "detalle_orden_compra",
                columns: table => new
                {
                    id_detalle_orden = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cantidad_pedida = table.Column<int>(type: "int", nullable: false),
                    cantidad_recibida = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    precio_unitario = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    id_orden_compra = table.Column<int>(type: "int", nullable: false),
                    id_producto = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_orden_compra", x => x.id_detalle_orden);
                    table.CheckConstraint("CK_doc_cantidad_pedida", "cantidad_pedida > 0");
                    table.CheckConstraint("CK_doc_precio_unitario", "precio_unitario > 0");
                    table.CheckConstraint("CK_doc_recibida", "cantidad_recibida BETWEEN 0 AND cantidad_pedida");
                    table.ForeignKey(
                        name: "FK_detalle_orden_compra_ordenes_compra_id_orden_compra",
                        column: x => x.id_orden_compra,
                        principalTable: "ordenes_compra",
                        principalColumn: "id_orden_compra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_detalle_orden_compra_productos_id_producto",
                        column: x => x.id_producto,
                        principalTable: "productos",
                        principalColumn: "id_producto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recepciones",
                columns: table => new
                {
                    id_recepcion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    fecha = table.Column<DateTime>(type: "date", nullable: false),
                    numero_remito = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    tipo_comprobante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    numero_comprobante = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    importe = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    observaciones = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_orden_compra = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recepciones", x => x.id_recepcion);
                    table.ForeignKey(
                        name: "FK_recepciones_ordenes_compra_id_orden_compra",
                        column: x => x.id_orden_compra,
                        principalTable: "ordenes_compra",
                        principalColumn: "id_orden_compra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recepciones_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "detalle_venta",
                columns: table => new
                {
                    id_detalle_venta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    id_venta = table.Column<int>(type: "int", nullable: false),
                    id_producto = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_venta", x => x.id_detalle_venta);
                    table.CheckConstraint("CK_detalle_venta_cantidad", "cantidad > 0");
                    table.ForeignKey(
                        name: "FK_detalle_venta_productos_id_producto",
                        column: x => x.id_producto,
                        principalTable: "productos",
                        principalColumn: "id_producto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_detalle_venta_ventas_id_venta",
                        column: x => x.id_venta,
                        principalTable: "ventas",
                        principalColumn: "id_venta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "auditorias",
                columns: table => new
                {
                    id_auditoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha_hora = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    accion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    detalle = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    id_venta = table.Column<int>(type: "int", nullable: true),
                    id_orden_compra = table.Column<int>(type: "int", nullable: true),
                    id_recepcion = table.Column<int>(type: "int", nullable: true),
                    id_pago_proveedor = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auditorias", x => x.id_auditoria);
                    table.ForeignKey(
                        name: "FK_auditorias_ordenes_compra_id_orden_compra",
                        column: x => x.id_orden_compra,
                        principalTable: "ordenes_compra",
                        principalColumn: "id_orden_compra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auditorias_pagos_proveedor_id_pago_proveedor",
                        column: x => x.id_pago_proveedor,
                        principalTable: "pagos_proveedor",
                        principalColumn: "id_pago_proveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auditorias_recepciones_id_recepcion",
                        column: x => x.id_recepcion,
                        principalTable: "recepciones",
                        principalColumn: "id_recepcion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auditorias_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auditorias_ventas_id_venta",
                        column: x => x.id_venta,
                        principalTable: "ventas",
                        principalColumn: "id_venta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "detalle_recepcion",
                columns: table => new
                {
                    id_detalle_recepcion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cantidad_recibida = table.Column<int>(type: "int", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    id_recepcion = table.Column<int>(type: "int", nullable: false),
                    id_detalle_orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_recepcion", x => x.id_detalle_recepcion);
                    table.CheckConstraint("CK_detalle_recepcion_cantidad", "cantidad_recibida > 0");
                    table.ForeignKey(
                        name: "FK_detalle_recepcion_detalle_orden_compra_id_detalle_orden",
                        column: x => x.id_detalle_orden,
                        principalTable: "detalle_orden_compra",
                        principalColumn: "id_detalle_orden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_detalle_recepcion_recepciones_id_recepcion",
                        column: x => x.id_recepcion,
                        principalTable: "recepciones",
                        principalColumn: "id_recepcion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_cuenta_proveedor",
                columns: table => new
                {
                    id_movimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    tipo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    importe = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    saldo_resultante = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    id_cuenta_proveedor = table.Column<int>(type: "int", nullable: false),
                    id_recepcion = table.Column<int>(type: "int", nullable: true),
                    id_pago_proveedor = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_cuenta_proveedor", x => x.id_movimiento);
                    table.CheckConstraint("CK_mov_importe", "importe > 0");
                    table.CheckConstraint("CK_mov_origen", "(tipo = 'DEBITO' AND id_recepcion IS NOT NULL) OR (tipo = 'CREDITO' AND id_pago_proveedor IS NOT NULL)");
                    table.CheckConstraint("CK_mov_tipo", "tipo IN ('DEBITO','CREDITO')");
                    table.ForeignKey(
                        name: "FK_movimientos_cuenta_proveedor_cuentas_corrientes_proveedor_id_cuenta_proveedor",
                        column: x => x.id_cuenta_proveedor,
                        principalTable: "cuentas_corrientes_proveedor",
                        principalColumn: "id_cuenta_proveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimientos_cuenta_proveedor_pagos_proveedor_id_pago_proveedor",
                        column: x => x.id_pago_proveedor,
                        principalTable: "pagos_proveedor",
                        principalColumn: "id_pago_proveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimientos_cuenta_proveedor_recepciones_id_recepcion",
                        column: x => x.id_recepcion,
                        principalTable: "recepciones",
                        principalColumn: "id_recepcion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aud_fecha",
                table: "auditorias",
                column: "fecha_hora",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_auditorias_id_orden_compra",
                table: "auditorias",
                column: "id_orden_compra");

            migrationBuilder.CreateIndex(
                name: "IX_auditorias_id_pago_proveedor",
                table: "auditorias",
                column: "id_pago_proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_auditorias_id_recepcion",
                table: "auditorias",
                column: "id_recepcion");

            migrationBuilder.CreateIndex(
                name: "IX_auditorias_id_usuario",
                table: "auditorias",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_auditorias_id_venta",
                table: "auditorias",
                column: "id_venta");

            migrationBuilder.CreateIndex(
                name: "IX_clientes_codigo",
                table: "clientes",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_clientes_cuit",
                table: "clientes",
                column: "cuit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cuentas_corrientes_id_cliente",
                table: "cuentas_corrientes",
                column: "id_cliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cuentas_corrientes_proveedor_id_proveedor",
                table: "cuentas_corrientes_proveedor",
                column: "id_proveedor",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_detalle_orden_compra_id_producto",
                table: "detalle_orden_compra",
                column: "id_producto");

            migrationBuilder.CreateIndex(
                name: "UQ_doc_producto",
                table: "detalle_orden_compra",
                columns: new[] { "id_orden_compra", "id_producto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_detalle_recepcion_id_detalle_orden",
                table: "detalle_recepcion",
                column: "id_detalle_orden");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_recepcion_id_recepcion",
                table: "detalle_recepcion",
                column: "id_recepcion");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_venta_id_producto",
                table: "detalle_venta",
                column: "id_producto");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_venta_id_venta",
                table: "detalle_venta",
                column: "id_venta");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_permiso_id_permiso",
                table: "grupo_permiso",
                column: "id_permiso");

            migrationBuilder.CreateIndex(
                name: "IX_grupos_codigo",
                table: "grupos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_mov_cuenta",
                table: "movimientos_cuenta_proveedor",
                columns: new[] { "id_cuenta_proveedor", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_cuenta_proveedor_id_pago_proveedor",
                table: "movimientos_cuenta_proveedor",
                column: "id_pago_proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_cuenta_proveedor_id_recepcion",
                table: "movimientos_cuenta_proveedor",
                column: "id_recepcion");

            migrationBuilder.CreateIndex(
                name: "IX_oc_estado",
                table: "ordenes_compra",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_oc_proveedor",
                table: "ordenes_compra",
                column: "id_proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_ordenes_compra_id_usuario_aprobador",
                table: "ordenes_compra",
                column: "id_usuario_aprobador");

            migrationBuilder.CreateIndex(
                name: "IX_ordenes_compra_id_usuario_emisor",
                table: "ordenes_compra",
                column: "id_usuario_emisor");

            migrationBuilder.CreateIndex(
                name: "IX_ordenes_compra_numero",
                table: "ordenes_compra",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagos_id_cuenta_corriente",
                table: "pagos",
                column: "id_cuenta_corriente");

            migrationBuilder.CreateIndex(
                name: "IX_pagos_proveedor_id_proveedor",
                table: "pagos_proveedor",
                column: "id_proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_pagos_proveedor_id_usuario",
                table: "pagos_proveedor",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_pagos_proveedor_numero",
                table: "pagos_proveedor",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permisos_codigo",
                table: "permisos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_producto_proveedor_id_producto",
                table: "producto_proveedor",
                column: "id_producto");

            migrationBuilder.CreateIndex(
                name: "IX_productos_codigo",
                table: "productos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_productos_id_rubro",
                table: "productos",
                column: "id_rubro");

            migrationBuilder.CreateIndex(
                name: "IX_proveedores_codigo",
                table: "proveedores",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_proveedores_cuit",
                table: "proveedores",
                column: "cuit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rec_orden",
                table: "recepciones",
                column: "id_orden_compra");

            migrationBuilder.CreateIndex(
                name: "IX_recepciones_id_usuario",
                table: "recepciones",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_recepciones_numero",
                table: "recepciones",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rubros_codigo",
                table: "rubros",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuario_grupo_id_grupo",
                table: "usuario_grupo",
                column: "id_grupo");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_email",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_usuario",
                table: "usuarios",
                column: "usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ventas_id_cliente",
                table: "ventas",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "IX_ventas_id_usuario",
                table: "ventas",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_ventas_numero",
                table: "ventas",
                column: "numero",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auditorias");

            migrationBuilder.DropTable(
                name: "detalle_recepcion");

            migrationBuilder.DropTable(
                name: "detalle_venta");

            migrationBuilder.DropTable(
                name: "grupo_permiso");

            migrationBuilder.DropTable(
                name: "movimientos_cuenta_proveedor");

            migrationBuilder.DropTable(
                name: "pagos");

            migrationBuilder.DropTable(
                name: "parametros");

            migrationBuilder.DropTable(
                name: "producto_proveedor");

            migrationBuilder.DropTable(
                name: "usuario_grupo");

            migrationBuilder.DropTable(
                name: "detalle_orden_compra");

            migrationBuilder.DropTable(
                name: "ventas");

            migrationBuilder.DropTable(
                name: "permisos");

            migrationBuilder.DropTable(
                name: "cuentas_corrientes_proveedor");

            migrationBuilder.DropTable(
                name: "pagos_proveedor");

            migrationBuilder.DropTable(
                name: "recepciones");

            migrationBuilder.DropTable(
                name: "cuentas_corrientes");

            migrationBuilder.DropTable(
                name: "grupos");

            migrationBuilder.DropTable(
                name: "productos");

            migrationBuilder.DropTable(
                name: "ordenes_compra");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "rubros");

            migrationBuilder.DropTable(
                name: "proveedores");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
