namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaEmpresa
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
            this.barra = new System.Windows.Forms.Panel();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.cuerpo = new System.Windows.Forms.Panel();
            this.tarjetaDatos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblRazon = new System.Windows.Forms.Label();
            this.txtRazon = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblCuit = new System.Windows.Forms.Label();
            this.txtCuit = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblCondicion = new System.Windows.Forms.Label();
            this.cboCondicion = new System.Windows.Forms.ComboBox();
            this.lblIibb = new System.Windows.Forms.Label();
            this.txtIibb = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblInicio = new System.Windows.Forms.Label();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.txtDomicilio = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblPuntoVenta = new System.Windows.Forms.Label();
            this.nudPuntoVenta = new System.Windows.Forms.NumericUpDown();
            this.lblCuitError = new System.Windows.Forms.Label();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.sepVertical = new System.Windows.Forms.Panel();
            this.tarjetaFiscal = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblFiscal = new System.Windows.Forms.Label();
            this.lblTituloFiscal = new System.Windows.Forms.Label();
            this.barra.SuspendLayout();
            this.derecha.SuspendLayout();
            this.cuerpo.SuspendLayout();
            this.tarjetaDatos.SuspendLayout();
            this.tabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuntoVenta)).BeginInit();
            this.tarjetaFiscal.SuspendLayout();
            this.SuspendLayout();
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.barra.Controls.Add(this.lblAyuda);
            this.barra.Controls.Add(this.derecha);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(24, 18);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(1032, 52);
            this.barra.TabIndex = 0;
            //
            // lblAyuda
            //
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Location = new System.Drawing.Point(0, 0);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblAyuda.Size = new System.Drawing.Size(792, 52);
            this.lblAyuda.TabIndex = 1;
            this.lblAyuda.Text = "Estos datos identifican a la empresa en las facturas y encabezan los listados impresos.";
            this.lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnGuardar);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(792, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(240, 52);
            this.derecha.TabIndex = 0;
            this.derecha.WrapContents = false;
            //
            // btnGuardar
            //
            this.btnGuardar.Icono = "";
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(190, 36);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar cambios";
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
            // cuerpo
            //
            this.cuerpo.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.cuerpo.Controls.Add(this.tarjetaDatos);
            this.cuerpo.Controls.Add(this.sepVertical);
            this.cuerpo.Controls.Add(this.tarjetaFiscal);
            this.cuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cuerpo.Location = new System.Drawing.Point(24, 78);
            this.cuerpo.Name = "cuerpo";
            this.cuerpo.Size = new System.Drawing.Size(1032, 618);
            this.cuerpo.TabIndex = 2;
            //
            // tarjetaDatos
            //
            this.tarjetaDatos.Controls.Add(this.tabla);
            this.tarjetaDatos.Controls.Add(this.lblTituloDatos);
            this.tarjetaDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaDatos.Location = new System.Drawing.Point(0, 0);
            this.tarjetaDatos.Name = "tarjetaDatos";
            this.tarjetaDatos.Size = new System.Drawing.Size(656, 618);
            this.tarjetaDatos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.Controls.Add(this.lblRazon, 0, 0);
            this.tabla.Controls.Add(this.txtRazon, 1, 0);
            this.tabla.Controls.Add(this.lblCuit, 0, 1);
            this.tabla.Controls.Add(this.txtCuit, 1, 1);
            this.tabla.Controls.Add(this.lblCondicion, 2, 1);
            this.tabla.Controls.Add(this.cboCondicion, 3, 1);
            this.tabla.Controls.Add(this.lblIibb, 0, 2);
            this.tabla.Controls.Add(this.txtIibb, 1, 2);
            this.tabla.Controls.Add(this.lblInicio, 2, 2);
            this.tabla.Controls.Add(this.dtpInicio, 3, 2);
            this.tabla.Controls.Add(this.lblDomicilio, 0, 3);
            this.tabla.Controls.Add(this.txtDomicilio, 1, 3);
            this.tabla.Controls.Add(this.lblTelefono, 0, 4);
            this.tabla.Controls.Add(this.txtTelefono, 1, 4);
            this.tabla.Controls.Add(this.lblEmail, 2, 4);
            this.tabla.Controls.Add(this.txtEmail, 3, 4);
            this.tabla.Controls.Add(this.lblPuntoVenta, 0, 5);
            this.tabla.Controls.Add(this.nudPuntoVenta, 1, 5);
            this.tabla.Controls.Add(this.lblCuitError, 1, 6);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 8;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Size = new System.Drawing.Size(620, 548);
            this.tabla.TabIndex = 0;
            //
            // lblRazon
            //
            this.lblRazon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRazon.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRazon.Name = "lblRazon";
            this.lblRazon.TabIndex = 20;
            this.lblRazon.Text = "Razón social";
            this.lblRazon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtRazon
            //
            this.tabla.SetColumnSpan(this.txtRazon, 3);
            this.txtRazon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRazon.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtRazon.Marcador = "Ej.: Distribuidora del Litoral SRL";
            this.txtRazon.Name = "txtRazon";
            this.txtRazon.TabIndex = 0;
            //
            // lblCuit
            //
            this.lblCuit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuit.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCuit.Name = "lblCuit";
            this.lblCuit.TabIndex = 21;
            this.lblCuit.Text = "CUIT";
            this.lblCuit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCuit
            //
            this.txtCuit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCuit.Margin = new System.Windows.Forms.Padding(0, 4, 12, 4);
            this.txtCuit.Marcador = "30-12345678-9";
            this.txtCuit.Name = "txtCuit";
            this.txtCuit.TabIndex = 1;
            //
            // lblCondicion
            //
            this.lblCondicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCondicion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCondicion.Name = "lblCondicion";
            this.lblCondicion.TabIndex = 22;
            this.lblCondicion.Text = "Condición IVA";
            this.lblCondicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboCondicion
            //
            this.cboCondicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCondicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCondicion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCondicion.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.cboCondicion.Name = "cboCondicion";
            this.cboCondicion.TabIndex = 2;
            //
            // lblIibb
            //
            this.lblIibb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIibb.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblIibb.Name = "lblIibb";
            this.lblIibb.TabIndex = 23;
            this.lblIibb.Text = "Ingresos Brutos";
            this.lblIibb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtIibb
            //
            this.txtIibb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIibb.Margin = new System.Windows.Forms.Padding(0, 4, 12, 4);
            this.txtIibb.Marcador = "Número de inscripción";
            this.txtIibb.Name = "txtIibb";
            this.txtIibb.TabIndex = 3;
            //
            // lblInicio
            //
            this.lblInicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInicio.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.TabIndex = 24;
            this.lblInicio.Text = "Inicio de actividades";
            this.lblInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpInicio
            //
            this.dtpInicio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicio.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.ShowCheckBox = true;
            this.dtpInicio.Size = new System.Drawing.Size(150, 25);
            this.dtpInicio.TabIndex = 4;
            //
            // lblDomicilio
            //
            this.lblDomicilio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDomicilio.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.TabIndex = 25;
            this.lblDomicilio.Text = "Domicilio comercial";
            this.lblDomicilio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtDomicilio
            //
            this.tabla.SetColumnSpan(this.txtDomicilio, 3);
            this.txtDomicilio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDomicilio.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtDomicilio.Marcador = "Calle, número, localidad";
            this.txtDomicilio.Name = "txtDomicilio";
            this.txtDomicilio.TabIndex = 5;
            //
            // lblTelefono
            //
            this.lblTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.TabIndex = 26;
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTelefono
            //
            this.txtTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(0, 4, 12, 4);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.TabIndex = 6;
            //
            // lblEmail
            //
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 27;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 7;
            //
            // lblPuntoVenta
            //
            this.lblPuntoVenta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPuntoVenta.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPuntoVenta.Name = "lblPuntoVenta";
            this.lblPuntoVenta.TabIndex = 28;
            this.lblPuntoVenta.Text = "Punto de venta";
            this.lblPuntoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nudPuntoVenta
            //
            this.nudPuntoVenta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudPuntoVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudPuntoVenta.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.nudPuntoVenta.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudPuntoVenta.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPuntoVenta.Name = "nudPuntoVenta";
            this.nudPuntoVenta.Size = new System.Drawing.Size(100, 25);
            this.nudPuntoVenta.TabIndex = 8;
            this.nudPuntoVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPuntoVenta.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblCuitError
            //
            this.tabla.SetColumnSpan(this.lblCuitError, 3);
            this.lblCuitError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuitError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCuitError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCuitError.Name = "lblCuitError";
            this.lblCuitError.TabIndex = 29;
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
            this.lblTituloDatos.Size = new System.Drawing.Size(620, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos de la empresa";
            //
            // sepVertical
            //
            this.sepVertical.BackColor = System.Drawing.Color.Transparent;
            this.sepVertical.Dock = System.Windows.Forms.DockStyle.Right;
            this.sepVertical.Location = new System.Drawing.Point(656, 0);
            this.sepVertical.Name = "sepVertical";
            this.sepVertical.Size = new System.Drawing.Size(16, 618);
            this.sepVertical.TabIndex = 1;
            //
            // tarjetaFiscal
            //
            this.tarjetaFiscal.Controls.Add(this.lblFiscal);
            this.tarjetaFiscal.Controls.Add(this.lblTituloFiscal);
            this.tarjetaFiscal.Dock = System.Windows.Forms.DockStyle.Right;
            this.tarjetaFiscal.Location = new System.Drawing.Point(672, 0);
            this.tarjetaFiscal.Name = "tarjetaFiscal";
            this.tarjetaFiscal.Size = new System.Drawing.Size(360, 618);
            this.tarjetaFiscal.TabIndex = 2;
            //
            // lblFiscal
            //
            this.lblFiscal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFiscal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblFiscal.Location = new System.Drawing.Point(18, 52);
            this.lblFiscal.Name = "lblFiscal";
            this.lblFiscal.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblFiscal.Size = new System.Drawing.Size(324, 548);
            this.lblFiscal.TabIndex = 0;
            this.lblFiscal.Text = "Qué comprobantes emite la empresa según su condición frente al IVA.";
            //
            // lblTituloFiscal
            //
            this.lblTituloFiscal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloFiscal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloFiscal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloFiscal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloFiscal.Location = new System.Drawing.Point(18, 18);
            this.lblTituloFiscal.Name = "lblTituloFiscal";
            this.lblTituloFiscal.Size = new System.Drawing.Size(324, 34);
            this.lblTituloFiscal.TabIndex = 1;
            this.lblTituloFiscal.Text = "Facturación";
            //
            // PantallaEmpresa
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.cuerpo);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaEmpresa";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.cuerpo.ResumeLayout(false);
            this.cuerpo.PerformLayout();
            this.tarjetaDatos.ResumeLayout(false);
            this.tarjetaDatos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuntoVenta)).EndInit();
            this.tarjetaFiscal.ResumeLayout(false);
            this.tarjetaFiscal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private System.Windows.Forms.Panel separador;
        private System.Windows.Forms.Panel cuerpo;
        private ERPyME.Presentacion.Controles.Tarjeta tarjetaDatos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblRazon;
        private ERPyME.Presentacion.Controles.CampoTexto txtRazon;
        private System.Windows.Forms.Label lblCuit;
        private ERPyME.Presentacion.Controles.CampoTexto txtCuit;
        private System.Windows.Forms.Label lblCondicion;
        private System.Windows.Forms.ComboBox cboCondicion;
        private System.Windows.Forms.Label lblIibb;
        private ERPyME.Presentacion.Controles.CampoTexto txtIibb;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Label lblDomicilio;
        private ERPyME.Presentacion.Controles.CampoTexto txtDomicilio;
        private System.Windows.Forms.Label lblTelefono;
        private ERPyME.Presentacion.Controles.CampoTexto txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private ERPyME.Presentacion.Controles.CampoTexto txtEmail;
        private System.Windows.Forms.Label lblPuntoVenta;
        private System.Windows.Forms.NumericUpDown nudPuntoVenta;
        private System.Windows.Forms.Label lblCuitError;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel sepVertical;
        private ERPyME.Presentacion.Controles.Tarjeta tarjetaFiscal;
        private System.Windows.Forms.Label lblFiscal;
        private System.Windows.Forms.Label lblTituloFiscal;
    }
}
