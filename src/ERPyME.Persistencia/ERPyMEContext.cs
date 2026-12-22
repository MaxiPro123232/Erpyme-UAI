using System.Text;
using ERPyME.Persistencia.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERPyME.Persistencia
{
    /// <summary>
    /// Modelo de Entity Framework Core con el esquema de la base ERPyME (iteraciones 1 y 2).
    /// Se usa para crear y actualizar la base automáticamente (migraciones); los repositorios
    /// siguen trabajando con ADO.NET sobre las mismas tablas.
    /// </summary>
    public class ERPyMEContext : DbContext
    {
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<GrupoPermiso> GruposPermisos { get; set; }
        public DbSet<GrupoSubgrupo> GruposSubgrupos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<UsuarioGrupo> UsuariosGrupos { get; set; }
        public DbSet<UsuarioPermiso> UsuariosPermisos { get; set; }
        public DbSet<Rubro> Rubros { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<CuentaCorriente> CuentasCorrientes { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<ProductoProveedor> ProductosProveedor { get; set; }
        public DbSet<OrdenCompra> OrdenesCompra { get; set; }
        public DbSet<DetalleOrdenCompra> DetallesOrdenCompra { get; set; }
        public DbSet<Recepcion> Recepciones { get; set; }
        public DbSet<DetalleRecepcion> DetallesRecepcion { get; set; }
        public DbSet<CuentaCorrienteProveedor> CuentasCorrientesProveedor { get; set; }
        public DbSet<PagoProveedor> PagosProveedor { get; set; }
        public DbSet<MovimientoCuentaProveedor> MovimientosCuentaProveedor { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
        public DbSet<Parametro> Parametros { get; set; }

        /// <summary>Usa la misma cadena de conexión que el resto de la aplicación (ConexionBD.CadenaConexion).</summary>
        protected override void OnConfiguring(DbContextOptionsBuilder opciones)
        {
            if (!opciones.IsConfigured) opciones.UseSqlServer(ConexionBD.CadenaConexion);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder convenciones)
        {
            // Igual que el script original: textos VARCHAR e importes DECIMAL(12,2)
            convenciones.Properties<string>().AreUnicode(false);
            convenciones.Properties<decimal>().HavePrecision(12, 2);
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            ConfigurarSeguridad(mb);
            ConfigurarProductos(mb);
            ConfigurarVentas(mb);
            ConfigurarCompras(mb);
            ConfigurarGenerales(mb);

            foreach (IMutableEntityType entidad in mb.Model.GetEntityTypes())
            {
                // Columnas en snake_case (IdOrdenCompra -> id_orden_compra), salvo las que ya tienen nombre explícito
                foreach (IMutableProperty propiedad in entidad.GetProperties())
                    if (propiedad.FindAnnotation(RelationalAnnotationNames.ColumnName) == null)
                        propiedad.SetColumnName(SnakeCase(propiedad.Name));

                // Las claves foráneas del script no borran en cascada (NO ACTION)
                foreach (IMutableForeignKey fk in entidad.GetForeignKeys())
                    fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        private static void ConfigurarSeguridad(ModelBuilder mb)
        {
            mb.Entity<Permiso>(e =>
            {
                e.ToTable("permisos");
                e.HasKey(x => x.IdPermiso);
                e.Property(x => x.Codigo).HasMaxLength(50).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255).IsRequired();
                e.HasIndex(x => x.Codigo).IsUnique();
            });

            mb.Entity<Grupo>(e =>
            {
                e.ToTable("grupos");
                e.HasKey(x => x.IdGrupo);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255);
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.Codigo).IsUnique();
            });

            mb.Entity<GrupoPermiso>(e =>
            {
                e.ToTable("grupo_permiso");
                e.HasKey(x => new { x.IdGrupo, x.IdPermiso }).HasName("PK_grupo_permiso");
                e.HasOne<Grupo>().WithMany().HasForeignKey(x => x.IdGrupo);
                e.HasOne<Permiso>().WithMany().HasForeignKey(x => x.IdPermiso);
            });

            mb.Entity<GrupoSubgrupo>(e =>
            {
                e.ToTable("grupo_subgrupo");
                e.HasKey(x => new { x.IdGrupo, x.IdSubgrupo }).HasName("PK_grupo_subgrupo");
                e.HasOne<Grupo>().WithMany().HasForeignKey(x => x.IdGrupo).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Grupo>().WithMany().HasForeignKey(x => x.IdSubgrupo).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_grupo_subgrupo_distinto", "id_grupo <> id_subgrupo"));
            });

            mb.Entity<Usuario>(e =>
            {
                e.ToTable("usuarios");
                e.HasKey(x => x.IdUsuario);
                e.Property(x => x.NombreUsuario).HasColumnName("usuario").HasMaxLength(50).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.Property(x => x.Apellido).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.ClaveHash).HasMaxLength(255).IsRequired();   // SHA-256 en hexadecimal (RNF15)
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.NombreUsuario).IsUnique();
                e.HasIndex(x => x.Email).IsUnique();
            });

            mb.Entity<UsuarioGrupo>(e =>
            {
                e.ToTable("usuario_grupo");
                e.HasKey(x => new { x.IdUsuario, x.IdGrupo }).HasName("PK_usuario_grupo");
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                e.HasOne<Grupo>().WithMany().HasForeignKey(x => x.IdGrupo);
            });

            mb.Entity<UsuarioPermiso>(e =>
            {
                e.ToTable("usuario_permiso");
                e.HasKey(x => new { x.IdUsuario, x.IdPermiso }).HasName("PK_usuario_permiso");
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                e.HasOne<Permiso>().WithMany().HasForeignKey(x => x.IdPermiso);
            });
        }

        private static void ConfigurarProductos(ModelBuilder mb)
        {
            mb.Entity<Rubro>(e =>
            {
                e.ToTable("rubros");
                e.HasKey(x => x.IdRubro);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255);
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.Codigo).IsUnique();
            });

            mb.Entity<Producto>(e =>
            {
                e.ToTable("productos", t =>
                {
                    t.HasCheckConstraint("CK_productos_precio", "precio >= 0");
                    t.HasCheckConstraint("CK_productos_stock_actual", "stock_actual >= 0");
                    t.HasCheckConstraint("CK_productos_stock_minimo", "stock_minimo >= 0");
                });
                e.HasKey(x => x.IdProducto);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255);
                e.Property(x => x.StockActual).HasDefaultValue(0);
                e.Property(x => x.StockMinimo).HasDefaultValue(0);
                e.Property(x => x.AlicuotaIva).HasPrecision(5, 2).HasDefaultValue(21m);
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasOne<Rubro>().WithMany().HasForeignKey(x => x.IdRubro);
            });
        }

        private static void ConfigurarVentas(ModelBuilder mb)
        {
            mb.Entity<Cliente>(e =>
            {
                e.ToTable("clientes", t => t.HasCheckConstraint("CK_clientes_descuento",
                    "porcentaje_descuento >= 0 AND porcentaje_descuento < 100"));   // RN22
                e.HasKey(x => x.IdCliente);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
                e.Property(x => x.Cuit).HasMaxLength(20).IsRequired();
                e.Property(x => x.Telefono).HasMaxLength(30);
                e.Property(x => x.Email).HasMaxLength(150);
                e.Property(x => x.Direccion).HasMaxLength(200);
                e.Property(x => x.CondicionIva).HasMaxLength(30).IsRequired().HasDefaultValue("Consumidor Final");
                e.Property(x => x.PorcentajeDescuento).HasPrecision(5, 2).HasDefaultValue(0m);   // RN22
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasIndex(x => x.Cuit).IsUnique();
            });

            mb.Entity<CuentaCorriente>(e =>
            {
                e.ToTable("cuentas_corrientes");
                e.HasKey(x => x.IdCuentaCorriente);
                e.Property(x => x.SaldoAnterior).HasDefaultValue(0m);
                e.Property(x => x.Debitos).HasDefaultValue(0m);
                e.Property(x => x.Creditos).HasDefaultValue(0m);
                e.Property(x => x.SaldoActual).HasDefaultValue(0m);
                e.Property(x => x.Estado).HasMaxLength(30).IsRequired().HasDefaultValue("ACTIVA");
                e.HasIndex(x => x.IdCliente).IsUnique();
                e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.IdCliente);
            });

            mb.Entity<Pago>(e =>
            {
                e.ToTable("pagos", t => t.HasCheckConstraint("CK_pagos_importe", "importe > 0"));
                e.HasKey(x => x.IdPago);
                e.Property(x => x.Fecha).HasColumnType("date");
                e.Property(x => x.FormaPago).HasMaxLength(50).IsRequired();
                e.Property(x => x.Observaciones).HasMaxLength(255);
                e.HasOne<CuentaCorriente>().WithMany().HasForeignKey(x => x.IdCuentaCorriente);
            });

            mb.Entity<Venta>(e =>
            {
                e.ToTable("ventas");
                e.HasKey(x => x.IdVenta);
                e.Property(x => x.Numero).HasMaxLength(30).IsRequired();
                e.Property(x => x.Fecha).HasColumnType("date");
                e.Property(x => x.Estado).HasMaxLength(30).IsRequired();
                e.Property(x => x.FormaPago).HasMaxLength(50).IsRequired();
                e.Property(x => x.ImportePagado).HasDefaultValue(0m);
                e.Property(x => x.TipoFactura).HasMaxLength(1);
                e.Property(x => x.PorcentajeDescuento).HasPrecision(5, 2).HasDefaultValue(0m);   // RN22
                e.Property(x => x.ImporteDescuento).HasDefaultValue(0m);
                e.HasIndex(x => x.Numero).IsUnique();
                e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.IdCliente);
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
            });

            mb.Entity<DetalleVenta>(e =>
            {
                e.ToTable("detalle_venta", t => t.HasCheckConstraint("CK_detalle_venta_cantidad", "cantidad > 0"));
                e.HasKey(x => x.IdDetalleVenta);
                e.Property(x => x.AlicuotaIva).HasPrecision(5, 2).HasDefaultValue(21m);
                e.HasOne<Venta>().WithMany().HasForeignKey(x => x.IdVenta);
                e.HasOne<Producto>().WithMany().HasForeignKey(x => x.IdProducto);
            });
        }

        private static void ConfigurarCompras(ModelBuilder mb)
        {
            mb.Entity<Proveedor>(e =>
            {
                e.ToTable("proveedores");
                e.HasKey(x => x.IdProveedor);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
                e.Property(x => x.Cuit).HasMaxLength(20).IsRequired();   // RN20
                e.Property(x => x.CondicionIva).HasMaxLength(30);
                e.Property(x => x.CondicionPago).HasMaxLength(30);
                e.Property(x => x.Telefono).HasMaxLength(30);
                e.Property(x => x.Email).HasMaxLength(150);
                e.Property(x => x.Direccion).HasMaxLength(200);
                Activo(e.Property(x => x.Estado));
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasIndex(x => x.Cuit).IsUnique();
            });

            mb.Entity<ProductoProveedor>(e =>
            {
                e.ToTable("producto_proveedor", t =>
                {
                    t.HasCheckConstraint("CK_producto_proveedor_precio_costo", "precio_costo > 0");
                    t.HasCheckConstraint("CK_producto_proveedor_plazo", "plazo_entrega_dias >= 0");
                });
                e.HasKey(x => new { x.IdProveedor, x.IdProducto }).HasName("PK_producto_proveedor");
                e.Property(x => x.CodigoProveedor).HasMaxLength(30);
                e.Property(x => x.PlazoEntregaDias).HasDefaultValue(0);
                e.Property(x => x.FechaActualizacion).HasColumnType("date").HasDefaultValueSql("CAST(GETDATE() AS DATE)");
                e.HasOne<Proveedor>().WithMany().HasForeignKey(x => x.IdProveedor);
                e.HasOne<Producto>().WithMany().HasForeignKey(x => x.IdProducto);
            });

            mb.Entity<OrdenCompra>(e =>
            {
                e.ToTable("ordenes_compra", t =>
                {
                    t.HasCheckConstraint("CK_ordenes_compra_estado",
                        "estado IN ('BORRADOR','PENDIENTE_APROBACION','APROBADA','RECHAZADA',"
                        + "'ENVIADA','RECIBIDA_PARCIAL','RECIBIDA','CERRADA','ANULADA')");
                    t.HasCheckConstraint("CK_oc_aprobador",
                        "id_usuario_aprobador IS NULL OR id_usuario_aprobador <> id_usuario_emisor");   // RN13
                });
                e.HasKey(x => x.IdOrdenCompra);
                e.Property(x => x.Numero).HasMaxLength(30).IsRequired();
                e.Property(x => x.FechaEmision).HasColumnType("date");
                e.Property(x => x.FechaEntregaEsperada).HasColumnType("date");
                e.Property(x => x.Total).HasDefaultValue(0m);
                e.Property(x => x.Estado).HasMaxLength(30).IsRequired().HasDefaultValue("BORRADOR");
                e.Property(x => x.Motivo).HasMaxLength(255);
                e.Property(x => x.Observaciones).HasMaxLength(255);
                e.HasIndex(x => x.Numero).IsUnique();
                e.HasIndex(x => x.Estado).HasDatabaseName("IX_oc_estado");
                e.HasIndex(x => x.IdProveedor).HasDatabaseName("IX_oc_proveedor");
                e.HasOne<Proveedor>().WithMany().HasForeignKey(x => x.IdProveedor);
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuarioEmisor);
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuarioAprobador);
            });

            mb.Entity<DetalleOrdenCompra>(e =>
            {
                e.ToTable("detalle_orden_compra", t =>
                {
                    t.HasCheckConstraint("CK_doc_cantidad_pedida", "cantidad_pedida > 0");     // RN12
                    t.HasCheckConstraint("CK_doc_precio_unitario", "precio_unitario > 0");     // RN12
                    t.HasCheckConstraint("CK_doc_recibida", "cantidad_recibida BETWEEN 0 AND cantidad_pedida");   // RN15
                });
                e.HasKey(x => x.IdDetalleOrden);
                e.Property(x => x.CantidadRecibida).HasDefaultValue(0);
                e.HasIndex(x => new { x.IdOrdenCompra, x.IdProducto }).IsUnique().HasDatabaseName("UQ_doc_producto");
                e.HasOne<OrdenCompra>().WithMany().HasForeignKey(x => x.IdOrdenCompra);
                e.HasOne<Producto>().WithMany().HasForeignKey(x => x.IdProducto);
            });

            mb.Entity<Recepcion>(e =>
            {
                e.ToTable("recepciones");
                e.HasKey(x => x.IdRecepcion);
                e.Property(x => x.Numero).HasMaxLength(30).IsRequired();
                e.Property(x => x.Fecha).HasColumnType("date");
                e.Property(x => x.NumeroRemito).HasMaxLength(30).IsRequired();
                e.Property(x => x.TipoComprobante).HasMaxLength(20);
                e.Property(x => x.NumeroComprobante).HasMaxLength(30);
                e.Property(x => x.Observaciones).HasMaxLength(255);
                e.HasIndex(x => x.Numero).IsUnique();
                e.HasIndex(x => x.IdOrdenCompra).HasDatabaseName("IX_rec_orden");
                e.HasOne<OrdenCompra>().WithMany().HasForeignKey(x => x.IdOrdenCompra);
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
            });

            mb.Entity<DetalleRecepcion>(e =>
            {
                e.ToTable("detalle_recepcion", t => t.HasCheckConstraint("CK_detalle_recepcion_cantidad", "cantidad_recibida > 0"));
                e.HasKey(x => x.IdDetalleRecepcion);
                e.HasOne<Recepcion>().WithMany().HasForeignKey(x => x.IdRecepcion);
                e.HasOne<DetalleOrdenCompra>().WithMany().HasForeignKey(x => x.IdDetalleOrden);
            });

            mb.Entity<CuentaCorrienteProveedor>(e =>
            {
                e.ToTable("cuentas_corrientes_proveedor");
                e.HasKey(x => x.IdCuentaProveedor);
                e.Property(x => x.SaldoAnterior).HasDefaultValue(0m);
                e.Property(x => x.Debitos).HasDefaultValue(0m);
                e.Property(x => x.Creditos).HasDefaultValue(0m);
                e.Property(x => x.SaldoActual).HasDefaultValue(0m);
                e.Property(x => x.Estado).HasMaxLength(30).IsRequired().HasDefaultValue("ACTIVA");
                e.HasIndex(x => x.IdProveedor).IsUnique();
                e.HasOne<Proveedor>().WithMany().HasForeignKey(x => x.IdProveedor);
            });

            mb.Entity<PagoProveedor>(e =>
            {
                e.ToTable("pagos_proveedor", t => t.HasCheckConstraint("CK_pagos_proveedor_importe", "importe > 0"));   // RN19
                e.HasKey(x => x.IdPagoProveedor);
                e.Property(x => x.Numero).HasMaxLength(30).IsRequired();
                e.Property(x => x.Fecha).HasColumnType("date");
                e.Property(x => x.FormaPago).HasMaxLength(50).IsRequired();
                e.Property(x => x.Referencia).HasMaxLength(50);
                e.Property(x => x.Observaciones).HasMaxLength(255);
                e.HasIndex(x => x.Numero).IsUnique();
                e.HasOne<Proveedor>().WithMany().HasForeignKey(x => x.IdProveedor);
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
            });

            mb.Entity<MovimientoCuentaProveedor>(e =>
            {
                e.ToTable("movimientos_cuenta_proveedor", t =>
                {
                    t.HasCheckConstraint("CK_mov_tipo", "tipo IN ('DEBITO','CREDITO')");
                    t.HasCheckConstraint("CK_mov_importe", "importe > 0");
                    t.HasCheckConstraint("CK_mov_origen", "(tipo = 'DEBITO' AND id_recepcion IS NOT NULL)"
                                                         + " OR (tipo = 'CREDITO' AND id_pago_proveedor IS NOT NULL)");
                });
                e.HasKey(x => x.IdMovimiento);
                e.Property(x => x.Fecha).HasDefaultValueSql("SYSDATETIME()");
                e.Property(x => x.Tipo).HasMaxLength(10).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255);
                e.HasIndex(x => new { x.IdCuentaProveedor, x.Fecha }).HasDatabaseName("IX_mov_cuenta");
                e.HasOne<CuentaCorrienteProveedor>().WithMany().HasForeignKey(x => x.IdCuentaProveedor);
                e.HasOne<Recepcion>().WithMany().HasForeignKey(x => x.IdRecepcion);
                e.HasOne<PagoProveedor>().WithMany().HasForeignKey(x => x.IdPagoProveedor);
            });
        }

        private static void ConfigurarGenerales(ModelBuilder mb)
        {
            mb.Entity<Auditoria>(e =>
            {
                e.ToTable("auditorias");
                e.HasKey(x => x.IdAuditoria);
                e.Property(x => x.FechaHora).HasDefaultValueSql("SYSDATETIME()");
                e.Property(x => x.Accion).HasMaxLength(100).IsRequired();
                e.Property(x => x.Detalle).HasMaxLength(1000);   // entra la lista de permisos de un grupo completo
                e.HasIndex(x => x.FechaHora).IsDescending().HasDatabaseName("IX_aud_fecha");
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                e.HasOne<Venta>().WithMany().HasForeignKey(x => x.IdVenta);
                e.HasOne<OrdenCompra>().WithMany().HasForeignKey(x => x.IdOrdenCompra);
                e.HasOne<Recepcion>().WithMany().HasForeignKey(x => x.IdRecepcion);
                e.HasOne<PagoProveedor>().WithMany().HasForeignKey(x => x.IdPagoProveedor);
            });

            mb.Entity<Parametro>(e =>
            {
                e.ToTable("parametros");
                e.HasKey(x => x.Clave);
                e.Property(x => x.Clave).HasMaxLength(50);
                e.Property(x => x.Valor).HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasMaxLength(255);
            });
        }

        /// <summary>Columna "estado BIT NOT NULL DEFAULT 1"; EF envía siempre el valor de la propiedad.</summary>
        private static void Activo(PropertyBuilder<bool> estado)
        {
            estado.HasDefaultValue(true).ValueGeneratedNever();
        }

        private static string SnakeCase(string nombre)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < nombre.Length; i++)
            {
                if (char.IsUpper(nombre[i]) && i > 0) sb.Append('_');
                sb.Append(char.ToLowerInvariant(nombre[i]));
            }
            return sb.ToString();
        }
    }
}
