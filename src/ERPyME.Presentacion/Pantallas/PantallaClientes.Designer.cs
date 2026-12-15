namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaClientes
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
            this.btnCobrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.demora = new System.Windows.Forms.Timer(this.components);
            this.barra.SuspendLayout();
            this.izquierda.SuspendLayout();
            this.derecha.SuspendLayout();
            this.tarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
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
            this.txtBuscar.Marcador = "Buscar por nombre, CUIT o código...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(340, 36);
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
            this.derecha.Controls.Add(this.btnCobrar);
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
            this.btnNuevo.Size = new System.Drawing.Size(145, 36);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "Nuevo cliente";
            //
            // btnEditar
            //
            this.btnEditar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnEditar.Icono = "";
            this.btnEditar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(97, 36);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar";
            //
            // btnCobrar
            //
            this.btnCobrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnCobrar.Icono = "";
            this.btnCobrar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(155, 36);
            this.btnCobrar.TabIndex = 2;
            this.btnCobrar.Text = "Registrar cobro";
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
            // tarjeta
            //
            this.tarjeta.Controls.Add(this.grilla);
            this.tarjeta.Controls.Add(this.paginador);
            this.tarjeta.Controls.Add(this.lblResumen);
            this.tarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjeta.Location = new System.Drawing.Point(24, 78);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Padding = new System.Windows.Forms.Padding(12);
            this.tarjeta.Size = new System.Drawing.Size(1032, 618);
            this.tarjeta.TabIndex = 2;
            //
            // paginador
            //
            this.paginador.Grilla = this.grilla;
            this.paginador.Name = "paginador";
            this.paginador.TabIndex = 9;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colCuit,
            this.colTelefono,
            this.colEmail,
            this.colSaldo,
            this.colEstado});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 12);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(1008, 564);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 10F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colNombre
            //
            this.colNombre.FillWeight = 28F;
            this.colNombre.HeaderText = "Nombre o razón social";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            this.colNombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colCuit
            //
            this.colCuit.FillWeight = 14F;
            this.colCuit.HeaderText = "CUIT";
            this.colCuit.Name = "colCuit";
            this.colCuit.ReadOnly = true;
            this.colCuit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colTelefono
            //
            this.colTelefono.FillWeight = 13F;
            this.colTelefono.HeaderText = "Teléfono";
            this.colTelefono.Name = "colTelefono";
            this.colTelefono.ReadOnly = true;
            this.colTelefono.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEmail
            //
            this.colEmail.FillWeight = 20F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colSaldo
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSaldo.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSaldo.FillWeight = 13F;
            this.colSaldo.HeaderText = "Saldo cta. cte.";
            this.colSaldo.Name = "colSaldo";
            this.colSaldo.ReadOnly = true;
            this.colSaldo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 10F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblResumen.Location = new System.Drawing.Point(12, 576);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1008, 30);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // demora
            //
            this.demora.Interval = 300;
            //
            // PantallaClientes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaClientes";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.tarjeta.ResumeLayout(false);
            this.tarjeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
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
        private ERPyME.Presentacion.Controles.BotonModerno btnCobrar;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaldo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Timer demora;
    }
}
