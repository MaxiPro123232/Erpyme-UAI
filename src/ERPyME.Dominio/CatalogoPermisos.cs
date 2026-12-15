using System.Collections.Generic;
using System.Linq;

namespace ERPyME.Dominio
{
    /// <summary>Una acción que se puede permitir dentro de un módulo (por ejemplo "Agregar" en Clientes).</summary>
    public class AccionPermiso
    {
        /// <summary>Código completo del permiso, "MODULO.ACCION" (por ejemplo CLIENTES.AGREGAR).</summary>
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public string Ayuda { get; private set; }

        public AccionPermiso(string codigo, string nombre, string ayuda = null)
        {
            Codigo = codigo;
            Nombre = nombre;
            Ayuda = ayuda;
        }
    }

    /// <summary>Un módulo del sistema con las acciones que se pueden permitir en él.</summary>
    public class ModuloPermiso
    {
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public string Seccion { get; private set; }
        public List<AccionPermiso> Acciones { get; private set; }

        /// <summary>Acción "Consultar" del módulo (la base para entrar a la pantalla), o null si el módulo no la tiene.</summary>
        public AccionPermiso Consultar
        {
            get { return Acciones.FirstOrDefault(a => a.Codigo == Codigo + "." + CatalogoPermisos.Ver); }
        }

        public ModuloPermiso(string codigo, string nombre, string seccion, params AccionPermiso[] acciones)
        {
            Codigo = codigo;
            Nombre = nombre;
            Seccion = seccion;
            Acciones = acciones.ToList();
        }
    }

    /// <summary>
    /// Permisos del sistema con el máximo detalle: cada módulo (Clientes, Ventas, Backup…) tiene sus acciones
    /// (consultar, agregar, modificar, activar/desactivar, anular…) y cada acción es un permiso con código
    /// "MODULO.ACCION". Se asignan a grupos y, además, a cada usuario en forma individual.
    /// Para entrar a un módulo alcanza con tener cualquiera de sus acciones (<see cref="Usuario.TienePermiso"/> con el
    /// código del módulo solo); los botones de cada pantalla se muestran según la acción puntual.
    /// La tabla permisos de la base tiene una fila por cada acción de este catálogo (BD/02_Datos_Iniciales.sql y la
    /// migración PermisosDetallados).
    /// </summary>
    public static class CatalogoPermisos
    {
        public const string Ver = "VER";

        // Códigos de módulo (los mismos que usaba el sistema antes de detallar las acciones)
        public const string Proveedores = "PROVEEDORES";
        public const string Compras = "COMPRAS";
        public const string Recepcion = "RECEPCION";
        public const string CuentaCorrienteProveedores = "CTACTE_PROV";
        public const string Stock = "STOCK";
        public const string Productos = "PRODUCTOS";
        public const string Ventas = "VENTAS";
        public const string Clientes = "CLIENTES";
        public const string Reportes = "REPORTES";
        public const string Seguridad = "SEGURIDAD";
        public const string Auditoria = "AUDITORIA";
        public const string Backup = "BACKUP";
        public const string Empresa = "EMPRESA";

