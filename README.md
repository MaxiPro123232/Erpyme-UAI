# ERPyME – Sistema de gestión para PyMEs (compras, ventas, stock y seguridad)

Solución de Visual Studio en **C# (.NET 8, Windows Forms)** con base de datos **SQL Server**.
Sigue la arquitectura en capas y los diagramas del documento del Trabajo de Diploma (punto 12.4).

## Cómo ponerla en marcha

1. **Cadena de conexión**: por defecto apunta a SQL Server Express local con autenticación de Windows:
   `Server=.\SQLEXPRESS2022;Database=ERPyME;Trusted_Connection=True;...`
   Si tu instancia se llama distinto, cambiala en `src/ERPyME.Persistencia/ConexionBD.cs` (propiedad `CadenaConexion`).
2. Abrir `ERPyME.sln` con Visual Studio 2022 (carga de trabajo "Desarrollo de escritorio de .NET").
   Visual Studio descarga solo los paquetes NuGet (`Microsoft.Data.SqlClient` y Entity Framework Core) al compilar.
3. Dejar **ERPyME.Presentacion** como proyecto de inicio y ejecutar con F5.
4. **Base de datos**: se crea sola. Al iniciar sesión por primera vez, Entity Framework Core crea la base indicada
   en la cadena de conexión con todas las tablas y carga los datos de prueba (`BD/02_Datos_Iniciales.sql`).
   No hace falta ejecutar nada en SQL Server Management Studio.

### Base de datos con Entity Framework Core

- El esquema está modelado en `src/ERPyME.Persistencia/ERPyMEContext.cs` (clases de tablas en `Modelo/`) y es el
  mismo que el de `BD/01_Crear_Base.sql`. Los repositorios siguen usando ADO.NET sobre esas tablas.
- `InicializadorBD` aplica las migraciones pendientes (`Migraciones/`) al arrancar. Si la base ya existía porque
  se creó antes con los scripts, la reconoce y no vuelve a crear las tablas.
- Para cambiar el esquema: modificar el modelo y generar una migración nueva (se aplica sola en el próximo inicio):

  ```
  dotnet ef migrations add NombreDelCambio --project src/ERPyME.Persistencia --output-dir Migraciones
  ```

- Los scripts de `BD/` se conservan como referencia; `02_Datos_Iniciales.sql` va embebido en el ensamblado y se usa
  para cargar los datos de prueba cuando la base está vacía.

### Usuarios de prueba

| Usuario  | Clave        | Grupo                    | Qué puede hacer |
|----------|--------------|--------------------------|-----------------|
| admin    | admin123     | Administradores          | Todo |
| jcompras | compras123   | Responsables de compras  | Proveedores, órdenes de compra, cuenta corriente, productos y rubros |
| gerencia | gerencia123  | Gerencia                 | Aprobar o rechazar órdenes (RN13) |
| deposito | deposito123  | Depósito                 | Recepción de mercadería y stock |
| vendedor | ventas123    | Ventas                   | Ventas, clientes y cobros, stock |

Cada usuario puede cambiar su clave con el botón "Cambiar clave" del panel del usuario, abajo a la izquierda de la ventana principal (o haciendo clic en su nombre → "Cambiar mi clave…"). La pantalla de inicio de sesión ya no muestra los usuarios de prueba.

Para probar la regla RN13: la orden **OC-0013** fue emitida por `jcompras` y está pendiente de aprobación;
hay que entrar con `gerencia` (o `admin`) para aprobarla.

## Estructura (igual a la arquitectura del punto 12.4.12.1)

| Proyecto / espacio de nombres | Contenido |
|-------------------------------|-----------|
| `ERPyME.Presentacion` | Pantallas (Windows Forms, cada una con su `.Designer.cs`): login, ventana principal, proveedores, órdenes de compra, recepción, cuenta corriente, stock, productos y rubros, ventas, clientes, reportes, usuarios, auditoría y backup. Controles propios en `Controles/` (`Grilla`, `Paginador`, `BotonModerno`, …) |
| `ERPyME.Aplicacion`   | Controladores de los casos de uso (`ControladorRecepcion`, `ControladorOrdenCompra`, …), `Sesion` (Singleton) y `Reportes/` con el patrón Factory (`FabricaReportes` crea cada `Reporte` según su `TipoReporte`) |
| `ERPyME.Dominio`      | Entidades con atributos públicos y reglas de negocio; `Estados/` con el patrón State de la orden de compra; `ComponentePermiso`, `Permiso` y `Grupo` con el patrón Composite de permisos |
| `ERPyME.Persistencia` | Repositorios con ADO.NET, `ConexionBD` (Singleton, conexión y transacciones) y modelo de Entity Framework Core (`ERPyMEContext`, migraciones) que crea la base |
| `ERPyME.Pruebas`      | Pruebas unitarias MSTest del Anexo I (ruta básica de confirmar orden y clases de equivalencia de recepción y pago): `dotnet test src/ERPyME.Pruebas` |
| `BD/`                 | Scripts SQL: `01` creación, `02` datos de prueba, `03` auditoría (Anexo F), `04` resguardo y `resguardo.bat` (Anexo H), `05` restauración, `06` reportes de compras (Anexo G) |

