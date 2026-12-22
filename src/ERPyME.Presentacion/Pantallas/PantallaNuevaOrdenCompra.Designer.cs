namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaNuevaOrdenCompra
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cab = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cajaProveedor = new System.Windows.Forms.Panel();
            this.cboProveedor = new System.Windows.Forms.ComboBox();
            this.btnBuscarProveedor = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblFechaTitulo = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblCondicionTitulo = new System.Windows.Forms.Label();
            this.lblCondicion = new System.Windows.Forms.Label();
            this.lblEntrega = new System.Windows.Forms.Label();
            this.dtpEntrega = new System.Windows.Forms.DateTimePicker();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new ERPyME.Presentacion.Controles.CampoTexto();
            this.separador = new System.Windows.Forms.Panel();
            this.prod = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCodProv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlazo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.barra = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSugerir = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnLimpiar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblTituloProductos = new System.Windows.Forms.Label();
            this.pie = new System.Windows.Forms.Panel();
            this.aviso = new System.Windows.Forms.Panel();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnConfirmar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnBorrador = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.cab.SuspendLayout();
            this.tabla.SuspendLayout();
            this.cajaProveedor.SuspendLayout();
            this.prod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.barra.SuspendLayout();
            this.pie.SuspendLayout();
            this.aviso.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.prod);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.cab);
            this.Contenido.Controls.Add(this.pie);
            this.Contenido.Size = new System.Drawing.Size(1000, 576);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnConfirmar);
            this.Botonera.Controls.Add(this.btnBorrador);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 656);
            this.Botonera.Size = new System.Drawing.Size(1000, 64);
            //
            // cab
            //
            this.cab.Controls.Add(this.tabla);
            this.cab.Dock = System.Windows.Forms.DockStyle.Top;
            this.cab.Location = new System.Drawing.Point(24, 16);
            this.cab.Name = "cab";
            this.cab.Size = new System.Drawing.Size(952, 150);
            this.cab.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tabla.Controls.Add(this.lblProveedor, 0, 0);
            this.tabla.Controls.Add(this.cajaProveedor, 1, 0);
            this.tabla.Controls.Add(this.lblFechaTitulo, 2, 0);
            this.tabla.Controls.Add(this.lblFecha, 3, 0);
            this.tabla.Controls.Add(this.lblCondicionTitulo, 0, 1);
            this.tabla.Controls.Add(this.lblCondicion, 1, 1);
            this.tabla.Controls.Add(this.lblEntrega, 2, 1);
            this.tabla.Controls.Add(this.dtpEntrega, 3, 1);
            this.tabla.Controls.Add(this.lblObservaciones, 0, 2);
            this.tabla.Controls.Add(this.txtObservaciones, 1, 2);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 18);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 3;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tabla.Size = new System.Drawing.Size(916, 114);
            this.tabla.TabIndex = 0;
            //
            // lblProveedor
            //
            this.lblProveedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProveedor.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.TabIndex = 10;
            this.lblProveedor.Text = "Proveedor";
            this.lblProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cajaProveedor
            //
            this.cajaProveedor.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.cajaProveedor.Controls.Add(this.cboProveedor);
            this.cajaProveedor.Controls.Add(this.btnBuscarProveedor);
            this.cajaProveedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cajaProveedor.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
            this.cajaProveedor.Name = "cajaProveedor";
            this.cajaProveedor.Padding = new System.Windows.Forms.Padding(0, 4, 0, 1);
            this.cajaProveedor.TabIndex = 0;
            //
            // btnBuscarProveedor
            //
            this.btnBuscarProveedor.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBuscarProveedor.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBuscarProveedor.Icono = "\uE721";
            this.btnBuscarProveedor.Name = "btnBuscarProveedor";
            this.btnBuscarProveedor.Size = new System.Drawing.Size(96, 31);
            this.btnBuscarProveedor.TabIndex = 1;
            this.btnBuscarProveedor.Text = "Buscar";
            //
            // cboProveedor
            //
            this.cboProveedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProveedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProveedor.Margin = new System.Windows.Forms.Padding(0);
            this.cboProveedor.Name = "cboProveedor";
            this.cboProveedor.TabIndex = 0;
            //
            // lblFechaTitulo
            //
            this.lblFechaTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFechaTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFechaTitulo.Name = "lblFechaTitulo";
            this.lblFechaTitulo.TabIndex = 11;
            this.lblFechaTitulo.Text = "Fecha de emisión";
            this.lblFechaTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFecha
            //
            this.lblFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.TabIndex = 12;
            this.lblFecha.Text = "01/01/2026";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCondicionTitulo
            //
            this.lblCondicionTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCondicionTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCondicionTitulo.Name = "lblCondicionTitulo";
            this.lblCondicionTitulo.TabIndex = 13;
            this.lblCondicionTitulo.Text = "Cond. de pago";
            this.lblCondicionTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCondicion
            //
            this.lblCondicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCondicion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblCondicion.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblCondicion.Name = "lblCondicion";
            this.lblCondicion.TabIndex = 14;
            this.lblCondicion.Text = "—";
            this.lblCondicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblEntrega
            //
            this.lblEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntrega.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEntrega.Name = "lblEntrega";
            this.lblEntrega.TabIndex = 15;
            this.lblEntrega.Text = "Entrega esperada";
            this.lblEntrega.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpEntrega
            //
            this.dtpEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEntrega.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntrega.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this.dtpEntrega.Name = "dtpEntrega";
            this.dtpEntrega.TabIndex = 1;
            //
            // lblObservaciones
            //
            this.lblObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblObservaciones.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.TabIndex = 16;
            this.lblObservaciones.Text = "Observaciones";
            this.lblObservaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtObservaciones
            //
            this.tabla.SetColumnSpan(this.txtObservaciones, 3);
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtObservaciones.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
            this.txtObservaciones.Marcador = "Observaciones para el proveedor (opcional)";
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.TabIndex = 2;
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 166);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(952, 12);
            this.separador.TabIndex = 1;
            //
            // prod
            //
            this.prod.Controls.Add(this.grilla);
            this.prod.Controls.Add(this.barra);
            this.prod.Controls.Add(this.lblTituloProductos);
            this.prod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prod.Location = new System.Drawing.Point(24, 178);
            this.prod.Name = "prod";
            this.prod.Size = new System.Drawing.Size(952, 326);
            this.prod.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colCodProv,
            this.colStock,
            this.colPlazo,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grilla.Location = new System.Drawing.Point(18, 96);
            this.grilla.Name = "grilla";
            this.grilla.Size = new System.Drawing.Size(916, 212);
            this.grilla.TabIndex = 0;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 28F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCodProv
            //
            this.colCodProv.FillWeight = 14F;
            this.colCodProv.HeaderText = "Cód. proveedor";
            this.colCodProv.Name = "colCodProv";
            this.colCodProv.ReadOnly = true;
            this.colCodProv.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colStock
            //
            this.colStock.FillWeight = 13F;
            this.colStock.HeaderText = "Stock / Mín.";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            this.colStock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPlazo
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPlazo.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPlazo.FillWeight = 8F;
            this.colPlazo.HeaderText = "Plazo";
            this.colPlazo.Name = "colPlazo";
            this.colPlazo.ReadOnly = true;
            this.colPlazo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCantidad
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.colCantidad.DefaultCellStyle = dataGridViewCellStyle2;
            this.colCantidad.FillWeight = 11F;
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPrecio
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle3;
            this.colPrecio.FillWeight = 13F;
            this.colPrecio.HeaderText = "Precio lista";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            this.colPrecio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSubtotal
            //
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyle4;
            this.colSubtotal.FillWeight = 14F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barra.Controls.Add(this.btnSugerir);
            this.barra.Controls.Add(this.btnLimpiar);
            this.barra.Controls.Add(this.lblAyuda);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(18, 52);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(916, 44);
            this.barra.TabIndex = 1;
            this.barra.WrapContents = false;
            //
            // btnSugerir
            //
            this.btnSugerir.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnSugerir.Icono = "";
            this.btnSugerir.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSugerir.Name = "btnSugerir";
            this.btnSugerir.Size = new System.Drawing.Size(171, 36);
            this.btnSugerir.TabIndex = 0;
            this.btnSugerir.Text = "Sugerir reposición";
            //
            // btnLimpiar
            //
            this.btnLimpiar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(153, 36);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar cantidades";
            //
            // lblAyuda
            //
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.TabIndex = 2;
            this.lblAyuda.Text = "Solo se incluyen los productos con cantidad mayor a cero.";
            //
            // lblTituloProductos
            //
            this.lblTituloProductos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProductos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloProductos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloProductos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloProductos.Name = "lblTituloProductos";
            this.lblTituloProductos.Size = new System.Drawing.Size(916, 34);
            this.lblTituloProductos.TabIndex = 2;
            this.lblTituloProductos.Text = "Productos del proveedor";
            //
            // pie
            //
            this.pie.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.pie.Controls.Add(this.aviso);
            this.pie.Controls.Add(this.lblTotal);
            this.pie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pie.Location = new System.Drawing.Point(24, 504);
            this.pie.Name = "pie";
            this.pie.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pie.Size = new System.Drawing.Size(952, 64);
            this.pie.TabIndex = 3;
            //
            // aviso
            //
            this.aviso.BackColor = System.Drawing.Color.FromArgb(236, 240, 246);
            this.aviso.Controls.Add(this.lblAviso);
            this.aviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.aviso.Location = new System.Drawing.Point(0, 12);
            this.aviso.Name = "aviso";
            this.aviso.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.aviso.Size = new System.Drawing.Size(612, 52);
            this.aviso.TabIndex = 0;
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAviso.Location = new System.Drawing.Point(12, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(588, 52);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.Text = "Cargá cantidades para armar la orden.";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotal
            //
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotal.Location = new System.Drawing.Point(612, 12);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(340, 52);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "Total: $ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnConfirmar
            //
            this.btnConfirmar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnConfirmar.Icono = "";
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(162, 36);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Confirmar orden";
            //
            // btnBorrador
            //
            this.btnBorrador.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBorrador.Icono = "";
            this.btnBorrador.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnBorrador.Name = "btnBorrador";
            this.btnBorrador.Size = new System.Drawing.Size(169, 36);
            this.btnBorrador.TabIndex = 1;
            this.btnBorrador.Text = "Guardar borrador";
            //
            // btnCancelar
            //
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(91, 36);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            //
            // PantallaNuevaOrdenCompra
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Name = "PantallaNuevaOrdenCompra";
            this.Subtitulo = "Seleccioná el proveedor y cargá las cantidades a pedir";
            this.Text = "Nueva orden de compra";
            this.Titulo = "Nueva orden de compra";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.cab.ResumeLayout(false);
            this.cab.PerformLayout();
            this.cajaProveedor.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.prod.ResumeLayout(false);
            this.prod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.pie.ResumeLayout(false);
            this.pie.PerformLayout();
            this.aviso.ResumeLayout(false);
            this.aviso.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta cab;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Panel cajaProveedor;
        private System.Windows.Forms.ComboBox cboProveedor;
        private ERPyME.Presentacion.Controles.BotonModerno btnBuscarProveedor;
        private System.Windows.Forms.Label lblFechaTitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblCondicionTitulo;
        private System.Windows.Forms.Label lblCondicion;
        private System.Windows.Forms.Label lblEntrega;
        private System.Windows.Forms.DateTimePicker dtpEntrega;
        private System.Windows.Forms.Label lblObservaciones;
        private ERPyME.Presentacion.Controles.CampoTexto txtObservaciones;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta prod;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodProv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlazo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.FlowLayoutPanel barra;
        private ERPyME.Presentacion.Controles.BotonModerno btnSugerir;
        private ERPyME.Presentacion.Controles.BotonModerno btnLimpiar;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblTituloProductos;
        private System.Windows.Forms.Panel pie;
        private System.Windows.Forms.Panel aviso;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Label lblTotal;
        private ERPyME.Presentacion.Controles.BotonModerno btnConfirmar;
        private ERPyME.Presentacion.Controles.BotonModerno btnBorrador;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
