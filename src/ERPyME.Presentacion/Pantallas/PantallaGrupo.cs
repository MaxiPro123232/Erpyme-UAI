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
    /// Alta y modificación de grupo: sus permisos y los grupos que incluye (patrón Composite: un grupo puede contener
    /// permisos simples y otros grupos).
    /// </summary>
    public partial class PantallaGrupo : DialogoBase
    {
        private readonly ControladorUsuario controlador = new ControladorUsuario();
        private readonly Grupo grupo;
        private readonly bool esAdministradores;

        public PantallaGrupo(Grupo grupo)
        {
            InitializeComponent();
            this.grupo = grupo;
            esAdministradores = grupo.Codigo == Grupo.CodigoAdministrador;
            if (grupo.IdGrupo != 0) Text = Titulo = "Editar grupo";

            txtCodigo.Text = grupo.Codigo ?? "";
            txtNombre.Text = grupo.Nombre ?? "";
            txtDescripcion.Text = grupo.Descripcion ?? "";
            chkActivo.Checked = grupo.Estado;
            txtCodigo.Enabled = !esAdministradores;
            lblTituloPermisos.Text = "Grupos que incluye y permisos";
            lstPermisos.Ayuda = "A la izquierda, los grupos que este grupo incluye: sus permisos aparecen marcados en gris. "
                              + "Marcá el módulo para darle todas sus acciones, o elegí acción por acción.";
            lstPermisos.CargarPermisos(controlador.Permisos());
            lstPermisos.Seleccionados = grupo.Permisos;
            CargarSubgrupos();
            if (esAdministradores)
            {
                lblTituloPermisos.Text = "Permisos (los administradores tienen todos)";
                lstPermisos.TodoPermitido = true;
                lstSubgrupos.Enabled = false;
            }
            if (!ERPyME.Aplicacion.Sesion.ObtenerInstancia().TienePermiso(CatalogoPermisos.SeguridadGrupos))
            {
                foreach (Control c in new Control[] { txtCodigo, txtNombre, txtDescripcion, chkActivo, lstSubgrupos }) c.Enabled = false;
                lstPermisos.SoloLectura = true;
                btnGuardar.Enabled = false;
                lblTituloPermisos.Text = "Grupos y permisos (solo consulta: no tenés permiso para gestionar grupos)";
            }

            // ItemCheck avisa antes de que cambie la marca: se recalcula cuando ya cambió
            lstSubgrupos.ItemCheck += (s, e) => BeginInvoke(new Action(ActualizarHeredados));
            btnGuardar.Click += (s, e) => Guardar();
        }

        /// <summary>
        /// Lista los grupos que se pueden incluir: todos menos el mismo grupo y los que ya lo contienen a él, porque
        /// incluirlos formaría un ciclo.
        /// </summary>
        private void CargarSubgrupos()
        {
            lstSubgrupos.Items.Clear();
            foreach (Grupo g in controlador.Grupos())
            {
                bool esElMismo = grupo.IdGrupo != 0 && g.IdGrupo == grupo.IdGrupo;
                if (esElMismo || (grupo.IdGrupo != 0 && g.GruposIncluidos().Any(x => x.IdGrupo == grupo.IdGrupo))) continue;
                lstSubgrupos.Items.Add(g, grupo.Subgrupos.Any(s => s.IdGrupo == g.IdGrupo));
            }
            ActualizarHeredados();
        }

        /// <summary>Marca en el editor lo que dan los grupos incluidos (y todo, si alguno es el de administradores).</summary>
        private void ActualizarHeredados()
        {
            if (IsDisposed || esAdministradores) return;
            List<Grupo> elegidos = lstSubgrupos.CheckedItems.Cast<Grupo>().ToList();
            Dictionary<string, List<string>> deGrupos = new Dictionary<string, List<string>>();
            foreach (Grupo g in elegidos)
                foreach (Permiso p in g.ObtenerPermisos())
                {
                    List<string> nombres;
                    if (!deGrupos.TryGetValue(p.Codigo, out nombres)) deGrupos[p.Codigo] = nombres = new List<string>();
                    nombres.Add(g.Nombre);
                }
            lstPermisos.TodoPermitido = elegidos.Any(g => g.EsAdministrador);
            lstPermisos.EstablecerHeredados(deGrupos);
        }

        private void Guardar()
        {
            string codigo = grupo.Codigo, nombre = grupo.Nombre, descripcion = grupo.Descripcion;
            bool estado = grupo.Estado;
            List<Permiso> permisosAnteriores = grupo.Permisos;
            List<Grupo> subgruposAnteriores = grupo.Subgrupos;
            try
            {
                grupo.Codigo = txtCodigo.Text.Trim().ToUpper();
                grupo.Nombre = txtNombre.Text.Trim();
                grupo.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim();
                grupo.Estado = chkActivo.Checked;
                // el grupo de administradores conserva sus permisos (igual tiene todo)
                if (!esAdministradores)
                {
                    grupo.Permisos = lstPermisos.Seleccionados;
                    grupo.Subgrupos = lstSubgrupos.CheckedItems.Cast<Grupo>().ToList();
                }
                controlador.GuardarGrupo(grupo);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                grupo.Codigo = codigo; grupo.Nombre = nombre; grupo.Descripcion = descripcion; grupo.Estado = estado;
                grupo.Permisos = permisosAnteriores;
                grupo.Subgrupos = subgruposAnteriores;
                Mensajes.Error(this, ex);
            }
        }
    }
}
