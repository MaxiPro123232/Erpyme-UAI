namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaRubros
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.filtros = new System.Windows.Forms.FlowLayoutPanel();
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.separador = new System.Windows.Forms.Panel();
            this.lista = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.sepVertical = new System.Windows.Forms.Panel();
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.acciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnNuevo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.btnCerrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.filtros.SuspendLayout();
            this.lista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.acciones.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.lista);
            this.Contenido.Controls.Add(this.sepVertical);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.filtros);
            this.Contenido.Size = new System.Drawing.Size(900, 476);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnCerrar);
            this.Botonera.Location = new System.Drawing.Point(0, 556);
            this.Botonera.Size = new System.Drawing.Size(900, 64);
            //
            // filtros
            //
            this.filtros.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.filtros.Controls.Add(this.txtBuscar);
            this.filtros.Controls.Add(this.cboEstado);
            this.filtros.Dock = System.Windows.Forms.DockStyle.Top;
            this.filtros.Location = new System.Drawing.Point(24, 16);
            this.filtros.Name = "filtros";
            this.filtros.Size = new System.Drawing.Size(852, 42);
            this.filtros.TabIndex = 0;
            this.filtros.WrapContents = false;
            //
            // txtBuscar
            //
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.txtBuscar.Marcador = "Buscar rubro...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(240, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // cboEstado
            //
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboEstado.Items.AddRange(new object[] {
            "Activos",
            "Inactivos",
            "Todos"});
            this.cboEstado.Margin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(130, 25);
            this.cboEstado.TabIndex = 1;
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 58);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(852, 10);
            this.separador.TabIndex = 1;
            //
            // lista
            //
            this.lista.Controls.Add(this.grilla);
            this.lista.Controls.Add(this.lblResumen);
            this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lista.Location = new System.Drawing.Point(24, 68);
            this.lista.Name = "lista";
            this.lista.Padding = new System.Windows.Forms.Padding(12);
            this.lista.Size = new System.Drawing.Size(476, 400);
            this.lista.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colEstado});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 12);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(452, 346);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 22F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            //
            // colNombre
            //
            this.colNombre.FillWeight = 52F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 26F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblResumen.Location = new System.Drawing.Point(12, 358);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(452, 30);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sepVertical
            //
            this.sepVertical.Dock = System.Windows.Forms.DockStyle.Right;
            this.sepVertical.Location = new System.Drawing.Point(500, 68);
            this.sepVertical.Name = "sepVertical";
            this.sepVertical.Size = new System.Drawing.Size(16, 400);
            this.sepVertical.TabIndex = 3;
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Right;
            this.datos.Location = new System.Drawing.Point(516, 68);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(360, 400);
            this.datos.TabIndex = 4;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Controls.Add(this.lblCodigo, 0, 0);
            this.tabla.Controls.Add(this.txtCodigo, 1, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblDescripcion, 0, 2);
            this.tabla.Controls.Add(this.txtDescripcion, 1, 2);
            this.tabla.Controls.Add(this.chkActivo, 1, 3);
            this.tabla.Controls.Add(this.acciones, 0, 4);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 6;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Size = new System.Drawing.Size(324, 330);
            this.tabla.TabIndex = 0;
            //
            // lblCodigo
            //
            this.lblCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.TabIndex = 10;
            this.lblCodigo.Text = "Código";
            this.lblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCodigo
            //
            this.txtCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtCodigo.Marcador = "Ej.: PER";
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.TabIndex = 0;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 11;
            this.lblNombre.Text = "Nombre";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNombre
            //
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 1;
            //
            // lblDescripcion
            //
            this.lblDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.TabIndex = 12;
            this.lblDescripcion.Text = "Descripción";
            this.lblDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtDescripcion
            //
            this.txtDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtDescripcion.Marcador = "Opcional";
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.TabIndex = 2;
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.TabIndex = 3;
            this.chkActivo.Text = "Rubro activo";
            this.chkActivo.UseVisualStyleBackColor = false;
            //
            // acciones
            //
            this.acciones.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.SetColumnSpan(this.acciones, 2);
            this.acciones.Controls.Add(this.btnGuardar);
            this.acciones.Controls.Add(this.btnNuevo);
            this.acciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acciones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.acciones.Margin = new System.Windows.Forms.Padding(0);
            this.acciones.Name = "acciones";
            this.acciones.TabIndex = 4;
            this.acciones.WrapContents = false;
            //
            // btnGuardar
            //
            this.btnGuardar.Icono = "";
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(116, 36);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            //
            // btnNuevo
            //
            this.btnNuevo.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnNuevo.Icono = "";
            this.btnNuevo.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(130, 36);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "Nuevo rubro";
            //
            // lblTituloDatos
            //
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDatos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(324, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Nuevo rubro";
            //
            // btnCerrar
            //
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(91, 36);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "Cerrar";
            //
            // PantallaRubros
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Name = "PantallaRubros";
            this.Subtitulo = "Alta, modificación y baja lógica de los rubros de productos";
            this.Text = "Rubros";
            this.Titulo = "Rubros";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.filtros.ResumeLayout(false);
            this.filtros.PerformLayout();
            this.lista.ResumeLayout(false);
            this.lista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.acciones.ResumeLayout(false);
            this.acciones.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel filtros;
        private ERPyME.Presentacion.Controles.CampoTexto txtBuscar;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta lista;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel sepVertical;
        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblCodigo;
        private ERPyME.Presentacion.Controles.CampoTexto txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private ERPyME.Presentacion.Controles.CampoTexto txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private ERPyME.Presentacion.Controles.CampoTexto txtDescripcion;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.FlowLayoutPanel acciones;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnNuevo;
        private System.Windows.Forms.Label lblTituloDatos;
        private ERPyME.Presentacion.Controles.BotonModerno btnCerrar;
    }
}