        // Acciones puntuales que usa el código
        public const string ProveedoresAgregar = "PROVEEDORES.AGREGAR";
        public const string ProveedoresModificar = "PROVEEDORES.MODIFICAR";
        public const string ProveedoresDesactivar = "PROVEEDORES.DESACTIVAR";
        public const string ComprasCrear = "COMPRAS.CREAR";
        public const string ComprasAprobar = "COMPRAS.APROBAR";
        public const string ComprasEnviar = "COMPRAS.ENVIAR";
        public const string ComprasCerrar = "COMPRAS.CERRAR";
        public const string ComprasAnular = "COMPRAS.ANULAR";
        public const string RecepcionRegistrar = "RECEPCION.REGISTRAR";
        public const string CuentaCorrientePagar = "CTACTE_PROV.PAGAR";
        public const string CuentaCorrienteComprobantes = "CTACTE_PROV.COMPROBANTES";
        public const string ProductosAgregar = "PRODUCTOS.AGREGAR";
        public const string ProductosModificar = "PRODUCTOS.MODIFICAR";
        public const string ProductosDesactivar = "PRODUCTOS.DESACTIVAR";
        public const string ProductosRubros = "PRODUCTOS.RUBROS";
        public const string VentasRegistrar = "VENTAS.REGISTRAR";
        public const string VentasAnular = "VENTAS.ANULAR";
        public const string VentasExportar = "VENTAS.EXPORTAR";
        public const string ClientesAgregar = "CLIENTES.AGREGAR";
        public const string ClientesModificar = "CLIENTES.MODIFICAR";
        public const string ClientesDesactivar = "CLIENTES.DESACTIVAR";
        public const string ClientesCobrar = "CLIENTES.COBRAR";
        public const string ReportesComprasProveedor = "REPORTES.COMPRAS_PROV";
        public const string ReportesOrdenes = "REPORTES.ORDENES";
        public const string ReportesVentasCliente = "REPORTES.VENTAS_CLI";
        public const string ReportesProductos = "REPORTES.PRODUCTOS";
        public const string ReportesStock = "REPORTES.STOCK";
        public const string ReportesSaldos = "REPORTES.SALDOS";
        public const string ReportesCumplimiento = "REPORTES.CUMPLIMIENTO";
        public const string ReportesDeuda = "REPORTES.DEUDA";
        public const string ReportesReposicion = "REPORTES.REPOSICION";
        public const string ReportesSesiones = "REPORTES.SESIONES";
        public const string ReportesExportar = "REPORTES.EXPORTAR";
        public const string SeguridadAgregar = "SEGURIDAD.AGREGAR";
        public const string SeguridadModificar = "SEGURIDAD.MODIFICAR";
        public const string SeguridadPermisos = "SEGURIDAD.PERMISOS";
        public const string SeguridadGrupos = "SEGURIDAD.GRUPOS";
        public const string AuditoriaExportar = "AUDITORIA.EXPORTAR";
        public const string BackupRealizar = "BACKUP.REALIZAR";
        public const string BackupConfigurar = "BACKUP.CONFIGURAR";
        public const string BackupRestaurar = "BACKUP.RESTAURAR";
        public const string EmpresaModificar = "EMPRESA.MODIFICAR";

        private static AccionPermiso Consulta(string modulo, string ayuda)
        {
            return new AccionPermiso(modulo + "." + Ver, "Consultar", ayuda);
        }

