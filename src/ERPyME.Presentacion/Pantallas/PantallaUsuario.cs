using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>
    /// Alta y modificación de usuario: datos, clave (RNF15), grupos a los que pertenece y permisos individuales con el
    /// máximo detalle (módulo por módulo y acción por acción). Lo que dan los grupos se ve marcado y bloqueado en el
    /// editor de permisos; lo que se marque además queda como permiso propio del usuario.
    /// </summary>
    public partial class PantallaUsuario : DialogoBase
    {
        private readonly ControladorUsuario controlador = new ControladorUsuario();

        public Usuario Usuario { get; private set; }

        public PantallaUsuario(int idUsuario)
        {
            InitializeComponent();
            Usuario = controlador.Obtener(idUsuario);
            if (idUsuario != 0) Text = Titulo = "Editar usuario";
            Subtitulo = "Elegí los grupos del usuario y, si hace falta, sumale permisos puntuales en cada módulo";

            txtUsuario.Text = Usuario.NombreUsuario ?? "";
            txtEmail.Text = Usuario.Email ?? "";
            txtNombre.Text = Usuario.Nombre ?? "";
            txtApellido.Text = Usuario.Apellido ?? "";
            txtClave.Marcador = txtRepetir.Marcador = idUsuario == 0 ? "mínimo 6, letras y números" : "dejar vacía para no cambiarla";
            chkActivo.Checked = Usuario.Estado;
            foreach (Grupo g in controlador.Grupos().Where(g => g.Estado || Usuario.Grupos.Any(x => x.IdGrupo == g.IdGrupo)))
                lstGrupos.Items.Add(g, Usuario.Grupos.Any(x => x.IdGrupo == g.IdGrupo));

            editorPermisos.CargarPermisos(controlador.Permisos());
            editorPermisos.Seleccionados = Usuario.Permisos;
            ActualizarHeredados();
            // ItemCheck avisa antes de que cambie la marca: se recalcula cuando ya cambió
            lstGrupos.ItemCheck += (s, e) => BeginInvoke(new Action(ActualizarHeredados));

            // Qué puede cambiar quien edita, según sus propios permisos
            Sesion sesion = Sesion.ObtenerInstancia();
            bool datos = idUsuario == 0 ? sesion.TienePermiso(CatalogoPermisos.SeguridadAgregar) : sesion.TienePermiso(CatalogoPermisos.SeguridadModificar);
            bool accesos = sesion.TienePermiso(CatalogoPermisos.SeguridadPermisos);
            foreach (Control c in new Control[] { txtUsuario, txtEmail, txtNombre, txtApellido, txtClave, txtRepetir, chkActivo }) c.Enabled = datos;
            lstGrupos.Enabled = accesos;
            editorPermisos.SoloLectura = !accesos;
            if (!accesos) lblTituloGrupos.Text = "Grupos y permisos (solo consulta: no tenés permiso para asignarlos)";
            btnGuardar.Enabled = datos || accesos;

            btnGuardar.Click += (s, e) => Guardar();
            if (idUsuario == 0) Shown += (s, e) => txtUsuario.Caja.Focus();
        }

        /// <summary>Marca en el editor lo que dan los grupos elegidos (y todo, si está el de administradores).</summary>
        private void ActualizarHeredados()
        {
            if (IsDisposed) return;
            List<Grupo> elegidos = lstGrupos.CheckedItems.Cast<Grupo>().ToList();
            Dictionary<string, List<string>> deGrupos = new Dictionary<string, List<string>>();
            foreach (Grupo g in elegidos)
                foreach (Permiso p in g.ObtenerPermisos())   // Composite: incluye lo que dan sus subgrupos
                {
                    List<string> nombres;
                    if (!deGrupos.TryGetValue(p.Codigo, out nombres)) deGrupos[p.Codigo] = nombres = new List<string>();
                    nombres.Add(g.Nombre);
                }
            editorPermisos.TodoPermitido = elegidos.Any(g => g.EsAdministrador);
            editorPermisos.EstablecerHeredados(deGrupos);
        }

        private void Guardar()
        {
            try
            {
                if (txtClave.Text != txtRepetir.Text) throw new ReglaNegocioException("La clave y su repetición no coinciden.");
                Usuario.NombreUsuario = txtUsuario.Text.Trim();
                Usuario.Nombre = txtNombre.Text.Trim();
                Usuario.Apellido = txtApellido.Text.Trim();
                Usuario.Email = txtEmail.Text.Trim();
                Usuario.Estado = chkActivo.Checked;
                Usuario.Grupos = lstGrupos.CheckedItems.Cast<Grupo>().ToList();
                Usuario.Permisos = editorPermisos.Seleccionados;
                controlador.Guardar(Usuario, txtClave.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
