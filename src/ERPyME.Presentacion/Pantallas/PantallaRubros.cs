using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>ABM de rubros: lista con filtros a la izquierda y formulario del rubro elegido a la derecha (baja lógica).</summary>
    public partial class PantallaRubros : DialogoBase
    {
        private readonly ControladorProducto controlador = new ControladorProducto();
        private Rubro actual = new Rubro();
        private bool cargando;

        /// <summary>Se guardó al menos un rubro (la pantalla de productos recarga sus filtros).</summary>
        public bool HuboCambios { get; private set; }

        public PantallaRubros()
        {
            InitializeComponent();
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colEstado.Name);
            Grillas.PrepararFiltroEstado(cboEstado);

            cboEstado.SelectedIndexChanged += (s, e) => Cargar(actual.IdRubro);
            txtBuscar.TextoCambiado += (s, e) => Cargar(actual.IdRubro);
            grilla.SelectionChanged += (s, e) =>
            {
                if (!cargando && grilla.CurrentRow != null && grilla.CurrentRow.Tag is Rubro r) Editar(r);
            };
            btnNuevo.Click += (s, e) => { grilla.ClearSelection(); Editar(new Rubro()); txtCodigo.Focus(); };
            btnGuardar.Click += (s, e) => Guardar();
            Load += (s, e) => Cargar(0);
        }

        private void Cargar(int idSeleccionar)
        {
            try
            {
                cargando = true;
                List<Rubro> rubros = controlador.ListarRubros(txtBuscar.Text, Grillas.EstadoElegido(cboEstado));
                grilla.Rows.Clear();
                foreach (Rubro r in rubros)
                {
                    int i = grilla.Rows.Add(r.Codigo, r.Nombre, r.Estado ? "Activo" : "Inactivo");
                    grilla.Rows[i].Tag = r;
                }
                lblResumen.Text = rubros.Count + " rubros · " + Grillas.DescribirEstado(cboEstado).ToLower();
                DataGridViewRow fila = grilla.Rows.Cast<DataGridViewRow>().FirstOrDefault(x => ((Rubro)x.Tag).IdRubro == idSeleccionar)
                                       ?? grilla.Rows.Cast<DataGridViewRow>().FirstOrDefault();
                cargando = false;
                if (fila != null)
                {
                    grilla.CurrentCell = fila.Cells[0];
                    Editar((Rubro)fila.Tag);
                }
                else Editar(new Rubro());
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
            finally
            {
                cargando = false;
            }
        }

        private void Editar(Rubro r)
        {
            actual = r;
            lblTituloDatos.Text = r.IdRubro == 0 ? "Nuevo rubro" : "Editar rubro";
            txtCodigo.Text = r.Codigo ?? "";
            txtNombre.Text = r.Nombre ?? "";
            txtDescripcion.Text = r.Descripcion ?? "";
            chkActivo.Checked = r.Estado;
        }

        private void Guardar()
        {
            Rubro r = new Rubro
            {
                IdRubro = actual.IdRubro,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                Estado = chkActivo.Checked
            };
            try
            {
                controlador.GuardarRubro(r);
                HuboCambios = true;
                Notificador.Mostrar(this, "Rubro " + r.Nombre + " guardado correctamente");
                // Si quedó fuera del filtro elegido (por ejemplo, se desactivó), se muestran todos para que se vea
                if ((r.Estado && Grillas.EstadoElegido(cboEstado) == false) || (!r.Estado && Grillas.EstadoElegido(cboEstado) == true))
                    cboEstado.SelectedIndex = 2;
                Cargar(r.IdRubro);
            }
            catch (Exception ex)
            {
                Mensajes.Error(this, ex);
            }
        }
    }
}