## Qué está hecho

**Compras (iteración 2):**
- CU01 Iniciar sesión con clave en SHA-256 y permisos por grupo.
- Inicio con indicadores (pendientes de aprobación, por recibir, bajo stock mínimo, deuda con proveedores) y actividad reciente.
- CU12 Gestionar proveedores: alta, modificación, validación de CUIT (RN20), productos que provee, desactivación (RN21).
- CU17 Gestionar órdenes de compra: listado con filtros por estado, nueva orden con totales en vivo, sugerencia de reposición, aviso de monto límite.
- CU18 Aprobar orden de compra: aprobar/rechazar, quien emite no puede aprobar (RN13).
- Envío, anulación y cierre con faltante según el estado (patrón State, RN17).
- **CU19 Registrar recepción de mercadería (core)**: recepción total o parcial, validación en vivo de lo pendiente (RN15),
  aumento de stock (RN02), débito en la cuenta corriente (RN18), cambio de estado (RN16), todo en una transacción (RNF16).
- CU20 Gestionar cuenta corriente de proveedor: movimientos, saldos y registro de pagos (RN19).
- CU14 Consultar stock con filtro de productos bajo mínimo.
- ABM de productos (módulo `PRODUCTOS`, administradores y responsables de compras): alta con código automático
  (`P0001`…), rubro, precio, stock inicial y mínimo; modificación (el stock ya no se edita: lo mueven recepciones y
  ventas) y baja lógica. ABM de rubros desde el botón "Rubros" (no se puede desactivar un rubro con productos activos).
- Editar una orden en borrador (proveedor, entrega, observaciones e ítems) desde el detalle de la orden, y confirmarla.
- Cargar el comprobante de una recepción registrada sin factura (Cuenta corriente → "Comprobantes pendientes"):
  al cargarlo se debita la deuda con el proveedor (RN18).

**Ventas y clientes (iteración 3):**
- Gestionar clientes: alta, modificación, validación de CUIT/CUIL, desactivación (no si tienen saldo), cuenta corriente con
  ventas pendientes y cobros.
- Registrar venta: cliente, productos con control de stock en vivo (RN01), forma de pago; al contado queda pagada y en
  cuenta corriente se puede registrar una entrega y el resto se debita al cliente. Todo en una transacción (RNF16).
  El cliente y los productos se eligen escribiendo el código en el combo o con "Buscar" (busca por código, nombre,
  descripción o rubro, sin importar mayúsculas ni tildes).
- Datos de la empresa (menú Administración → Empresa, módulo `EMPRESA` de los administradores): razón social, CUIT,
  condición frente al IVA, Ingresos Brutos, inicio de actividades, domicilio, teléfono, email y punto de venta. Se guardan
  en `parametros` (`EMPRESA_*`), quedan en la auditoría y encabezan los listados impresos (reportes y auditoría).
- Impuestos (IVA, Argentina): el tipo de factura sale de la condición frente al IVA de la empresa (pantalla Empresa,
  por defecto Responsable Inscripto) y del cliente: un Responsable Inscripto emite **A** a
  Responsables Inscriptos y Monotributistas y **B** a Consumidores Finales y Exentos; Monotributistas y Exentos emiten
  **C**. Los precios son finales (IVA incluido) y cada producto tiene su alícuota (21 %, 10,5 %, 27 % o 0 %). En la A se
  discrimina el neto gravado y el IVA por alícuota; en la B se informa el IVA contenido (Ley 27.743); la C no lleva IVA.
  La venta guarda tipo de factura, neto e IVA (`Dominio/Fiscal.cs`).
- Consultar ventas con filtros por período, estado y texto; detalle y anulación con motivo (devuelve el stock y quita
  el saldo pendiente de la cuenta corriente).
- Registrar cobros: se acreditan en la cuenta del cliente y se imputan a sus ventas pendientes más antiguas.

