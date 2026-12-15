using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;

namespace ERPyME.Presentacion.Controles
{
    /// <summary>
    /// Ayudas para mostrar en cada pantalla solo lo que el usuario puede hacer, según sus permisos por acción
    /// (Dominio/CatalogoPermisos.cs). Los controladores vuelven a controlar cada operación.
    /// </summary>
    public static class Accesos
    {
        /// <summary>El usuario de la sesión tiene la acción (o, con un código de módulo, alguna acción del módulo).</summary>
        public static bool Puede(string codigo)
        {
            return Sesion.ObtenerInstancia().TienePermiso(codigo);
        }

        /// <summary>Deja todos los campos del contenedor sin poder editarse, salvo los indicados.</summary>
        public static void SoloLectura(Control contenedor, params Control[] excepto)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (excepto.Contains(c)) continue;
                if (c is CampoTexto || c is TextBoxBase || c is ComboBox || c is CheckBox || c is RadioButton
                    || c is DateTimePicker || c is NumericUpDown || c is ButtonBase || c is ListBox)
                    c.Enabled = false;
                else if (c is DataGridView)
                    ((DataGridView)c).ReadOnly = true;
                else
                    SoloLectura(c, excepto);
            }
        }

        /// <summary>
        /// Configura un diálogo de alta o modificación (ABM): en el alta se puede activar o desactivar solo con el
        /// permiso de desactivar; en la modificación, sin permiso de modificar los datos quedan de solo lectura
        /// (y se puede cambiar solo el estado, si se tiene ese permiso). Si no se puede cambiar nada, el botón Guardar
        /// se oculta y el título pasa a ser de consulta.
        /// </summary>
        public static void ConfigurarAbm(DialogoBase dialogo, bool esAlta, string modificar, string desactivar,
            CheckBox chkActivo, Control btnGuardar, string tituloConsulta)
        {
            bool puedeDesactivar = Puede(desactivar);
            if (esAlta)
            {
                if (chkActivo != null) chkActivo.Enabled = puedeDesactivar;
                return;
            }
            bool puedeModificar = Puede(modificar);
            if (!puedeModificar) SoloLectura(dialogo.Contenido, chkActivo);
            if (chkActivo != null) chkActivo.Enabled = puedeDesactivar;
            if (!puedeModificar && !puedeDesactivar)
            {
                btnGuardar.Visible = false;
                dialogo.Text = dialogo.Titulo = tituloConsulta;
            }
        }

        /// <summary>Texto del botón que abre el registro: "Editar" si se puede cambiar algo, "Ver" si solo se consulta.</summary>
        public static void BotonEditar(Control boton, params string[] permisosParaEditar)
        {
            if (!permisosParaEditar.Any(Puede)) boton.Text = "Ver";
        }
    }
}
