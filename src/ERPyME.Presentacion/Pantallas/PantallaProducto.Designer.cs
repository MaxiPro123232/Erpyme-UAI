namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaProducto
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
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblRubro = new System.Windows.Forms.Label();
            this.cboRubro = new System.Windows.Forms.ComboBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.lblAlicuota = new System.Windows.Forms.Label();
            this.cboAlicuota = new System.Windows.Forms.ComboBox();
            this.lblMinimo = new System.Windows.Forms.Label();
            this.nudMinimo = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblNotaStock = new System.Windows.Forms.Label();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(620, 518);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnGuardar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 598);
            this.Botonera.Size = new System.Drawing.Size(620, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(572, 494);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Controls.Add(this.lblCodigo, 0, 0);
            this.tabla.Controls.Add(this.txtCodigo, 1, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblDescripcion, 0, 2);
            this.tabla.Controls.Add(this.txtDescripcion, 1, 2);
            this.tabla.Controls.Add(this.lblRubro, 0, 3);
            this.tabla.Controls.Add(this.cboRubro, 1, 3);
            this.tabla.Controls.Add(this.lblPrecio, 0, 4);
            this.tabla.Controls.Add(this.nudPrecio, 1, 4);
            this.tabla.Controls.Add(this.lblAlicuota, 0, 5);
            this.tabla.Controls.Add(this.cboAlicuota, 1, 5);
            this.tabla.Controls.Add(this.lblMinimo, 0, 6);
            this.tabla.Controls.Add(this.nudMinimo, 1, 6);
            this.tabla.Controls.Add(this.lblStock, 0, 7);
            this.tabla.Controls.Add(this.nudStock, 1, 7);
            this.tabla.Controls.Add(this.lblNotaStock, 1, 8);
            this.tabla.Controls.Add(this.chkActivo, 1, 9);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 10;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.Size = new System.Drawing.Size(536, 424);
            this.tabla.TabIndex = 0;
            //
            // lblCodigo
            //
            this.lblCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.TabIndex = 20;
            this.lblCodigo.Text = "Código";
            this.lblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCodigo
            //
            this.txtCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(0, 3, 300, 3);
            this.txtCodigo.Marcador = "Ej.: P0001";
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.TabIndex = 0;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 21;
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
            this.lblDescripcion.TabIndex = 22;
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
            // lblRubro
            //
            this.lblRubro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRubro.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRubro.Name = "lblRubro";
            this.lblRubro.TabIndex = 23;
            this.lblRubro.Text = "Rubro";
            this.lblRubro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboRubro
            //
            this.cboRubro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboRubro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRubro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRubro.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboRubro.Name = "cboRubro";
            this.cboRubro.TabIndex = 3;
            //
            // lblPrecio
            //
            this.lblPrecio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.TabIndex = 24;
            this.lblPrecio.Text = "Precio de venta";
            this.lblPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nudPrecio
            //
            this.nudPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.nudPrecio.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(160, 25);
            this.nudPrecio.TabIndex = 4;
            this.nudPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPrecio.ThousandsSeparator = true;
            //
            // lblAlicuota
            //
            this.lblAlicuota.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAlicuota.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAlicuota.Name = "lblAlicuota";
            this.lblAlicuota.TabIndex = 28;
            this.lblAlicuota.Text = "Alícuota IVA";
            this.lblAlicuota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboAlicuota
            //
            this.cboAlicuota.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cboAlicuota.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlicuota.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboAlicuota.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboAlicuota.Name = "cboAlicuota";
            this.cboAlicuota.Size = new System.Drawing.Size(160, 25);
            this.cboAlicuota.TabIndex = 5;
            //
            // lblMinimo
            //
            this.lblMinimo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMinimo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMinimo.Name = "lblMinimo";
            this.lblMinimo.TabIndex = 25;
            this.lblMinimo.Text = "Stock mínimo";
            this.lblMinimo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nudMinimo
            //
            this.nudMinimo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudMinimo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudMinimo.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.nudMinimo.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudMinimo.Name = "nudMinimo";
            this.nudMinimo.Size = new System.Drawing.Size(100, 25);
            this.nudMinimo.TabIndex = 5;
            this.nudMinimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblStock
            //
            this.lblStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStock.Name = "lblStock";
            this.lblStock.TabIndex = 26;
            this.lblStock.Text = "Stock inicial";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nudStock
            //
            this.nudStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStock.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.nudStock.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(100, 25);
            this.nudStock.TabIndex = 6;
            this.nudStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblNotaStock
            //
            this.lblNotaStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotaStock.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNotaStock.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNotaStock.Name = "lblNotaStock";
            this.lblNotaStock.TabIndex = 27;
            this.lblNotaStock.Text = "Después del alta, el stock solo cambia con las recepciones de mercadería y las ventas.";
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
            this.chkActivo.Text = "Producto activo (los inactivos no se pueden comprar ni vender)";
            this.chkActivo.UseVisualStyleBackColor = false;
            //
            // lblTituloDatos
            //
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDatos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(536, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos del producto";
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
            // PantallaProducto
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(620, 662);
            this.Name = "PantallaProducto";
            this.Subtitulo = "Datos del producto, rubro, precio y stock mínimo";
            this.Text = "Nuevo producto";
            this.Titulo = "Nuevo producto";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblCodigo;
        private ERPyME.Presentacion.Controles.CampoTexto txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private ERPyME.Presentacion.Controles.CampoTexto txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private ERPyME.Presentacion.Controles.CampoTexto txtDescripcion;
        private System.Windows.Forms.Label lblRubro;
        private System.Windows.Forms.ComboBox cboRubro;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.Label lblAlicuota;
        private System.Windows.Forms.ComboBox cboAlicuota;
        private System.Windows.Forms.Label lblMinimo;
        private System.Windows.Forms.NumericUpDown nudMinimo;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblNotaStock;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblTituloDatos;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
