namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaRecepcionRegistrada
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
            this.exito = new ERPyME.Presentacion.Controles.PanelExito();
            this.separador = new System.Windows.Forms.Panel();
            this.stock = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAntes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecibido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAhora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTituloStock = new System.Windows.Forms.Label();
            this.sepCuenta = new System.Windows.Forms.Panel();
            this.cuenta = new System.Windows.Forms.Panel();
            this.lblCuenta = new System.Windows.Forms.Label();
            this.btnAceptar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.stock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.cuenta.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.stock);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.exito);
            this.Contenido.Controls.Add(this.sepCuenta);
            this.Contenido.Controls.Add(this.cuenta);
            this.Contenido.Size = new System.Drawing.Size(720, 416);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnAceptar);
            this.Botonera.Location = new System.Drawing.Point(0, 496);
            this.Botonera.Size = new System.Drawing.Size(720, 64);
            //
            // exito
            //
            this.exito.Dock = System.Windows.Forms.DockStyle.Top;
            this.exito.Location = new System.Drawing.Point(24, 16);
            this.exito.Name = "exito";
            this.exito.Size = new System.Drawing.Size(672, 78);
            this.exito.TabIndex = 0;
            this.exito.Detalle = "Orden OC-0000 → Recibida";
            this.exito.Titulo = "La mercadería se ingresó al stock correctamente";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 94);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(672, 12);
            this.separador.TabIndex = 1;
            //
            // stock
            //
            this.stock.Controls.Add(this.grilla);
            this.stock.Controls.Add(this.lblTituloStock);
            this.stock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stock.Location = new System.Drawing.Point(24, 106);
            this.stock.Name = "stock";
            this.stock.Size = new System.Drawing.Size(672, 244);
            this.stock.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colAntes,
            this.colRecibido,
            this.colAhora});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 52);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(636, 174);
            this.grilla.TabIndex = 0;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 40F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colAntes
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAntes.DefaultCellStyle = dataGridViewCellStyle1;
            this.colAntes.FillWeight = 18F;
            this.colAntes.HeaderText = "Stock anterior";
            this.colAntes.Name = "colAntes";
            this.colAntes.ReadOnly = true;
            this.colAntes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colRecibido
            //
            this.colRecibido.DefaultCellStyle = dataGridViewCellStyle1;
            this.colRecibido.FillWeight = 14F;
            this.colRecibido.HeaderText = "Recibido";
            this.colRecibido.Name = "colRecibido";
            this.colRecibido.ReadOnly = true;
            this.colRecibido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colAhora
            //
            this.colAhora.DefaultCellStyle = dataGridViewCellStyle1;
            this.colAhora.FillWeight = 18F;
            this.colAhora.HeaderText = "Stock actual";
            this.colAhora.Name = "colAhora";
            this.colAhora.ReadOnly = true;
            this.colAhora.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // lblTituloStock
            //
            this.lblTituloStock.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloStock.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloStock.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloStock.Location = new System.Drawing.Point(18, 18);
            this.lblTituloStock.Name = "lblTituloStock";
            this.lblTituloStock.Size = new System.Drawing.Size(636, 34);
            this.lblTituloStock.TabIndex = 1;
            this.lblTituloStock.Text = "Stock actualizado";
            //
            // sepCuenta
            //
            this.sepCuenta.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sepCuenta.Location = new System.Drawing.Point(24, 350);
            this.sepCuenta.Name = "sepCuenta";
            this.sepCuenta.Size = new System.Drawing.Size(672, 12);
            this.sepCuenta.TabIndex = 3;
            //
            // cuenta
            //
            this.cuenta.BackColor = System.Drawing.Color.FromArgb(239, 231, 252);
            this.cuenta.Controls.Add(this.lblCuenta);
            this.cuenta.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cuenta.Location = new System.Drawing.Point(24, 362);
            this.cuenta.Name = "cuenta";
            this.cuenta.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.cuenta.Size = new System.Drawing.Size(672, 46);
            this.cuenta.TabIndex = 4;
            //
            // lblCuenta
            //
            this.lblCuenta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuenta.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblCuenta.ForeColor = System.Drawing.Color.FromArgb(99, 46, 189);
            this.lblCuenta.Location = new System.Drawing.Point(14, 0);
            this.lblCuenta.Name = "lblCuenta";
            this.lblCuenta.Size = new System.Drawing.Size(644, 46);
            this.lblCuenta.TabIndex = 0;
            this.lblCuenta.Text = "Cuenta corriente del proveedor: débito y saldo actual";
            this.lblCuenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnAceptar
            //
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.Icono = "";
            this.btnAceptar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(109, 36);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.Text = "Aceptar";
            //
            // PantallaRecepcionRegistrada
            //
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(720, 560);
            this.Name = "PantallaRecepcionRegistrada";
            this.Subtitulo = "Fecha · Remito · Comprobante";
            this.Text = "Recepción registrada";
            this.Titulo = "Recepción registrada";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.stock.ResumeLayout(false);
            this.stock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.cuenta.ResumeLayout(false);
            this.cuenta.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.PanelExito exito;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta stock;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAntes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecibido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAhora;
        private System.Windows.Forms.Label lblTituloStock;
        private System.Windows.Forms.Panel sepCuenta;
        private System.Windows.Forms.Panel cuenta;
        private System.Windows.Forms.Label lblCuenta;
        private ERPyME.Presentacion.Controles.BotonModerno btnAceptar;
    }
}
