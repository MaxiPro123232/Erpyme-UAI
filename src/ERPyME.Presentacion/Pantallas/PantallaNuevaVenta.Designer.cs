namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaNuevaVenta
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
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.cajaCliente = new System.Windows.Forms.Panel();
            this.btnBuscarCliente = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblForma = new System.Windows.Forms.Label();
            this.cboForma = new System.Windows.Forms.ComboBox();
            this.lblEntrega = new System.Windows.Forms.Label();
            this.txtEntrega = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblComprobanteTitulo = new System.Windows.Forms.Label();
            this.lblComprobante = new System.Windows.Forms.Label();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.productos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pie = new System.Windows.Forms.Panel();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblImpuestos = new System.Windows.Forms.Label();
            this.barra = new System.Windows.Forms.FlowLayoutPanel();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.btnBuscarProducto = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnAgregar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnQuitar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblTituloProductos = new System.Windows.Forms.Label();
            this.btnConfirmar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.cajaCliente.SuspendLayout();
            this.productos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.pie.SuspendLayout();
            this.barra.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.productos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(960, 616);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnConfirmar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 696);
            this.Botonera.Size = new System.Drawing.Size(960, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(912, 184);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tabla.Controls.Add(this.lblCliente, 0, 0);
            this.tabla.Controls.Add(this.cajaCliente, 1, 0);
            this.tabla.Controls.Add(this.lblFecha, 2, 0);
            this.tabla.Controls.Add(this.dtpFecha, 3, 0);
            this.tabla.Controls.Add(this.lblForma, 0, 1);
            this.tabla.Controls.Add(this.cboForma, 1, 1);
            this.tabla.Controls.Add(this.lblEntrega, 2, 1);
            this.tabla.Controls.Add(this.txtEntrega, 3, 1);
            this.tabla.Controls.Add(this.lblComprobanteTitulo, 0, 2);
            this.tabla.Controls.Add(this.lblComprobante, 1, 2);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 3;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tabla.Size = new System.Drawing.Size(876, 114);
            this.tabla.TabIndex = 0;
            //
            // lblCliente
            //
            this.lblCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.TabIndex = 10;
            this.lblCliente.Text = "Cliente";
            this.lblCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cajaCliente
            //
            this.cajaCliente.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.cajaCliente.Controls.Add(this.cboCliente);
            this.cajaCliente.Controls.Add(this.btnBuscarCliente);
            this.cajaCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cajaCliente.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cajaCliente.Name = "cajaCliente";
            this.cajaCliente.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.cajaCliente.Size = new System.Drawing.Size(366, 40);
            this.cajaCliente.TabIndex = 0;
            //
            // btnBuscarCliente
            //
            this.btnBuscarCliente.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBuscarCliente.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBuscarCliente.Icono = "\uE721";
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(96, 35);
            this.btnBuscarCliente.TabIndex = 1;
            this.btnBuscarCliente.Text = "Buscar";
            //
            // cboCliente
            //
            this.cboCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCliente.Margin = new System.Windows.Forms.Padding(0);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.TabIndex = 0;
            //
            // lblFecha
            //
            this.lblFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.TabIndex = 11;
            this.lblFecha.Text = "Fecha";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpFecha
            //
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Left;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(150, 25);
            this.dtpFecha.TabIndex = 1;
            //
            // lblForma
            //
            this.lblForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblForma.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblForma.Name = "lblForma";
            this.lblForma.TabIndex = 12;
            this.lblForma.Text = "Forma de pago";
            this.lblForma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboForma
            //
            this.cboForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboForma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboForma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboForma.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboForma.Name = "cboForma";
            this.cboForma.TabIndex = 2;
            //
            // lblEntrega
            //
            this.lblEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntrega.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEntrega.Name = "lblEntrega";
            this.lblEntrega.TabIndex = 13;
            this.lblEntrega.Text = "Entrega";
            this.lblEntrega.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEntrega
            //
            this.txtEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEntrega.Margin = new System.Windows.Forms.Padding(0, 4, 12, 4);
            this.txtEntrega.Marcador = "0,00";
            this.txtEntrega.Name = "txtEntrega";
            this.txtEntrega.TabIndex = 3;
            //
            // lblComprobanteTitulo
            //
            this.lblComprobanteTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComprobanteTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblComprobanteTitulo.Name = "lblComprobanteTitulo";
            this.lblComprobanteTitulo.TabIndex = 14;
            this.lblComprobanteTitulo.Text = "Comprobante";
            this.lblComprobanteTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblComprobante
            //
            this.tabla.SetColumnSpan(this.lblComprobante, 3);
            this.lblComprobante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComprobante.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblComprobante.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblComprobante.Name = "lblComprobante";
            this.lblComprobante.TabIndex = 15;
            this.lblComprobante.Text = "Factura B · Consumidor Final";
            this.lblComprobante.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloDatos
            //
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDatos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(876, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos de la venta";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 166);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(912, 12);
            this.separador.TabIndex = 1;
            //
            // productos
            //
            this.productos.Controls.Add(this.grilla);
            this.productos.Controls.Add(this.pie);
            this.productos.Controls.Add(this.barra);
            this.productos.Controls.Add(this.lblTituloProductos);
            this.productos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productos.Location = new System.Drawing.Point(24, 178);
            this.productos.Name = "productos";
            this.productos.Size = new System.Drawing.Size(912, 390);
            this.productos.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colStock,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grilla.Location = new System.Drawing.Point(18, 98);
            this.grilla.Name = "grilla";
            this.grilla.Size = new System.Drawing.Size(876, 226);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 10F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 34F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colStock
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colStock.DefaultCellStyle = dataGridViewCellStyle1;
            this.colStock.FillWeight = 10F;
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            this.colStock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCantidad
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.colCantidad.DefaultCellStyle = dataGridViewCellStyle2;
            this.colCantidad.FillWeight = 12F;
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPrecio
            //
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle2;
            this.colPrecio.FillWeight = 16F;
            this.colPrecio.HeaderText = "Precio unit.";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSubtotal
            //
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSubtotal.FillWeight = 18F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // pie
            //
            this.pie.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.pie.Controls.Add(this.lblAviso);
            this.pie.Controls.Add(this.lblImpuestos);
            this.pie.Controls.Add(this.lblTotal);
            this.pie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pie.Location = new System.Drawing.Point(18, 324);
            this.pie.Name = "pie";
            this.pie.Size = new System.Drawing.Size(876, 48);
            this.pie.TabIndex = 1;
            //
            // lblAviso
            //
            this.lblAviso.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblAviso.Location = new System.Drawing.Point(0, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(556, 48);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblImpuestos
            //
            this.lblImpuestos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblImpuestos.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblImpuestos.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblImpuestos.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblImpuestos.Name = "lblImpuestos";
            this.lblImpuestos.Size = new System.Drawing.Size(340, 48);
            this.lblImpuestos.TabIndex = 2;
            this.lblImpuestos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTotal
            //
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotal.Location = new System.Drawing.Point(556, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(280, 48);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "Total: $ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barra.Controls.Add(this.cboProducto);
            this.barra.Controls.Add(this.btnBuscarProducto);
            this.barra.Controls.Add(this.btnAgregar);
            this.barra.Controls.Add(this.btnQuitar);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(18, 52);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(876, 46);
            this.barra.TabIndex = 2;
            this.barra.WrapContents = false;
            //
            // cboProducto
            //
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProducto.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(420, 25);
            this.cboProducto.TabIndex = 0;
            //
            // btnBuscarProducto
            //
            this.btnBuscarProducto.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBuscarProducto.Icono = "\uE721";
            this.btnBuscarProducto.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(100, 36);
            this.btnBuscarProducto.TabIndex = 3;
            this.btnBuscarProducto.Text = "Buscar";
            //
            // btnAgregar
            //
            this.btnAgregar.Icono = "";
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(111, 36);
            this.btnAgregar.TabIndex = 1;
            this.btnAgregar.Text = "Agregar";
            //
            // btnQuitar
            //
            this.btnQuitar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnQuitar.Icono = "";
            this.btnQuitar.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(100, 36);
            this.btnQuitar.TabIndex = 2;
            this.btnQuitar.Text = "Quitar";
            //
            // lblTituloProductos
            //
            this.lblTituloProductos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProductos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloProductos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloProductos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloProductos.Name = "lblTituloProductos";
            this.lblTituloProductos.Size = new System.Drawing.Size(876, 34);
            this.lblTituloProductos.TabIndex = 3;
            this.lblTituloProductos.Text = "Productos";
            //
            // btnConfirmar
            //
            this.btnConfirmar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnConfirmar.Icono = "";
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(160, 36);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Confirmar venta";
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
            // PantallaNuevaVenta
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(960, 760);
            this.Name = "PantallaNuevaVenta";
            this.Subtitulo = "Seleccioná el cliente, cargá los productos y confirmá la forma de pago";
            this.Text = "Nueva venta";
            this.Titulo = "Nueva venta";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.cajaCliente.ResumeLayout(false);
            this.productos.ResumeLayout(false);
            this.productos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.pie.ResumeLayout(false);
            this.pie.PerformLayout();
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Panel cajaCliente;
        private ERPyME.Presentacion.Controles.BotonModerno btnBuscarCliente;
        private System.Windows.Forms.Label lblComprobanteTitulo;
        private System.Windows.Forms.Label lblComprobante;
        private ERPyME.Presentacion.Controles.BotonModerno btnBuscarProducto;
        private System.Windows.Forms.Label lblImpuestos;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblForma;
        private System.Windows.Forms.ComboBox cboForma;
        private System.Windows.Forms.Label lblEntrega;
        private ERPyME.Presentacion.Controles.CampoTexto txtEntrega;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta productos;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Panel pie;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.FlowLayoutPanel barra;
        private System.Windows.Forms.ComboBox cboProducto;
        private ERPyME.Presentacion.Controles.BotonModerno btnAgregar;
        private ERPyME.Presentacion.Controles.BotonModerno btnQuitar;
        private System.Windows.Forms.Label lblTituloProductos;
        private ERPyME.Presentacion.Controles.BotonModerno btnConfirmar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
