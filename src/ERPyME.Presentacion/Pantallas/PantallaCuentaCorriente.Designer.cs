namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaCuentaCorriente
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.izquierda = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lista = new ERPyME.Presentacion.Controles.Grilla();
            this.colListaNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListaSaldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sepBuscar = new System.Windows.Forms.Panel();
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblTituloProveedores = new System.Windows.Forms.Label();
            this.derecha = new System.Windows.Forms.Panel();
            this.mov = new ERPyME.Presentacion.Controles.Tarjeta();
            this.movimientos = new ERPyME.Presentacion.Controles.Grilla();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDebito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sepMovimientos = new System.Windows.Forms.Panel();
            this.barra = new System.Windows.Forms.Panel();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.btnPagar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.sepBotones = new System.Windows.Forms.Panel();
            this.btnComprobantes = new ERPyME.Presentacion.Controles.BotonModerno();
            this.sepIndicadores = new System.Windows.Forms.Panel();
            this.indicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indAnterior = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indDebitos = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indCreditos = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indSaldo = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.izquierda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lista)).BeginInit();
            this.derecha.SuspendLayout();
            this.mov.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.movimientos)).BeginInit();
            this.barra.SuspendLayout();
            this.indicadores.SuspendLayout();
            this.SuspendLayout();
            //
            // izquierda
            //
            this.izquierda.Controls.Add(this.lista);
            this.izquierda.Controls.Add(this.sepBuscar);
            this.izquierda.Controls.Add(this.txtBuscar);
            this.izquierda.Controls.Add(this.lblTituloProveedores);
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Left;
            this.izquierda.Location = new System.Drawing.Point(24, 18);
            this.izquierda.Name = "izquierda";
            this.izquierda.Padding = new System.Windows.Forms.Padding(14);
            this.izquierda.Size = new System.Drawing.Size(320, 678);
            this.izquierda.TabIndex = 1;
            //
            // lista
            //
            this.lista.ColumnHeadersVisible = false;
            this.lista.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colListaNombre,
            this.colListaSaldo});
            this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lista.Location = new System.Drawing.Point(14, 94);
            this.lista.Name = "lista";
            this.lista.ReadOnly = true;
            this.lista.RowTemplate.Height = 44;
            this.lista.Size = new System.Drawing.Size(292, 570);
            this.lista.TabIndex = 1;
            //
            // colListaNombre
            //
            this.colListaNombre.FillWeight = 62F;
            this.colListaNombre.HeaderText = "Proveedor";
            this.colListaNombre.Name = "colListaNombre";
            this.colListaNombre.ReadOnly = true;
            this.colListaNombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colListaSaldo
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colListaSaldo.DefaultCellStyle = dataGridViewCellStyle1;
            this.colListaSaldo.FillWeight = 38F;
            this.colListaSaldo.HeaderText = "Saldo";
            this.colListaSaldo.Name = "colListaSaldo";
            this.colListaSaldo.ReadOnly = true;
            this.colListaSaldo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // sepBuscar
            //
            this.sepBuscar.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepBuscar.Location = new System.Drawing.Point(14, 84);
            this.sepBuscar.Name = "sepBuscar";
            this.sepBuscar.Size = new System.Drawing.Size(292, 10);
            this.sepBuscar.TabIndex = 2;
            //
            // txtBuscar
            //
            this.txtBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBuscar.Location = new System.Drawing.Point(14, 48);
            this.txtBuscar.Marcador = "Buscar proveedor...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(292, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // lblTituloProveedores
            //
            this.lblTituloProveedores.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloProveedores.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProveedores.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloProveedores.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloProveedores.Location = new System.Drawing.Point(14, 14);
            this.lblTituloProveedores.Name = "lblTituloProveedores";
            this.lblTituloProveedores.Size = new System.Drawing.Size(292, 34);
            this.lblTituloProveedores.TabIndex = 3;
            this.lblTituloProveedores.Text = "Proveedores";
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.mov);
            this.derecha.Controls.Add(this.sepIndicadores);
            this.derecha.Controls.Add(this.indicadores);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.derecha.Location = new System.Drawing.Point(344, 18);
            this.derecha.Name = "derecha";
            this.derecha.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.derecha.Size = new System.Drawing.Size(712, 678);
            this.derecha.TabIndex = 0;
            //
            // mov
            //
            this.mov.Controls.Add(this.movimientos);
            this.mov.Controls.Add(this.sepMovimientos);
            this.mov.Controls.Add(this.barra);
            this.mov.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mov.Location = new System.Drawing.Point(16, 134);
            this.mov.Name = "mov";
            this.mov.Size = new System.Drawing.Size(696, 544);
            this.mov.TabIndex = 0;
            //
            // movimientos
            //
            this.movimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFecha,
            this.colTipo,
            this.colDescripcion,
            this.colDebito,
            this.colCredito,
            this.colSaldo});
            this.movimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movimientos.Location = new System.Drawing.Point(18, 70);
            this.movimientos.Name = "movimientos";
            this.movimientos.ReadOnly = true;
            this.movimientos.Size = new System.Drawing.Size(660, 456);
            this.movimientos.TabIndex = 0;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 14F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colTipo
            //
            this.colTipo.FillWeight = 11F;
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            this.colTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colDescripcion
            //
            this.colDescripcion.FillWeight = 37F;
            this.colDescripcion.HeaderText = "Movimiento";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ReadOnly = true;
            this.colDescripcion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colDebito
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDebito.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDebito.FillWeight = 13F;
            this.colDebito.HeaderText = "Débito";
            this.colDebito.Name = "colDebito";
            this.colDebito.ReadOnly = true;
            this.colDebito.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colCredito
            //
            this.colCredito.DefaultCellStyle = dataGridViewCellStyle2;
            this.colCredito.FillWeight = 13F;
            this.colCredito.HeaderText = "Crédito";
            this.colCredito.Name = "colCredito";
            this.colCredito.ReadOnly = true;
            this.colCredito.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colSaldo
            //
            this.colSaldo.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSaldo.FillWeight = 14F;
            this.colSaldo.HeaderText = "Saldo";
            this.colSaldo.Name = "colSaldo";
            this.colSaldo.ReadOnly = true;
            this.colSaldo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // sepMovimientos
            //
            this.sepMovimientos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepMovimientos.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepMovimientos.Location = new System.Drawing.Point(18, 62);
            this.sepMovimientos.Name = "sepMovimientos";
            this.sepMovimientos.Size = new System.Drawing.Size(660, 8);
            this.sepMovimientos.TabIndex = 1;
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barra.Controls.Add(this.lblProveedor);
            this.barra.Controls.Add(this.btnPagar);
            this.barra.Controls.Add(this.sepBotones);
            this.barra.Controls.Add(this.btnComprobantes);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(18, 18);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(660, 44);
            this.barra.TabIndex = 2;
            //
            // lblProveedor
            //
            this.lblProveedor.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblProveedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProveedor.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblProveedor.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblProveedor.Location = new System.Drawing.Point(0, 0);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(278, 44);
            this.lblProveedor.TabIndex = 3;
            this.lblProveedor.Text = "Proveedor seleccionado";
            this.lblProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnPagar
            //
            this.btnPagar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPagar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnPagar.Icono = "";
            this.btnPagar.Location = new System.Drawing.Point(278, 0);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new System.Drawing.Size(151, 44);
            this.btnPagar.TabIndex = 0;
            this.btnPagar.Text = "Registrar pago";
            //
            // sepBotones
            //
            this.sepBotones.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepBotones.Dock = System.Windows.Forms.DockStyle.Right;
            this.sepBotones.Location = new System.Drawing.Point(429, 0);
            this.sepBotones.Name = "sepBotones";
            this.sepBotones.Size = new System.Drawing.Size(8, 44);
            this.sepBotones.TabIndex = 2;
            //
            // btnComprobantes
            //
            this.btnComprobantes.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnComprobantes.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnComprobantes.Icono = "";
            this.btnComprobantes.Location = new System.Drawing.Point(437, 0);
            this.btnComprobantes.Name = "btnComprobantes";
            this.btnComprobantes.Size = new System.Drawing.Size(223, 44);
            this.btnComprobantes.TabIndex = 1;
            this.btnComprobantes.Text = "Comprobantes pendientes";
            //
            // sepIndicadores
            //
            this.sepIndicadores.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.sepIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepIndicadores.Location = new System.Drawing.Point(16, 118);
            this.sepIndicadores.Name = "sepIndicadores";
            this.sepIndicadores.Size = new System.Drawing.Size(696, 16);
            this.sepIndicadores.TabIndex = 1;
            //
            // indicadores
            //
            this.indicadores.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.indicadores.ColumnCount = 4;
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.Controls.Add(this.indAnterior, 0, 0);
            this.indicadores.Controls.Add(this.indDebitos, 1, 0);
            this.indicadores.Controls.Add(this.indCreditos, 2, 0);
            this.indicadores.Controls.Add(this.indSaldo, 3, 0);
            this.indicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.indicadores.Location = new System.Drawing.Point(16, 0);
            this.indicadores.Name = "indicadores";
            this.indicadores.RowCount = 1;
            this.indicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.indicadores.Size = new System.Drawing.Size(696, 118);
            this.indicadores.TabIndex = 2;
            //
            // indAnterior
            //
            this.indAnterior.ColorAcento = System.Drawing.Color.FromArgb(120, 127, 140);
            this.indAnterior.Cursor = System.Windows.Forms.Cursors.Default;
            this.indAnterior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indAnterior.Icono = "";
            this.indAnterior.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.indAnterior.Name = "indAnterior";
            this.indAnterior.TabIndex = 0;
            this.indAnterior.Titulo = "Saldo anterior";
            //
            // indDebitos
            //
            this.indDebitos.ColorAcento = System.Drawing.Color.FromArgb(220, 38, 38);
            this.indDebitos.Cursor = System.Windows.Forms.Cursors.Default;
            this.indDebitos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indDebitos.Icono = "";
            this.indDebitos.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.indDebitos.Name = "indDebitos";
            this.indDebitos.TabIndex = 1;
            this.indDebitos.Titulo = "Débitos (compras)";
            //
            // indCreditos
            //
            this.indCreditos.ColorAcento = System.Drawing.Color.FromArgb(22, 163, 74);
            this.indCreditos.Cursor = System.Windows.Forms.Cursors.Default;
            this.indCreditos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indCreditos.Icono = "";
            this.indCreditos.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.indCreditos.Name = "indCreditos";
            this.indCreditos.TabIndex = 2;
            this.indCreditos.Titulo = "Créditos (pagos)";
            //
            // indSaldo
            //
            this.indSaldo.ColorAcento = System.Drawing.Color.FromArgb(124, 58, 237);
            this.indSaldo.Cursor = System.Windows.Forms.Cursors.Default;
            this.indSaldo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indSaldo.Icono = "";
            this.indSaldo.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.indSaldo.Name = "indSaldo";
            this.indSaldo.TabIndex = 3;
            this.indSaldo.Titulo = "Saldo actual";
            //
            // PantallaCuentaCorriente
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.derecha);
            this.Controls.Add(this.izquierda);
            this.Name = "PantallaCuentaCorriente";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lista)).EndInit();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.mov.ResumeLayout(false);
            this.mov.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.movimientos)).EndInit();
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.indicadores.ResumeLayout(false);
            this.indicadores.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta izquierda;
        private ERPyME.Presentacion.Controles.Grilla lista;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaSaldo;
        private System.Windows.Forms.Panel sepBuscar;
        private ERPyME.Presentacion.Controles.CampoTexto txtBuscar;
        private System.Windows.Forms.Label lblTituloProveedores;
        private System.Windows.Forms.Panel derecha;
        private ERPyME.Presentacion.Controles.Tarjeta mov;
        private ERPyME.Presentacion.Controles.Grilla movimientos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDebito;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredito;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaldo;
        private System.Windows.Forms.Panel sepMovimientos;
        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.Label lblProveedor;
        private ERPyME.Presentacion.Controles.BotonModerno btnPagar;
        private System.Windows.Forms.Panel sepBotones;
        private ERPyME.Presentacion.Controles.BotonModerno btnComprobantes;
        private System.Windows.Forms.Panel sepIndicadores;
        private System.Windows.Forms.TableLayoutPanel indicadores;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indAnterior;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indDebitos;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indCreditos;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indSaldo;
    }
}
