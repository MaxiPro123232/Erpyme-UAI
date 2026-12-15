namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaUsuarios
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

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.barra = new System.Windows.Forms.Panel();
            this.izquierda = new System.Windows.Forms.FlowLayoutPanel();
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNuevo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnEditar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnGrupo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.panelGrupos = new System.Windows.Forms.Panel();
            this.tGrupos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grupos = new ERPyME.Presentacion.Controles.Grilla();
            this.colGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPermisos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupoEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblTituloGrupos = new System.Windows.Forms.Label();
            this.tUsuarios = new ERPyME.Presentacion.Controles.Tarjeta();
            this.usuarios = new ERPyME.Presentacion.Controles.Grilla();
            this.paginadorUsuarios = new ERPyME.Presentacion.Controles.Paginador();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTituloUsuarios = new System.Windows.Forms.Label();
            this.demora = new System.Windows.Forms.Timer(this.components);
            this.barra.SuspendLayout();
            this.izquierda.SuspendLayout();
            this.derecha.SuspendLayout();
            this.panelGrupos.SuspendLayout();
            this.tGrupos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grupos)).BeginInit();
            this.tUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usuarios)).BeginInit();
            this.SuspendLayout();
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.barra.Controls.Add(this.izquierda);
            this.barra.Controls.Add(this.derecha);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(24, 18);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(1032, 52);
            this.barra.TabIndex = 0;
            //
            // izquierda
            //
            this.izquierda.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.izquierda.Controls.Add(this.txtBuscar);
            this.izquierda.Controls.Add(this.cboEstado);
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.izquierda.Location = new System.Drawing.Point(0, 0);
            this.izquierda.Name = "izquierda";
            this.izquierda.Size = new System.Drawing.Size(472, 52);
            this.izquierda.TabIndex = 0;
            this.izquierda.WrapContents = false;
            //
            // txtBuscar
            //
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.txtBuscar.Marcador = "Buscar usuario, nombre o email...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(320, 36);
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
            this.cboEstado.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(120, 25);
            this.cboEstado.TabIndex = 1;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnNuevo);
            this.derecha.Controls.Add(this.btnEditar);
            this.derecha.Controls.Add(this.btnGrupo);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(472, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(560, 52);
            this.derecha.TabIndex = 1;
            this.derecha.WrapContents = false;
            //
            // btnNuevo
            //
            this.btnNuevo.Icono = "";
            this.btnNuevo.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(151, 36);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "Nuevo usuario";
            //
            // btnEditar
            //
            this.btnEditar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnEditar.Icono = "";
            this.btnEditar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(146, 36);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar usuario";
            //
            // btnGrupo
            //
            this.btnGrupo.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnGrupo.Icono = "";
            this.btnGrupo.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnGrupo.Name = "btnGrupo";
            this.btnGrupo.Size = new System.Drawing.Size(143, 36);
            this.btnGrupo.TabIndex = 2;
            this.btnGrupo.Text = "Nuevo grupo";
            //
            // separador
            //
            this.separador.BackColor = System.Drawing.Color.Transparent;
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 70);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(1032, 8);
            this.separador.TabIndex = 1;
            //
            // panelGrupos
            //
            this.panelGrupos.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.panelGrupos.Controls.Add(this.tGrupos);
            this.panelGrupos.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelGrupos.Location = new System.Drawing.Point(676, 78);
            this.panelGrupos.Name = "panelGrupos";
            this.panelGrupos.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.panelGrupos.Size = new System.Drawing.Size(380, 618);
            this.panelGrupos.TabIndex = 2;
            //
            // tGrupos
            //
            this.tGrupos.Controls.Add(this.grupos);
            this.tGrupos.Controls.Add(this.lblAyuda);
            this.tGrupos.Controls.Add(this.lblTituloGrupos);
            this.tGrupos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tGrupos.Location = new System.Drawing.Point(16, 0);
            this.tGrupos.Name = "tGrupos";
            this.tGrupos.Padding = new System.Windows.Forms.Padding(12);
            this.tGrupos.Size = new System.Drawing.Size(364, 618);
            this.tGrupos.TabIndex = 0;
            //
            // grupos
            //
            this.grupos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGrupo,
            this.colPermisos,
            this.colGrupoEstado});
            this.grupos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grupos.Location = new System.Drawing.Point(12, 46);
            this.grupos.Name = "grupos";
            this.grupos.ReadOnly = true;
            this.grupos.Size = new System.Drawing.Size(340, 530);
            this.grupos.TabIndex = 0;
            //
            // colGrupo
            //
            this.colGrupo.FillWeight = 55F;
            this.colGrupo.HeaderText = "Grupo";
            this.colGrupo.Name = "colGrupo";
            this.colGrupo.ReadOnly = true;
            this.colGrupo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colPermisos
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPermisos.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPermisos.FillWeight = 25F;
            this.colPermisos.HeaderText = "Permisos";
            this.colPermisos.Name = "colPermisos";
            this.colPermisos.ReadOnly = true;
            this.colPermisos.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colGrupoEstado
            //
            this.colGrupoEstado.FillWeight = 20F;
            this.colGrupoEstado.HeaderText = "Estado";
            this.colGrupoEstado.Name = "colGrupoEstado";
            this.colGrupoEstado.ReadOnly = true;
            this.colGrupoEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblAyuda
            //
            this.lblAyuda.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Location = new System.Drawing.Point(12, 576);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(340, 30);
            this.lblAyuda.TabIndex = 1;
            this.lblAyuda.Text = "Doble clic en un grupo para editar sus permisos.";
            this.lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloGrupos
            //
            this.lblTituloGrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloGrupos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloGrupos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloGrupos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloGrupos.Location = new System.Drawing.Point(12, 12);
            this.lblTituloGrupos.Name = "lblTituloGrupos";
            this.lblTituloGrupos.Size = new System.Drawing.Size(340, 34);
            this.lblTituloGrupos.TabIndex = 2;
            this.lblTituloGrupos.Text = "Grupos";
            //
            // tUsuarios
            //
            this.tUsuarios.Controls.Add(this.usuarios);
            this.tUsuarios.Controls.Add(this.paginadorUsuarios);
            this.tUsuarios.Controls.Add(this.lblTituloUsuarios);
            this.tUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tUsuarios.Location = new System.Drawing.Point(24, 78);
            this.tUsuarios.Name = "tUsuarios";
            this.tUsuarios.Padding = new System.Windows.Forms.Padding(12);
            this.tUsuarios.Size = new System.Drawing.Size(652, 618);
            this.tUsuarios.TabIndex = 3;
            //
            // paginadorUsuarios
            //
            this.paginadorUsuarios.Grilla = this.usuarios;
            this.paginadorUsuarios.Name = "paginadorUsuarios";
            this.paginadorUsuarios.TabIndex = 9;
            //
            // usuarios
            //
            this.usuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUsuario,
            this.colNombre,
            this.colEmail,
            this.colGrupos,
            this.colEstado});
            this.usuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usuarios.Location = new System.Drawing.Point(12, 46);
            this.usuarios.Name = "usuarios";
            this.usuarios.ReadOnly = true;
            this.usuarios.Size = new System.Drawing.Size(628, 560);
            this.usuarios.TabIndex = 0;
            //
            // colUsuario
            //
            this.colUsuario.FillWeight = 14F;
            this.colUsuario.HeaderText = "Usuario";
            this.colUsuario.Name = "colUsuario";
            this.colUsuario.ReadOnly = true;
            this.colUsuario.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colNombre
            //
            this.colNombre.FillWeight = 24F;
            this.colNombre.HeaderText = "Nombre y apellido";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            this.colNombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEmail
            //
            this.colEmail.FillWeight = 26F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colGrupos
            //
            this.colGrupos.FillWeight = 24F;
            this.colGrupos.HeaderText = "Grupos";
            this.colGrupos.Name = "colGrupos";
            this.colGrupos.ReadOnly = true;
            this.colGrupos.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 12F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblTituloUsuarios
            //
            this.lblTituloUsuarios.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloUsuarios.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloUsuarios.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloUsuarios.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloUsuarios.Location = new System.Drawing.Point(12, 12);
            this.lblTituloUsuarios.Name = "lblTituloUsuarios";
            this.lblTituloUsuarios.Size = new System.Drawing.Size(628, 34);
            this.lblTituloUsuarios.TabIndex = 1;
            this.lblTituloUsuarios.Text = "Usuarios";
            //
            // demora
            //
            this.demora.Interval = 300;
            //
            // PantallaUsuarios
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tUsuarios);
            this.Controls.Add(this.panelGrupos);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaUsuarios";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.panelGrupos.ResumeLayout(false);
            this.panelGrupos.PerformLayout();
            this.tGrupos.ResumeLayout(false);
            this.tGrupos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grupos)).EndInit();
            this.tUsuarios.ResumeLayout(false);
            this.tUsuarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.FlowLayoutPanel izquierda;
        private ERPyME.Presentacion.Controles.CampoTexto txtBuscar;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnNuevo;
        private ERPyME.Presentacion.Controles.BotonModerno btnEditar;
        private ERPyME.Presentacion.Controles.BotonModerno btnGrupo;
        private System.Windows.Forms.Panel separador;
        private System.Windows.Forms.Panel panelGrupos;
        private ERPyME.Presentacion.Controles.Tarjeta tGrupos;
        private ERPyME.Presentacion.Controles.Grilla grupos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPermisos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupoEstado;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblTituloGrupos;
        private ERPyME.Presentacion.Controles.Tarjeta tUsuarios;
        private ERPyME.Presentacion.Controles.Grilla usuarios;
        private ERPyME.Presentacion.Controles.Paginador paginadorUsuarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblTituloUsuarios;
        private System.Windows.Forms.Timer demora;
    }
}