**Interfaz:**
- Ícono propio de la aplicación (`Recursos/erpyme.ico`) en el ejecutable y en todas las ventanas.
- Menú lateral contraíble con el botón ☰ (se abre y se cierra con una animación suave; si Windows tiene las animaciones
  desactivadas, el cambio es inmediato): contraído muestra solo los íconos (el nombre aparece al pasar el mouse) y la
  preferencia se recuerda para cada usuario de Windows.

**Grillas y filtros (en todas las pantallas de consulta):**
- Ordenamiento con un clic en el encabezado de la columna; importes, cantidades y fechas se ordenan por su valor.
- Paginación con el control `Paginador` ("Mostrando 1–50 de 230", primera/anterior/siguiente/última y 25, 50 o 100
  filas por página). La impresión y la exportación incluyen siempre todas las filas, no solo la página.
- Baja lógica: Proveedores, Clientes, Usuarios, Productos y Rubros tienen el filtro "Activos / Inactivos / Todos".
- Las altas y modificaciones se hacen en ventanas modales (con dueño); las consultas se muestran dentro de la ventana
  principal, así el usuario trabaja siempre en una sola ventana.

**Reportes, seguridad y auditoría (iteraciones 3 y 4):**
- Reportes: compras por proveedor, órdenes de compra, ventas por cliente, productos más vendidos, stock valorizado y
  saldos de cuentas corrientes; con exportación a Excel (.xlsx real: importes, cantidades y fechas como números, con
  filtros y títulos fijos) e impresión con vista previa. Se filtran por período y
  los que listan proveedores, clientes o productos también por "Solo activos / Activos e inactivos" (con la columna
  "Activo"). El encabezado impreso muestra los filtros con los que se generó el reporte.
- Gráficos en los reportes: el selector "Tabla · Barras · Torta" muestra el reporte como gráfico de barras horizontales o
  de torta (anillo), animado y con el valor al pasar el mouse. Se elige qué medir ("Valor": cualquier columna numérica o
  la cantidad de registros) y por qué columna agrupar ("Agrupar por"). La torta muestra las 8 mayores porciones y
  agrupa el resto en "Otros"; las barras, las 15 mayores. El gráfico se imprime con "Imprimir" y se guarda como PNG.
  Con "Exportar a Excel" desde la vista de barras o torta, el libro trae una hoja "Gráfico" con la tabla resumida
  (con total y participación) y el mismo gráfico como gráfico nativo de Excel, editable; y la hoja "Datos" con el
  reporte completo (`Controles/ExportadorExcel.cs`, sin librerías externas).
- Panel del usuario (abajo a la izquierda): nombre completo, grupo y botones "Cambiar clave" y "Salir".
- Usuarios y permisos: alta y modificación de usuarios (clave SHA-256 con mínimo 8 caracteres, letras y números, distinta de la anterior),
  grupos y permisos por grupo. No se puede desactivar el propio usuario ni dejar el sistema sin administrador.
- Permisos detallados por acción (`Dominio/CatalogoPermisos.cs`): cada módulo tiene sus acciones con código
  `MODULO.ACCION` (por ejemplo `CLIENTES.VER`, `CLIENTES.AGREGAR`, `CLIENTES.MODIFICAR`, `CLIENTES.DESACTIVAR`,
  `CLIENTES.COBRAR`; `COMPRAS.APROBAR`; cada reporte por separado; `BACKUP.RESTAURAR`...). Al editar un usuario se
  eligen sus grupos a la izquierda y, a la derecha, se ven todos los módulos con sus acciones: lo que dan los grupos
  aparece marcado en gris y se le pueden sumar acciones sueltas solo a ese usuario (tabla `usuario_permiso`). Los
  permisos del usuario son la suma de los de sus grupos y los propios. Al grupo se le asignan las acciones con el mismo
  editor. Cada pantalla muestra solo los botones de las acciones permitidas (sin "Modificar" el diálogo se abre de
  solo consulta; sin "Activar / desactivar" la casilla Activo queda bloqueada) y los controladores vuelven a
  controlar cada operación. La migración `PermisosDetallados` convierte los permisos viejos por módulo en sus
  acciones equivalentes. Los cambios de permisos se aplican cuando el usuario vuelve a iniciar sesión.
- Grupos compuestos (patrón Composite, `Dominio/ComponentePermiso.cs`, `Permiso.cs`, `Grupo.cs`): `ComponentePermiso`
  es el componente, `Permiso` la hoja y `Grupo` el compuesto, que contiene permisos y otros grupos (tabla
  `grupo_subgrupo`, migración `GruposCompuestos`). `Usuario.TienePermiso` le pregunta a cada grupo activo si
  `Contiene` el permiso y el grupo delega la pregunta en sus hijos, sin importar cuántos niveles tenga. Al editar un
  grupo se eligen a la izquierda los grupos que incluye; no se puede formar un ciclo (un grupo dentro de sí mismo,
  directa o indirectamente).
