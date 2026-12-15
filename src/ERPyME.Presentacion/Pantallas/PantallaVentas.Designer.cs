namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaVentas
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
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNueva = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnVer = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnExportar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colForma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendiente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVendedor = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.izquierda.Controls.Add(this.dtpDesde);
            this.izquierda.Controls.Add(this.dtpHasta);
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.izquierda.Location = new System.Drawing.Point(0, 0);
            this.izquierda.Name = "izquierda";
            this.izquierda.Size = new System.Drawing.Size(622, 52);
            this.izquierda.TabIndex = 0;
            this.izquierda.WrapContents = false;
            //
            // txtBuscar
            //
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.txtBuscar.Marcador = "Número o cliente...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(220, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // cboEstado
            //
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboEstado.Items.AddRange(new object[] {
            "Todos los estados",
            "Pagada",
            "Pendiente de pago",
            "Anulada"});
            this.cboEstado.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(170, 25);
            this.cboEstado.TabIndex = 1;
            //
            // dtpDesde
            //
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(120, 25);
            this.dtpDesde.TabIndex = 2;
            //
            // dtpHasta
            //
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(4, 10, 0, 0);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(120, 25);
            this.dtpHasta.TabIndex = 3;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnNueva);
            this.derecha.Controls.Add(this.btnVer);
            this.derecha.Controls.Add(this.btnExportar);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(622, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(410, 52);
            this.derecha.TabIndex = 1;
            this.derecha.WrapContents = false;
            //
            // btnNueva
            //
            this.btnNueva.Icono = "";
            this.btnNueva.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnNueva.Name = "btnNueva";
            this.btnNueva.Size = new System.Drawing.Size(139, 36);
            this.btnNueva.TabIndex = 0;
            this.btnNueva.Text = "Nueva venta";
            //
            // btnVer
            //
            this.btnVer.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnVer.Icono = "";
            this.btnVer.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnVer.Name = "btnVer";
            this.btnVer.Size = new System.Drawing.Size(125, 36);
            this.btnVer.TabIndex = 1;
            this.btnVer.Text = "Ver detalle";
            //
            // btnExportar
            //
            this.btnExportar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnExportar.Icono = "";
            this.btnExportar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(114, 36);
            this.btnExportar.TabIndex = 2;
            this.btnExportar.Text = "Exportar";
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
            this.colNumero,
            this.colFecha,
            this.colCliente,
            this.colForma,
            this.colTotal,
            this.colPendiente,
            this.colVendedor,
            this.colEstado});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 12);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(1008, 564);
            this.grilla.TabIndex = 0;
            //
            // colNumero
            //
            this.colNumero.FillWeight = 10F;
            this.colNumero.HeaderText = "Número";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            this.colNumero.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 10F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colCliente
            //
            this.colCliente.FillWeight = 26F;
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            this.colCliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colForma
            //
            this.colForma.FillWeight = 14F;
            this.colForma.HeaderText = "Forma de pago";
            this.colForma.Name = "colForma";
            this.colForma.ReadOnly = true;
            this.colForma.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colTotal
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTotal.DefaultCellStyle = dataGridViewCellStyle1;
            this.colTotal.FillWeight = 12F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            this.colTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colPendiente
            //
            this.colPendiente.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPendiente.FillWeight = 12F;
            this.colPendiente.HeaderText = "Pendiente";
            this.colPendiente.Name = "colPendiente";
            this.colPendiente.ReadOnly = true;
            this.colPendiente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colVendedor
            //
            this.colVendedor.FillWeight = 12F;
            this.colVendedor.HeaderText = "Vendedor";
            this.colVendedor.Name = "colVendedor";
            this.colVendedor.ReadOnly = true;
            this.colVendedor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 14F;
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
            // PantallaVentas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaVentas";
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
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnNueva;
        private ERPyME.Presentacion.Controles.BotonModerno btnVer;
        private ERPyME.Presentacion.Controles.BotonModerno btnExportar;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colForma;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendiente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVendedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Timer demora;
    }
}