        public static readonly List<ModuloPermiso> Modulos = new List<ModuloPermiso>
        {
            new ModuloPermiso(Proveedores, "Proveedores", "Compras",
                Consulta(Proveedores, "Ver el listado y los datos de los proveedores"),
                new AccionPermiso(ProveedoresAgregar, "Agregar", "Dar de alta proveedores nuevos"),
                new AccionPermiso(ProveedoresModificar, "Modificar", "Cambiar los datos y los productos que provee"),
                new AccionPermiso(ProveedoresDesactivar, "Activar / desactivar")),
            new ModuloPermiso(Compras, "Órdenes de compra", "Compras",
                Consulta(Compras, "Ver las órdenes y su detalle"),
                new AccionPermiso(ComprasCrear, "Crear y editar", "Crear órdenes nuevas, editar y confirmar borradores"),
                new AccionPermiso(ComprasAprobar, "Aprobar / rechazar", "Quien emite la orden no puede aprobarla (RN13)"),
                new AccionPermiso(ComprasEnviar, "Enviar al proveedor"),
                new AccionPermiso(ComprasCerrar, "Cerrar con faltante"),
                new AccionPermiso(ComprasAnular, "Anular")),
            new ModuloPermiso(Recepcion, "Recepción de mercadería", "Compras",
                new AccionPermiso(RecepcionRegistrar, "Registrar recepciones", "Ingresar mercadería de órdenes enviadas")),
            new ModuloPermiso(CuentaCorrienteProveedores, "Cuenta corriente de proveedores", "Compras",
                Consulta(CuentaCorrienteProveedores, "Ver movimientos y saldos"),
                new AccionPermiso(CuentaCorrientePagar, "Registrar pagos"),
                new AccionPermiso(CuentaCorrienteComprobantes, "Cargar comprobantes pendientes")),
            new ModuloPermiso(Stock, "Stock", "Comercial",
                Consulta(Stock, "Consultar existencias y productos bajo mínimo")),
            new ModuloPermiso(Productos, "Productos y rubros", "Comercial",
                Consulta(Productos, "Ver el listado de productos"),
                new AccionPermiso(ProductosAgregar, "Agregar"),
                new AccionPermiso(ProductosModificar, "Modificar"),
                new AccionPermiso(ProductosDesactivar, "Activar / desactivar"),
                new AccionPermiso(ProductosRubros, "Gestionar rubros", "Agregar, modificar y desactivar rubros")),
            new ModuloPermiso(Ventas, "Ventas", "Comercial",
                Consulta(Ventas, "Ver las ventas y su detalle"),
                new AccionPermiso(VentasRegistrar, "Registrar ventas"),
                new AccionPermiso(VentasAnular, "Anular ventas"),
                new AccionPermiso(VentasExportar, "Exportar listado")),
            new ModuloPermiso(Clientes, "Clientes", "Comercial",
                Consulta(Clientes, "Ver el listado y los datos de los clientes"),
                new AccionPermiso(ClientesAgregar, "Agregar", "Dar de alta clientes nuevos"),
                new AccionPermiso(ClientesModificar, "Modificar", "Cambiar los datos de los clientes"),
                new AccionPermiso(ClientesDesactivar, "Activar / desactivar"),
                new AccionPermiso(ClientesCobrar, "Registrar cobros")),
            new ModuloPermiso(Reportes, "Reportes", "Administración",
                new AccionPermiso(ReportesComprasProveedor, "Compras por proveedor"),
                new AccionPermiso(ReportesOrdenes, "Órdenes de compra"),
                new AccionPermiso(ReportesVentasCliente, "Ventas por cliente"),
                new AccionPermiso(ReportesProductos, "Productos más vendidos"),
                new AccionPermiso(ReportesStock, "Stock valorizado"),
                new AccionPermiso(ReportesSaldos, "Saldos de cuentas corrientes"),
                new AccionPermiso(ReportesCumplimiento, "Compras y cumplimiento por proveedor"),
                new AccionPermiso(ReportesDeuda, "Antigüedad de la deuda con proveedores"),
                new AccionPermiso(ReportesReposicion, "Reposición sugerida"),
                new AccionPermiso(ReportesSesiones, "Inicios y cierres de sesión", "Auditoría de ingresos, intentos fallidos y salidas"),
                new AccionPermiso(ReportesExportar, "Exportar, imprimir y guardar gráficos")),
            new ModuloPermiso(Seguridad, "Usuarios y permisos", "Administración",
                Consulta(Seguridad, "Ver usuarios y grupos"),
                new AccionPermiso(SeguridadAgregar, "Agregar usuarios"),
                new AccionPermiso(SeguridadModificar, "Modificar usuarios", "Datos, clave y activar / desactivar"),
                new AccionPermiso(SeguridadPermisos, "Asignar grupos y permisos", "Elegir los grupos y los permisos de cada usuario"),
                new AccionPermiso(SeguridadGrupos, "Gestionar grupos", "Crear y modificar grupos y sus permisos")),
            new ModuloPermiso(Auditoria, "Auditoría", "Administración",
                Consulta(Auditoria, "Consultar la auditoría"),
                new AccionPermiso(AuditoriaExportar, "Exportar e imprimir")),
            new ModuloPermiso(Backup, "Backup", "Administración",
                Consulta(Backup, "Ver la configuración y la lista de backups"),
                new AccionPermiso(BackupRealizar, "Hacer backup ahora"),
                new AccionPermiso(BackupConfigurar, "Configurar el backup automático"),
                new AccionPermiso(BackupRestaurar, "Restaurar un backup")),
            new ModuloPermiso(Empresa, "Datos de la empresa", "Administración",
                Consulta(Empresa, "Ver los datos de la empresa"),
                new AccionPermiso(EmpresaModificar, "Modificar"))
        };

        /// <summary>Módulo al que pertenece un código de permiso ("CLIENTES.AGREGAR" → CLIENTES).</summary>
        public static string ModuloDe(string codigo)
        {
            if (codigo == null) return null;
            int punto = codigo.IndexOf('.');
            return punto < 0 ? codigo : codigo.Substring(0, punto);
        }

        /// <summary>Nombre legible de un permiso, por ejemplo "Clientes: Agregar".</summary>
        public static string Describir(string codigo)
        {
            foreach (ModuloPermiso m in Modulos)
            {
                if (m.Codigo == codigo) return m.Nombre;
                AccionPermiso a = m.Acciones.FirstOrDefault(x => x.Codigo == codigo);
                if (a != null) return m.Nombre + ": " + a.Nombre;
            }
            return codigo;
        }
    }
}
