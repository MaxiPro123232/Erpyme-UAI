using System.Collections.Generic;
using ERPyME.Dominio;
using ERPyME.Persistencia;

namespace ERPyME.Aplicacion
{
    /// <summary>CU14 - Consultar stock y ABM de productos y rubros (con baja lógica).</summary>
    public class ControladorProducto
    {
        public ProductoRepository ProductoRepository = new ProductoRepository();
        public RubroRepository RubroRepository = new RubroRepository();
        public AuditoriaRepository AuditoriaRepository = new AuditoriaRepository();

        public List<Producto> ListarStock(string texto)
        {
            return ProductoRepository.ListarActivos(texto);
        }

        /// <summary>Productos filtrados por texto, rubro (0 = todos) y estado (null = activos e inactivos).</summary>
        public List<Producto> Listar(string texto, int idRubro, bool? activos)
        {
            return ProductoRepository.Listar(texto, idRubro, activos);
        }

        public Producto Obtener(int idProducto)
        {
            return ProductoRepository.ObtenerPorId(idProducto);
        }

        public Producto Nuevo()
        {
            return new Producto { Codigo = ProductoRepository.ProximoCodigo(), Estado = true };
        }

        public void Guardar(Producto producto)
        {
            producto = ControlPermisos.Abm(producto, producto.IdProducto == 0, CatalogoPermisos.ProductosAgregar, CatalogoPermisos.ProductosModificar,
                CatalogoPermisos.ProductosDesactivar, () => ProductoRepository.ObtenerPorId(producto.IdProducto), p => p.Estado, (p, e) => p.Estado = e);
            producto.Validar();
            Operacion.EnTransaccion("guardar el producto", () =>
            {
                if (ProductoRepository.ExisteCodigo(producto.Codigo, producto.IdProducto))
                    throw new ReglaNegocioException("Ya existe un producto con el código " + producto.Codigo + ".");
                bool esAlta = producto.IdProducto == 0;
                ProductoRepository.Guardar(producto);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de producto" : "Modificar producto",
                    producto.Codigo + " - " + producto.Nombre + (producto.Estado ? "" : " (inactivo)"), Sesion.ObtenerInstancia().ObtenerUsuario()));
            });
        }

        /// <summary>Rubros filtrados por texto y estado (null = activos e inactivos).</summary>
        public List<Rubro> ListarRubros(string texto, bool? activos)
        {
            return RubroRepository.Listar(texto, activos);
        }

        public void GuardarRubro(Rubro rubro)
        {
            Sesion.ObtenerInstancia().Exigir(CatalogoPermisos.ProductosRubros);
            rubro.Validar();
            Operacion.EnTransaccion("guardar el rubro", () =>
            {
                if (RubroRepository.ExisteCodigo(rubro.Codigo, rubro.IdRubro))
                    throw new ReglaNegocioException("Ya existe un rubro con el código " + rubro.Codigo + ".");
                if (rubro.IdRubro != 0 && !rubro.Estado)
                {
                    int activos = ProductoRepository.ActivosDelRubro(rubro.IdRubro);
                    if (activos > 0)
                        throw new ReglaNegocioException("El rubro tiene " + activos + " productos activos. Desactivalos o pasalos a otro rubro antes de desactivarlo.");
                }
                bool esAlta = rubro.IdRubro == 0;
                RubroRepository.Guardar(rubro);
                AuditoriaRepository.Guardar(new Auditoria(esAlta ? "Alta de rubro" : "Modificar rubro",
                    rubro.Codigo + " - " + rubro.Nombre + (rubro.Estado ? "" : " (inactivo)"), Sesion.ObtenerInstancia().ObtenerUsuario()));
            });
        }
    }
}