- Auditoría: consulta por período, usuario y texto, con exportación e impresión (el encabezado impreso incluye los tres
  filtros). Se auditan todas las operaciones de escritura (ventas, cobros, compras, recepciones, pagos, productos,
  rubros, usuarios, grupos, backups, reportes generados con sus filtros).
- Backup (módulo `BACKUP`, lo tienen los administradores): backup completo de la base con `BACKUP DATABASE`, manual o
  automático. Con el sistema abierto se revisa cada 5 minutos si pasó la frecuencia configurada (por defecto una vez
  por día) y se hace en segundo plano, sin frenar el trabajo. Se guarda en `C:\ERPyME\Backups` como
  `ERPyME_aaaammdd_hhmmss.bak` y se conservan los últimos 10 (los más viejos se borran). La configuración se guarda en
  la tabla `parametros` (`BACKUP_*`) y cada backup queda en la auditoría. La carpeta tiene que estar en el equipo de
  SQL Server y su servicio tiene que poder escribir en ella (si no, el sistema lo informa).
- Restaurar backup (misma pantalla y permiso): se elige un backup de la lista y, después de confirmar, se verifica el
  archivo (`RESTORE VERIFYONLY`, que sea de esta base), se hace un backup del estado actual para poder volver atrás y se
  restaura (`RESTORE DATABASE ... WITH REPLACE`). Los demás usuarios conectados se desconectan y, al terminar, hay que
  volver a iniciar sesión.
- Auditoría de cambios y de sesiones (Anexo F, `BD/03_Auditoria.sql`, lo aplica la migración `AuditoriaYReportes`): los
  triggers `TR_ordenes_compra_auditoria` y `TR_detalle_orden_compra_auditoria` guardan en `auditoria_cambios` cada campo
  que cambia (valor anterior y nuevo) con el usuario del sistema, que `ConexionBD.EstablecerUsuario` informa a SQL Server
  con `SESSION_CONTEXT` (sin sesión queda el login de SQL Server). Cada ingreso, intento fallido (con el motivo) y salida
  queda en `auditoria_sesiones` con el equipo. Reportes: A1 «Historial» en el detalle de la orden (permiso
  `AUDITORIA.VER`) y A2 «Inicios y cierres de sesión» en Reportes.
- Reportes de compras con procedimientos almacenados (Anexo G, `BD/06_Reportes.sql`): R1 «Compras y cumplimiento por
  proveedor», R2 «Antigüedad de la deuda con proveedores» (los pagos cancelan primero los débitos más viejos) y R3
  «Reposición sugerida» (sugerido = 2 × mínimo − stock − pendiente, proveedor más barato y, a igual costo, el más rápido).
- Resguardo programado (Anexo H): `BD/04_Resguardo.sql` pasa la base a recuperación completa (FULL) y crea
  `sp_resguardo_erpyme` (COMPLETO, DIFERENCIAL o LOG con `CHECKSUM` y `RESTORE VERIFYONLY`), `resguardos_control` y
  `vw_estado_resguardos`; `BD/resguardo.bat` lo ejecuta desde el Programador de tareas, copia al NAS y aplica la
  retención; `BD/05_Restauracion.sql` es la plantilla de restauración y de la prueba mensual. Ejecutar `04` solo si se
  programan también los resguardos LOG (con FULL el registro crece hasta resguardarlo). El backup automático de la
  aplicación hace resguardos completos: con los dos activos, cada uno pasa a ser la base de los diferenciales siguientes.

## Diferencias menores con el diagrama de clases

Para que funcione en C# se agregaron algunos elementos que conviene sumar al diagrama:
- `ConexionBD.CrearComando(sql)` y `ConexionBD.ProbarConexion()`: en ADO.NET cada comando debe asociarse a la transacción en curso.
- `ControladorRecepcion.RegistrarRecepcion(...)` recibe además las observaciones de la recepción (parámetro opcional).
- En `Usuario`, el atributo `usuario` se llama `NombreUsuario` (en C# un miembro no puede llamarse igual que su clase).
- Clase auxiliar `Operacion` (capa de aplicación) que ejecuta las operaciones de escritura dentro de una transacción.
- Excepción `ReglaNegocioException` para distinguir los errores de reglas de negocio de los técnicos.
