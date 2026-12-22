namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaProveedor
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
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblCuit = new System.Windows.Forms.Label();
            this.txtCuit = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblIva = new System.Windows.Forms.Label();
            this.cboIva = new System.Windows.Forms.ComboBox();
            this.lblPago = new System.Windows.Forms.Label();
            this.cboPago = new System.Windows.Forms.ComboBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblCuitError = new System.Windows.Forms.Label();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.productos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCodProv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCosto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlazo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActualizado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.barra = new System.Windows.Forms.FlowLayoutPanel();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.btnBuscarProducto = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnAgregar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnQuitar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblTituloProductos = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.productos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.barra.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.productos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(900, 716);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnGuardar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 796);
            this.Botonera.Size = new System.Drawing.Size(900, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(852, 322);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.Controls.Add(this.lblCodigo, 0, 0);
            this.tabla.Controls.Add(this.txtCodigo, 1, 0);
            this.tabla.Controls.Add(this.lblCuit, 2, 0);
            this.tabla.Controls.Add(this.txtCuit, 3, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblIva, 0, 2);
            this.tabla.Controls.Add(this.cboIva, 1, 2);
            this.tabla.Controls.Add(this.lblPago, 2, 2);
            this.tabla.Controls.Add(this.cboPago, 3, 2);
            this.tabla.Controls.Add(this.lblTelefono, 0, 3);
            this.tabla.Controls.Add(this.txtTelefono, 1, 3);
            this.tabla.Controls.Add(this.lblEmail, 2, 3);
            this.tabla.Controls.Add(this.txtEmail, 3, 3);
            this.tabla.Controls.Add(this.lblDireccion, 0, 4);
            this.tabla.Controls.Add(this.txtDireccion, 1, 4);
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
            this.tabla.Size = new System.Drawing.Size(816, 222);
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
            this.lblCuit.Text = "CUIT";
            this.lblCuit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCuit
            //
            this.txtCuit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCuit.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtCuit.Marcador = "30-12345678-9";
            this.txtCuit.Name = "txtCuit";
            this.txtCuit.TabIndex = 1;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 12;
            this.lblNombre.Text = "Razón social";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNombre
            //
            this.tabla.SetColumnSpan(this.txtNombre, 3);
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtNombre.Marcador = "Razón social";
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 2;
            //
            // lblIva
            //
            this.lblIva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIva.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblIva.Name = "lblIva";
            this.lblIva.TabIndex = 13;
            this.lblIva.Text = "Condición IVA";
            this.lblIva.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboIva
            //
            this.cboIva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboIva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboIva.Items.AddRange(new object[] {
            "Responsable Inscripto",
            "Monotributo",
            "Exento",
            "Consumidor Final"});
            this.cboIva.Margin = new System.Windows.Forms.Padding(0, 7, 12, 0);
            this.cboIva.Name = "cboIva";
            this.cboIva.TabIndex = 3;
            //
            // lblPago
            //
            this.lblPago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPago.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPago.Name = "lblPago";
            this.lblPago.TabIndex = 14;
            this.lblPago.Text = "Condición de pago";
            this.lblPago.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboPago
            //
            this.cboPago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboPago.Items.AddRange(new object[] {
            "Contado",
            "30 días",
            "60 días",
            "90 días"});
            this.cboPago.Margin = new System.Windows.Forms.Padding(0, 7, 12, 0);
            this.cboPago.Name = "cboPago";
            this.cboPago.TabIndex = 4;
            //
            // lblTelefono
            //
            this.lblTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.TabIndex = 15;
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTelefono
            //
            this.txtTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.TabIndex = 5;
            //
            // lblEmail
            //
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtEmail.Marcador = "correo@proveedor.com";
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 6;
            //
            // lblDireccion
            //
            this.lblDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.TabIndex = 17;
            this.lblDireccion.Text = "Dirección";
            this.lblDireccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtDireccion
            //
            this.tabla.SetColumnSpan(this.txtDireccion, 3);
            this.txtDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.TabIndex = 7;
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.TabIndex = 8;
            this.chkActivo.Text = "Proveedor activo";
            this.chkActivo.UseVisualStyleBackColor = false;
            //
            // lblCuitError
            //
            this.lblCuitError.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblCuitError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCuitError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCuitError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCuitError.Name = "lblCuitError";
            this.lblCuitError.TabIndex = 18;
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
            this.lblTituloDatos.Size = new System.Drawing.Size(816, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos del proveedor";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 308);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(852, 12);
            this.separador.TabIndex = 1;
            //
            // productos
            //
            this.productos.Controls.Add(this.grilla);
            this.productos.Controls.Add(this.lblAyuda);
            this.productos.Controls.Add(this.barra);
            this.productos.Controls.Add(this.lblTituloProductos);
            this.productos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productos.Location = new System.Drawing.Point(24, 320);
            this.productos.Name = "productos";
            this.productos.Size = new System.Drawing.Size(852, 248);
            this.productos.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colCodProv,
            this.colCosto,
            this.colPlazo,
            this.colActualizado});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grilla.Location = new System.Drawing.Point(18, 98);
            this.grilla.Name = "grilla";
            this.grilla.Size = new System.Drawing.Size(816, 132);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 12F;
            this.colCodigo.HeaderText = "Cód. interno";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.colCodProv.DefaultCellStyle = dataGridViewCellStyle1;
            this.colCodProv.FillWeight = 16F;
            this.colCodProv.HeaderText = "Cód. proveedor";
            this.colCodProv.Name = "colCodProv";
            this.colCodProv.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCosto
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.colCosto.DefaultCellStyle = dataGridViewCellStyle2;
            this.colCosto.FillWeight = 15F;
            this.colCosto.HeaderText = "Precio costo";
            this.colCosto.Name = "colCosto";
            this.colCosto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPlazo
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPlazo.DefaultCellStyle = dataGridViewCellStyle3;
            this.colPlazo.FillWeight = 13F;
            this.colPlazo.HeaderText = "Plazo (días)";
            this.colPlazo.Name = "colPlazo";
            this.colPlazo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colActualizado
            //
            this.colActualizado.FillWeight = 13F;
            this.colActualizado.HeaderText = "Actualizado";
            this.colActualizado.Name = "colActualizado";
            this.colActualizado.ReadOnly = true;
            this.colActualizado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.barra.Size = new System.Drawing.Size(816, 46);
            this.barra.TabIndex = 1;
            this.barra.WrapContents = false;
            //
            // cboProducto
            //
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProducto.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(320, 25);
            this.cboProducto.TabIndex = 0;
            //
            // btnBuscarProducto
            //
            this.btnBuscarProducto.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBuscarProducto.Icono = "\uE721";
            this.btnBuscarProducto.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(96, 36);
            this.btnBuscarProducto.TabIndex = 1;
            this.btnBuscarProducto.Text = "Buscar";
            //
            // btnAgregar
            //
            this.btnAgregar.Icono = "";
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(166, 36);
            this.btnAgregar.TabIndex = 2;
            this.btnAgregar.Text = "Asociar producto";
            //
            // btnQuitar
            //
            this.btnQuitar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnQuitar.Icono = "";
            this.btnQuitar.Margin = new System.Windows.Forms.Padding(16, 2, 0, 0);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(100, 36);
            this.btnQuitar.TabIndex = 3;
            this.btnQuitar.Text = "Quitar";
            //
            // lblAyuda
            //
            this.lblAyuda.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(816, 28);
            this.lblAyuda.TabIndex = 3;
            this.lblAyuda.Text = "Cód. proveedor, precio de costo y plazo se editan en la grilla.";
            this.lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloProductos
            //
            this.lblTituloProductos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProductos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloProductos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloProductos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloProductos.Name = "lblTituloProductos";
            this.lblTituloProductos.Size = new System.Drawing.Size(816, 34);
            this.lblTituloProductos.TabIndex = 2;
            this.lblTituloProductos.Text = "Productos que provee";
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
            // PantallaProveedor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(900, 860);
            this.Name = "PantallaProveedor";
            this.Subtitulo = "Datos fiscales, comerciales y productos que provee";
            this.Text = "Nuevo proveedor";
            this.Titulo = "Nuevo proveedor";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.productos.ResumeLayout(false);
            this.productos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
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
        private System.Windows.Forms.Label lblIva;
        private System.Windows.Forms.ComboBox cboIva;
        private System.Windows.Forms.Label lblPago;
        private System.Windows.Forms.ComboBox cboPago;
        private System.Windows.Forms.Label lblTelefono;
        private ERPyME.Presentacion.Controles.CampoTexto txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private ERPyME.Presentacion.Controles.CampoTexto txtEmail;
        private System.Windows.Forms.Label lblDireccion;
        private ERPyME.Presentacion.Controles.CampoTexto txtDireccion;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblCuitError;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta productos;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodProv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCosto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlazo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActualizado;
        private System.Windows.Forms.FlowLayoutPanel barra;
        private System.Windows.Forms.ComboBox cboProducto;
        private ERPyME.Presentacion.Controles.BotonModerno btnBuscarProducto;
        private ERPyME.Presentacion.Controles.BotonModerno btnAgregar;
        private ERPyME.Presentacion.Controles.BotonModerno btnQuitar;
        private System.Windows.Forms.Label lblTituloProductos;
        private System.Windows.Forms.Label lblAyuda;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
