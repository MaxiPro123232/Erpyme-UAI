using System.Collections.Generic;

namespace ERPyME.Dominio
{
    /// <summary>
    /// Patrón Composite (Componente): lo que se le puede asignar a un usuario para que acceda al sistema. Puede ser un
    /// permiso simple (<see cref="Permiso"/>, la hoja) o un grupo de permisos (<see cref="Grupo"/>, el compuesto), que a su
    /// vez puede contener otros grupos. El cliente del patrón es <see cref="Usuario.TienePermiso"/>: le pregunta a cada
    /// componente si contiene un permiso sin fijarse si es una hoja o un grupo, ni cuántos niveles tiene la estructura.
    /// </summary>
    public abstract class ComponentePermiso
    {
        /// <summary>Código del permiso (CLIENTES.AGREGAR) o del grupo (COMPRAS).</summary>
        public string Codigo { get; set; }

        /// <summary>Nombre para mostrar.</summary>
        public abstract string Titulo { get; }

        /// <summary>True si puede contener otros componentes (un grupo).</summary>
        public abstract bool EsCompuesto { get; }

        /// <summary>Indica si este componente incluye el permiso con ese código, directamente o a través de sus hijos.</summary>
        public abstract bool Contiene(string codigoPermiso);

        /// <summary>Permisos simples que abarca el componente, sin repetidos (en un grupo, los de todo su árbol).</summary>
        public abstract List<Permiso> ObtenerPermisos();

        /// <summary>Agrega un componente hijo. Solo lo admite un compuesto.</summary>
        public virtual void Agregar(ComponentePermiso componente)
        {
            throw new ReglaNegocioException("Un permiso simple no puede contener otros permisos.");
        }

        /// <summary>Quita un componente hijo. Solo lo admite un compuesto.</summary>
        public virtual void Quitar(ComponentePermiso componente)
        {
            throw new ReglaNegocioException("Un permiso simple no contiene otros permisos.");
        }

        public override string ToString()
        {
            return Titulo;
        }
    }
}
