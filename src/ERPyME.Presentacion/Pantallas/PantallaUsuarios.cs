using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>Seguridad: usuarios con sus grupos y grupos con sus permisos.</summary>
    public partial class PantallaUsuarios : VistaBase
    {
        private readonly ControladorUsuario controlador = new ControladorUsuario();

        public PantallaUsuarios()
        {
            InitializeComponent();
            Titulo = "Usuarios y permisos";
            Subtitulo = "Usuarios del sistema, grupos y permisos de cada grupo";
            Grillas.Preparar(usuarios);
            Grillas.PrepararFiltroEstado(cboEstado);
            cboEstado.SelectedIndexChanged += (s, e) => Cargar();
            Grillas.ActivarInsignias(usuarios, colEstado.Name);
            Grillas.Preparar(grupos);
            Grillas.ActivarInsignias(grupos, colGrupoEstado.Name);

            txtBuscar.TextoCambiado += (s, e) => { demora.Stop(); demora.Start(); };
            demora.Tick += (s, e) => { demora.Stop(); Cargar(); };
            btnNuevo.Visible = Accesos.Puede(CatalogoPermisos.SeguridadAgregar);
            btnGrupo.Visible = Accesos.Puede(CatalogoPermisos.SeguridadGrupos);
            Accesos.BotonEditar(btnEditar, CatalogoPermisos.SeguridadModificar, CatalogoPermisos.SeguridadPermisos);
            btnNuevo.Click += (s, e) => AbrirUsuario(0);
            btnEditar.Click += (s, e) => { if (usuarios.CurrentRow != null) AbrirUsuario(((Usuario)usuarios.CurrentRow.Tag).IdUsuario); };
            btnGrupo.Click += (s, e) => AbrirGrupo(new Grupo());
            usuarios.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AbrirUsuario(((Usuario)usuarios.Rows[e.RowIndex].Tag).IdUsuario); };
            grupos.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AbrirGrupo((Grupo)grupos.Rows[e.RowIndex].Tag); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                usuarios.Rows.Clear();
                foreach (Usuario u in controlador.Listar(txtBuscar.Text, Grillas.EstadoElegido(cboEstado)))
                {
                    int i = usuarios.Rows.Add(u.NombreUsuario, u.NombreCompleto, u.Email, string.Join(", ", u.Grupos.Select(g => g.Nombre)), u.Estado ? "Activo" : "Inactivo");
                    usuarios.Rows[i].Tag = u;
                }
                grupos.Rows.Clear();
                foreach (Grupo g in controlador.Grupos())
                {
                    int i = grupos.Rows.Add(g.Nombre, g.EsAdministrador ? "Todos" : g.ObtenerPermisos().Count + (g.Subgrupos.Count == 0 ? "" : " (incluye " + g.Subgrupos.Count + (g.Subgrupos.Count == 1 ? " grupo)" : " grupos)")), g.Estado ? "Activo" : "Inactivo");
                    grupos.Rows[i].Tag = g;
                }
            });
        }

        private void AbrirUsuario(int idUsuario)
        {
            Ejecutar(() =>
            {
                using (PantallaUsuario d = new PantallaUsuario(idUsuario))
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Usuario " + d.Usuario.NombreUsuario + " guardado correctamente");
                    Cargar();
                }
            });
        }

        private void AbrirGrupo(Grupo grupo)
        {
            Ejecutar(() =>
            {
                using (PantallaGrupo d = new PantallaGrupo(grupo))
                {
                    if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                    Notificar("Grupo " + grupo.Nombre + " guardado. Los cambios de permisos se aplican al iniciar sesión.");
                    Cargar();
                }
            });
        }
    }
}
