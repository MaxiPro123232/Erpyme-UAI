namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaRecepcion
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
            this.cab = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblOrden = new System.Windows.Forms.Label();
            this.cboOrden = new System.Windows.Forms.ComboBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblRemito = new System.Windows.Forms.Label();
            this.txtRemito = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblComprobante = new System.Windows.Forms.Label();
            this.comprobante = new System.Windows.Forms.Panel();
            this.txtComprobante = new ERPyME.Presentacion.Controles.CampoTexto();
            this.sepComprobante = new System.Windows.Forms.Panel();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblTituloCab = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.merc = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnterior = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendiente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecibe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLinea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sepObservaciones = new System.Windows.Forms.Panel();
            this.txtObservaciones = new ERPyME.Presentacion.Controles.CampoTexto();
            this.barra = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTodo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCero = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblTituloMerc = new System.Windows.Forms.Label();
            this.pie = new System.Windows.Forms.Panel();
            this.aviso = new System.Windows.Forms.Panel();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnConfirmar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.cab.SuspendLayout();
            this.tabla.SuspendLayout();
            this.comprobante.SuspendLayout();
            this.merc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.barra.SuspendLayout();
            this.pie.SuspendLayout();
            this.aviso.SuspendLayout();
            this.SuspendLayout();
            //
            // cab
            //
            this.cab.Controls.Add(this.tabla);
            this.cab.Controls.Add(this.lblTituloCab);
            this.cab.Dock = System.Windows.Forms.DockStyle.Top;
            this.cab.Location = new System.Drawing.Point(24, 18);
            this.cab.Name = "cab";
            this.cab.Size = new System.Drawing.Size(1032, 176);
            this.cab.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tabla.Controls.Add(this.lblOrden, 0, 0);
            this.tabla.Controls.Add(this.cboOrden, 1, 0);
            this.tabla.Controls.Add(this.lblFecha, 2, 0);
            this.tabla.Controls.Add(this.dtpFecha, 3, 0);
            this.tabla.Controls.Add(this.lblRemito, 0, 1);
            this.tabla.Controls.Add(this.txtRemito, 1, 1);
            this.tabla.Controls.Add(this.lblComprobante, 2, 1);
            this.tabla.Controls.Add(this.comprobante, 3, 1);
            this.tabla.Controls.Add(this.lblInfo, 0, 2);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 3;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabla.Size = new System.Drawing.Size(996, 106);
            this.tabla.TabIndex = 0;
            //
            // lblOrden
            //
            this.lblOrden.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrden.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblOrden.Name = "lblOrden";
            this.lblOrden.TabIndex = 10;
            this.lblOrden.Text = "Orden de compra";
            this.lblOrden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboOrden
            //
            this.cboOrden.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboOrden.FormattingEnabled = true;
            this.cboOrden.Margin = new System.Windows.Forms.Padding(0, 7, 12, 0);
            this.cboOrden.Name = "cboOrden";
            this.cboOrden.TabIndex = 0;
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
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(0, 7, 12, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.TabIndex = 1;
            //
            // lblRemito
            //
            this.lblRemito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemito.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRemito.Name = "lblRemito";
            this.lblRemito.TabIndex = 12;
            this.lblRemito.Text = "N° de remito";
            this.lblRemito.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtRemito
            //
            this.txtRemito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemito.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.txtRemito.Marcador = "0001-00004521";
            this.txtRemito.Name = "txtRemito";
            this.txtRemito.TabIndex = 2;
            //
            // lblComprobante
            //
            this.lblComprobante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComprobante.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblComprobante.Name = "lblComprobante";
            this.lblComprobante.TabIndex = 13;
            this.lblComprobante.Text = "Comprobante";
            this.lblComprobante.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // comprobante
            //
            this.comprobante.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.comprobante.Controls.Add(this.txtComprobante);
            this.comprobante.Controls.Add(this.sepComprobante);
            this.comprobante.Controls.Add(this.cboTipo);
            this.comprobante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comprobante.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.comprobante.Name = "comprobante";
            this.comprobante.Size = new System.Drawing.Size(363, 36);
            this.comprobante.TabIndex = 3;
            //
            // txtComprobante
            //
            this.txtComprobante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtComprobante.Location = new System.Drawing.Point(128, 0);
            this.txtComprobante.Marcador = "0003-00012876";
            this.txtComprobante.Name = "txtComprobante";
            this.txtComprobante.Size = new System.Drawing.Size(235, 36);
            this.txtComprobante.TabIndex = 1;
            //
            // sepComprobante
            //
            this.sepComprobante.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepComprobante.Dock = System.Windows.Forms.DockStyle.Left;
            this.sepComprobante.Location = new System.Drawing.Point(120, 0);
            this.sepComprobante.Name = "sepComprobante";
            this.sepComprobante.Size = new System.Drawing.Size(8, 36);
            this.sepComprobante.TabIndex = 2;
            //
            // cboTipo
            //
            this.cboTipo.Dock = System.Windows.Forms.DockStyle.Left;
            this.cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTipo.Items.AddRange(new object[] {
            "Factura A",
            "Factura B",
            "Factura C",
            "Sin comprobante"});
            this.cboTipo.Location = new System.Drawing.Point(0, 0);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(120, 25);
            this.cboTipo.TabIndex = 0;
            //
            // lblInfo
            //
            this.lblInfo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.SetColumnSpan(this.lblInfo, 4);
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 14;
            this.lblInfo.Text = "Proveedor, fecha de emisión, entrega esperada y total de la orden seleccionada.";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloCab
            //
            this.lblTituloCab.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloCab.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCab.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloCab.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloCab.Location = new System.Drawing.Point(18, 18);
            this.lblTituloCab.Name = "lblTituloCab";
            this.lblTituloCab.Size = new System.Drawing.Size(996, 34);
            this.lblTituloCab.TabIndex = 1;
            this.lblTituloCab.Text = "Datos de la recepción";
            //
            // separador
            //
            this.separador.BackColor = System.Drawing.Color.Transparent;
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 194);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(1032, 12);
            this.separador.TabIndex = 1;
            //
            // merc
            //
            this.merc.Controls.Add(this.grilla);
            this.merc.Controls.Add(this.sepObservaciones);
            this.merc.Controls.Add(this.txtObservaciones);
            this.merc.Controls.Add(this.barra);
            this.merc.Controls.Add(this.lblTituloMerc);
            this.merc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.merc.Location = new System.Drawing.Point(24, 206);
            this.merc.Name = "merc";
            this.merc.Size = new System.Drawing.Size(1032, 424);
            this.merc.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colPedido,
            this.colAnterior,
            this.colPendiente,
            this.colRecibe,
            this.colPrecio,
            this.colSubtotal,
            this.colLinea});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grilla.Location = new System.Drawing.Point(18, 96);
            this.grilla.Name = "grilla";
            this.grilla.Size = new System.Drawing.Size(996, 264);
            this.grilla.TabIndex = 0;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 26F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPedido
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPedido.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPedido.FillWeight = 9F;
            this.colPedido.HeaderText = "Pedido";
            this.colPedido.Name = "colPedido";
            this.colPedido.ReadOnly = true;
            this.colPedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colAnterior
            //
            this.colAnterior.DefaultCellStyle = dataGridViewCellStyle1;
            this.colAnterior.FillWeight = 11F;
            this.colAnterior.HeaderText = "Recibido antes";
            this.colAnterior.Name = "colAnterior";
            this.colAnterior.ReadOnly = true;
            this.colAnterior.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPendiente
            //
            this.colPendiente.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPendiente.FillWeight = 10F;
            this.colPendiente.HeaderText = "Pendiente";
            this.colPendiente.Name = "colPendiente";
            this.colPendiente.ReadOnly = true;
            this.colPendiente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colRecibe
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.colRecibe.DefaultCellStyle = dataGridViewCellStyle2;
            this.colRecibe.FillWeight = 11F;
            this.colRecibe.HeaderText = "Recibe ahora";
            this.colRecibe.Name = "colRecibe";
            this.colRecibe.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPrecio
            //
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrecio.FillWeight = 12F;
            this.colPrecio.HeaderText = "Precio unit.";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            this.colPrecio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSubtotal
            //
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSubtotal.FillWeight = 13F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colLinea
            //
            this.colLinea.FillWeight = 12F;
            this.colLinea.HeaderText = "Línea";
            this.colLinea.Name = "colLinea";
            this.colLinea.ReadOnly = true;
            this.colLinea.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // sepObservaciones
            //
            this.sepObservaciones.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepObservaciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sepObservaciones.Location = new System.Drawing.Point(18, 360);
            this.sepObservaciones.Name = "sepObservaciones";
            this.sepObservaciones.Size = new System.Drawing.Size(996, 10);
            this.sepObservaciones.TabIndex = 1;
            //
            // txtObservaciones
            //
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtObservaciones.Location = new System.Drawing.Point(18, 370);
            this.txtObservaciones.Marcador = "Observaciones: faltantes, roturas, diferencias...";
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(996, 36);
            this.txtObservaciones.TabIndex = 2;
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barra.Controls.Add(this.btnTodo);
            this.barra.Controls.Add(this.btnCero);
            this.barra.Controls.Add(this.lblAyuda);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(18, 52);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(996, 44);
            this.barra.TabIndex = 3;
            this.barra.WrapContents = false;
            //
            // btnTodo
            //
            this.btnTodo.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnTodo.Icono = "";
            this.btnTodo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTodo.Name = "btnTodo";
            this.btnTodo.Size = new System.Drawing.Size(215, 36);
            this.btnTodo.TabIndex = 0;
            this.btnTodo.Text = "Recibir todo lo pendiente";
            //
            // btnCero
            //
            this.btnCero.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnCero.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCero.Name = "btnCero";
            this.btnCero.Size = new System.Drawing.Size(125, 36);
            this.btnCero.TabIndex = 1;
            this.btnCero.Text = "Poner en cero";
            //
            // lblAyuda
            //
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.TabIndex = 2;
            this.lblAyuda.Text = "Cargá en \"Recibe ahora\" lo que llegó en este remito.";
            //
            // lblTituloMerc
            //
            this.lblTituloMerc.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloMerc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloMerc.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloMerc.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloMerc.Location = new System.Drawing.Point(18, 18);
            this.lblTituloMerc.Name = "lblTituloMerc";
            this.lblTituloMerc.Size = new System.Drawing.Size(996, 34);
            this.lblTituloMerc.TabIndex = 4;
            this.lblTituloMerc.Text = "Mercadería recibida";
            //
            // pie
            //
            this.pie.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.pie.Controls.Add(this.aviso);
            this.pie.Controls.Add(this.lblTotal);
            this.pie.Controls.Add(this.btnConfirmar);
            this.pie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pie.Location = new System.Drawing.Point(24, 630);
            this.pie.Name = "pie";
            this.pie.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pie.Size = new System.Drawing.Size(1032, 66);
            this.pie.TabIndex = 3;
            //
            // aviso
            //
            this.aviso.BackColor = System.Drawing.Color.FromArgb(236, 240, 246);
            this.aviso.Controls.Add(this.lblAviso);
            this.aviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.aviso.Location = new System.Drawing.Point(0, 14);
            this.aviso.Name = "aviso";
            this.aviso.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.aviso.Size = new System.Drawing.Size(412, 52);
            this.aviso.TabIndex = 0;
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAviso.Location = new System.Drawing.Point(12, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(388, 52);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.Text = "Seleccioná una orden enviada para registrar su recepción.";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotal
            //
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotal.Location = new System.Drawing.Point(412, 14);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblTotal.Size = new System.Drawing.Size(400, 52);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "Total recibido: $ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnConfirmar
            //
            this.btnConfirmar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnConfirmar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnConfirmar.Icono = "";
            this.btnConfirmar.Location = new System.Drawing.Point(812, 14);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(220, 52);
            this.btnConfirmar.TabIndex = 2;
            this.btnConfirmar.Text = "Confirmar recepción";
            //
            // PantallaRecepcion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.merc);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.cab);
            this.Controls.Add(this.pie);
            this.Name = "PantallaRecepcion";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.cab.ResumeLayout(false);
            this.cab.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.comprobante.ResumeLayout(false);
            this.comprobante.PerformLayout();
            this.merc.ResumeLayout(false);
            this.merc.PerformLayout();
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
        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.ComboBox cboOrden;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblRemito;
        private ERPyME.Presentacion.Controles.CampoTexto txtRemito;
        private System.Windows.Forms.Label lblComprobante;
        private System.Windows.Forms.Panel comprobante;
        private ERPyME.Presentacion.Controles.CampoTexto txtComprobante;
        private System.Windows.Forms.Panel sepComprobante;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTituloCab;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta merc;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnterior;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendiente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecibe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLinea;
        private System.Windows.Forms.Panel sepObservaciones;
        private ERPyME.Presentacion.Controles.CampoTexto txtObservaciones;
        private System.Windows.Forms.FlowLayoutPanel barra;
        private ERPyME.Presentacion.Controles.BotonModerno btnTodo;
        private ERPyME.Presentacion.Controles.BotonModerno btnCero;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblTituloMerc;
        private System.Windows.Forms.Panel pie;
        private System.Windows.Forms.Panel aviso;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Label lblTotal;
        private ERPyME.Presentacion.Controles.BotonModerno btnConfirmar;
    }
}
