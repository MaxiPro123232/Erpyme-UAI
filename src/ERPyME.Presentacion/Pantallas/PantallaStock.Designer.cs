namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaStock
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.barra = new System.Windows.Forms.Panel();
            this.izquierda = new System.Windows.Forms.FlowLayoutPanel();
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chipTodos = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipBajo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.separador = new System.Windows.Forms.Panel();
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRubro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.barra.SuspendLayout();
            this.izquierda.SuspendLayout();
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
            this.izquierda.Controls.Add(this.chipTodos);
            this.izquierda.Controls.Add(this.chipBajo);
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.izquierda.Location = new System.Drawing.Point(0, 0);
            this.izquierda.Name = "izquierda";
            this.izquierda.Size = new System.Drawing.Size(512, 52);
            this.izquierda.TabIndex = 0;
            this.izquierda.WrapContents = false;
            //
            // txtBuscar
            //
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.txtBuscar.Marcador = "Buscar por código, producto o rubro...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(320, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // chipTodos
            //
            this.chipTodos.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipTodos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipTodos.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.chipTodos.Name = "chipTodos";
            this.chipTodos.Size = new System.Drawing.Size(83, 32);
            this.chipTodos.TabIndex = 1;
            this.chipTodos.Text = "Todos  0";
            //
            // chipBajo
            //
            this.chipBajo.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipBajo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipBajo.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.chipBajo.Name = "chipBajo";
            this.chipBajo.Size = new System.Drawing.Size(123, 32);
            this.chipBajo.TabIndex = 2;
            this.chipBajo.Text = "Bajo mínimo  0";
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(512, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(520, 52);
            this.derecha.TabIndex = 1;
            this.derecha.WrapContents = false;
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
            this.colProducto,
            this.colRubro,
            this.colStock,
            this.colMinimo,
            this.colPrecio,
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
            // colProducto
            //
            this.colProducto.FillWeight = 30F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colRubro
            //
            this.colRubro.FillWeight = 18F;
            this.colRubro.HeaderText = "Rubro";
            this.colRubro.Name = "colRubro";
            this.colRubro.ReadOnly = true;
            this.colRubro.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colStock
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colStock.DefaultCellStyle = dataGridViewCellStyle1;
            this.colStock.FillWeight = 11F;
            this.colStock.HeaderText = "Stock actual";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            this.colStock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colMinimo
            //
            this.colMinimo.DefaultCellStyle = dataGridViewCellStyle1;
            this.colMinimo.FillWeight = 11F;
            this.colMinimo.HeaderText = "Stock mínimo";
            this.colMinimo.Name = "colMinimo";
            this.colMinimo.ReadOnly = true;
            this.colMinimo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colPrecio
            //
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrecio.FillWeight = 13F;
            this.colPrecio.HeaderText = "Precio de venta";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            this.colPrecio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 12F;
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
            // PantallaStock
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaStock";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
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
        private ERPyME.Presentacion.Controles.BotonModerno chipTodos;
        private ERPyME.Presentacion.Controles.BotonModerno chipBajo;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRubro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinimo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblResumen;
    }
}
