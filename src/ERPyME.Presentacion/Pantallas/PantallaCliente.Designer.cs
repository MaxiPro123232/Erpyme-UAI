namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaCliente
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblCuit = new System.Windows.Forms.Label();
            this.txtCuit = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblCuitError = new System.Windows.Forms.Label();
            this.lblCondicion = new System.Windows.Forms.Label();
            this.cboCondicion = new System.Windows.Forms.ComboBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.nudDescuento = new System.Windows.Forms.NumericUpDown();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.sepCuenta = new System.Windows.Forms.Panel();
            this.cuenta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporte = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendiente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.lblTituloCuenta = new System.Windows.Forms.Label();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.cuenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDescuento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.cuenta);
            this.Contenido.Controls.Add(this.sepCuenta);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(820, 578);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnGuardar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 658);
            this.Botonera.Size = new System.Drawing.Size(820, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(772, 322);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.Controls.Add(this.lblCodigo, 0, 0);
            this.tabla.Controls.Add(this.txtCodigo, 1, 0);
            this.tabla.Controls.Add(this.lblCuit, 2, 0);
            this.tabla.Controls.Add(this.txtCuit, 3, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblTelefono, 0, 2);
            this.tabla.Controls.Add(this.txtTelefono, 1, 2);
            this.tabla.Controls.Add(this.lblEmail, 2, 2);
            this.tabla.Controls.Add(this.txtEmail, 3, 2);
            this.tabla.Controls.Add(this.lblDireccion, 0, 3);
            this.tabla.Controls.Add(this.txtDireccion, 1, 3);
            this.tabla.Controls.Add(this.lblCondicion, 0, 4);
            this.tabla.Controls.Add(this.cboCondicion, 1, 4);
            this.tabla.Controls.Add(this.lblDescuento, 2, 4);
            this.tabla.Controls.Add(this.nudDescuento, 3, 4);
            this.tabla.Controls.Add(this.chkActivo, 1, 5);
            this.tabla.Controls.Add(this.lblCuitError, 3, 5);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 6;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.Size = new System.Drawing.Size(736, 222);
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
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.TabIndex = 0;
            //
            // lblCuit
            //
            this.lblCuit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuit.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCuit.Name = "lblCuit";
            this.lblCuit.TabIndex = 11;
            this.lblCuit.Text = "CUIT/CUIL";
            this.lblCuit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCuit
            //
            this.txtCuit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCuit.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtCuit.Marcador = "20-12345678-9";
            this.txtCuit.Name = "txtCuit";
            this.txtCuit.TabIndex = 1;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 12;
            this.lblNombre.Text = "Nombre";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNombre
            //
            this.tabla.SetColumnSpan(this.txtNombre, 3);
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtNombre.Marcador = "Nombre o razón social";
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 2;
            //
            // lblTelefono
            //
            this.lblTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.TabIndex = 13;
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTelefono
            //
            this.txtTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.TabIndex = 3;
            //
            // lblEmail
            //
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 14;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtEmail.Marcador = "correo@cliente.com";
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 4;
            //
            // lblDireccion
            //
            this.lblDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.TabIndex = 15;
            this.lblDireccion.Text = "Dirección";
            this.lblDireccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtDireccion
            //
            this.tabla.SetColumnSpan(this.txtDireccion, 3);
            this.txtDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.TabIndex = 5;
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.TabIndex = 7;
            this.chkActivo.Text = "Cliente activo";
            this.chkActivo.UseVisualStyleBackColor = false;
            //
            // lblCondicion
            //
            this.lblCondicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCondicion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCondicion.Name = "lblCondicion";
            this.lblCondicion.TabIndex = 17;
            this.lblCondicion.Text = "Condición IVA";
            this.lblCondicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboCondicion
            //
            this.cboCondicion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cboCondicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCondicion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCondicion.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboCondicion.Name = "cboCondicion";
            this.cboCondicion.Size = new System.Drawing.Size(220, 25);
            this.cboCondicion.TabIndex = 5;
            //
            // lblDescuento
            //
            this.lblDescuento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescuento.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.TabIndex = 18;
            this.lblDescuento.Text = "Descuento %";
            this.lblDescuento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nudDescuento
            //
            this.nudDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudDescuento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudDescuento.DecimalPlaces = 2;
            this.nudDescuento.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDescuento.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.nudDescuento.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            131072});
            this.nudDescuento.Name = "nudDescuento";
            this.nudDescuento.Size = new System.Drawing.Size(100, 25);
            this.nudDescuento.TabIndex = 6;
            this.nudDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblCuitError
            //
            this.lblCuitError.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblCuitError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuitError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCuitError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCuitError.Name = "lblCuitError";
            this.lblCuitError.TabIndex = 16;
            this.lblCuitError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloDatos
            //
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDatos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(736, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos del cliente";
            //
            // sepCuenta
            //
            this.sepCuenta.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepCuenta.Location = new System.Drawing.Point(24, 266);
            this.sepCuenta.Name = "sepCuenta";
            this.sepCuenta.Size = new System.Drawing.Size(772, 12);
            this.sepCuenta.TabIndex = 1;
            //
            // cuenta
            //
            this.cuenta.Controls.Add(this.grilla);
            this.cuenta.Controls.Add(this.lblResumen);
            this.cuenta.Controls.Add(this.lblTituloCuenta);
            this.cuenta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cuenta.Location = new System.Drawing.Point(24, 278);
            this.cuenta.Name = "cuenta";
            this.cuenta.Size = new System.Drawing.Size(772, 250);
            this.cuenta.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFecha,
            this.colConcepto,
            this.colImporte,
            this.colPendiente});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 80);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(736, 152);
            this.grilla.TabIndex = 0;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 14F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colConcepto
            //
            this.colConcepto.FillWeight = 44F;
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.Name = "colConcepto";
            this.colConcepto.ReadOnly = true;
            this.colConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colImporte
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colImporte.DefaultCellStyle = dataGridViewCellStyle1;
            this.colImporte.FillWeight = 18F;
            this.colImporte.HeaderText = "Importe";
            this.colImporte.Name = "colImporte";
            this.colImporte.ReadOnly = true;
            this.colImporte.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colPendiente
            //
            this.colPendiente.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPendiente.FillWeight = 18F;
            this.colPendiente.HeaderText = "Pendiente";
            this.colPendiente.Name = "colPendiente";
            this.colPendiente.ReadOnly = true;
            this.colPendiente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblResumen.Location = new System.Drawing.Point(18, 52);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(736, 28);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.Text = "Saldo actual · Débitos · Créditos";
            //
            // lblTituloCuenta
            //
            this.lblTituloCuenta.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloCuenta.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCuenta.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloCuenta.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloCuenta.Location = new System.Drawing.Point(18, 18);
            this.lblTituloCuenta.Name = "lblTituloCuenta";
            this.lblTituloCuenta.Size = new System.Drawing.Size(736, 34);
            this.lblTituloCuenta.TabIndex = 2;
            this.lblTituloCuenta.Text = "Cuenta corriente: ventas pendientes y últimos cobros";
            //
            // btnGuardar
            //
            this.btnGuardar.Icono = "";
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(111, 36);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            //
            // btnCancelar
            //
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(91, 36);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            //
            // PantallaCliente
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(820, 722);
            this.Name = "PantallaCliente";
            this.Subtitulo = "Datos del cliente y de su cuenta corriente";
            this.Text = "Nuevo cliente";
            this.Titulo = "Nuevo cliente";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.cuenta.ResumeLayout(false);
            this.cuenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDescuento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblCodigo;
        private ERPyME.Presentacion.Controles.CampoTexto txtCodigo;
        private System.Windows.Forms.Label lblCuit;
        private ERPyME.Presentacion.Controles.CampoTexto txtCuit;
        private System.Windows.Forms.Label lblNombre;
        private ERPyME.Presentacion.Controles.CampoTexto txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private ERPyME.Presentacion.Controles.CampoTexto txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private ERPyME.Presentacion.Controles.CampoTexto txtEmail;
        private System.Windows.Forms.Label lblDireccion;
        private ERPyME.Presentacion.Controles.CampoTexto txtDireccion;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblCuitError;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.NumericUpDown nudDescuento;
        private System.Windows.Forms.Label lblCondicion;
        private System.Windows.Forms.ComboBox cboCondicion;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel sepCuenta;
        private ERPyME.Presentacion.Controles.Tarjeta cuenta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImporte;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendiente;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Label lblTituloCuenta;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
