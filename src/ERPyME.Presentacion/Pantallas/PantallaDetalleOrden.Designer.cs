namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaDetalleOrden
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
            this.resumen = new System.Windows.Forms.TableLayoutPanel();
            this.datoNumero = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblNumeroTitulo = new System.Windows.Forms.Label();
            this.datoEstado = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblEstadoTitulo = new System.Windows.Forms.Label();
            this.datoTotal = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.datoEntrega = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblEntrega = new System.Windows.Forms.Label();
            this.lblEntregaTitulo = new System.Windows.Forms.Label();
            this.sepAviso = new System.Windows.Forms.Panel();
            this.aviso = new System.Windows.Forms.Panel();
            this.lblAviso = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.det = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecibido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendiente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecepciones = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.btnAprobar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnRechazar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnConfirmar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnEditar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnEnviar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnRecepcion = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCerrarFaltante = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnAnular = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCerrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.resumen.SuspendLayout();
            this.datoNumero.SuspendLayout();
            this.datoEstado.SuspendLayout();
            this.datoTotal.SuspendLayout();
            this.datoEntrega.SuspendLayout();
            this.aviso.SuspendLayout();
            this.det.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.det);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.aviso);
            this.Contenido.Controls.Add(this.sepAviso);
            this.Contenido.Controls.Add(this.resumen);
            this.Contenido.Size = new System.Drawing.Size(940, 536);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnAprobar);
            this.Botonera.Controls.Add(this.btnRechazar);
            this.Botonera.Controls.Add(this.btnConfirmar);
            this.Botonera.Controls.Add(this.btnEditar);
            this.Botonera.Controls.Add(this.btnEnviar);
            this.Botonera.Controls.Add(this.btnRecepcion);
            this.Botonera.Controls.Add(this.btnCerrarFaltante);
            this.Botonera.Controls.Add(this.btnAnular);
            this.Botonera.Controls.Add(this.btnCerrar);
            this.Botonera.Location = new System.Drawing.Point(0, 616);
            this.Botonera.Size = new System.Drawing.Size(940, 64);
            //
            // resumen
            //
            this.resumen.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.resumen.ColumnCount = 4;
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.resumen.Controls.Add(this.datoNumero, 0, 0);
            this.resumen.Controls.Add(this.datoEstado, 1, 0);
            this.resumen.Controls.Add(this.datoTotal, 2, 0);
            this.resumen.Controls.Add(this.datoEntrega, 3, 0);
            this.resumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.resumen.Location = new System.Drawing.Point(24, 16);
            this.resumen.Name = "resumen";
            this.resumen.RowCount = 1;
            this.resumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resumen.Size = new System.Drawing.Size(892, 84);
            this.resumen.TabIndex = 0;
            //
            // datoNumero
            //
            this.datoNumero.Controls.Add(this.lblNumero);
            this.datoNumero.Controls.Add(this.lblNumeroTitulo);
            this.datoNumero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datoNumero.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.datoNumero.Name = "datoNumero";
            this.datoNumero.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.datoNumero.TabIndex = 0;
            //
            // lblNumero
            //
            this.lblNumero.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblNumero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumero.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblNumero.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.TabIndex = 0;
            this.lblNumero.Text = "OC-0000";
            this.lblNumero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNumeroTitulo
            //
            this.lblNumeroTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblNumeroTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNumeroTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNumeroTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNumeroTitulo.Name = "lblNumeroTitulo";
            this.lblNumeroTitulo.Size = new System.Drawing.Size(180, 22);
            this.lblNumeroTitulo.TabIndex = 1;
            this.lblNumeroTitulo.Text = "Número";
            //
            // datoEstado
            //
            this.datoEstado.Controls.Add(this.lblEstado);
            this.datoEstado.Controls.Add(this.lblEstadoTitulo);
            this.datoEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datoEstado.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.datoEstado.Name = "datoEstado";
            this.datoEstado.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.datoEstado.TabIndex = 1;
            //
            // lblEstado
            //
            this.lblEstado.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(120, 127, 140);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblEstadoTitulo
            //
            this.lblEstadoTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblEstadoTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstadoTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEstadoTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEstadoTitulo.Name = "lblEstadoTitulo";
            this.lblEstadoTitulo.Size = new System.Drawing.Size(180, 22);
            this.lblEstadoTitulo.TabIndex = 1;
            this.lblEstadoTitulo.Text = "Estado";
            //
            // datoTotal
            //
            this.datoTotal.Controls.Add(this.lblTotal);
            this.datoTotal.Controls.Add(this.lblTotalTitulo);
            this.datoTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datoTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.datoTotal.Name = "datoTotal";
            this.datoTotal.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.datoTotal.TabIndex = 2;
            //
            // lblTotal
            //
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "$ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotalTitulo
            //
            this.lblTotalTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTotalTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.Size = new System.Drawing.Size(180, 22);
            this.lblTotalTitulo.TabIndex = 1;
            this.lblTotalTitulo.Text = "Total";
            //
            // datoEntrega
            //
            this.datoEntrega.Controls.Add(this.lblEntrega);
            this.datoEntrega.Controls.Add(this.lblEntregaTitulo);
            this.datoEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datoEntrega.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.datoEntrega.Name = "datoEntrega";
            this.datoEntrega.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.datoEntrega.TabIndex = 3;
            //
            // lblEntrega
            //
            this.lblEntrega.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblEntrega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntrega.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblEntrega.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblEntrega.Name = "lblEntrega";
            this.lblEntrega.TabIndex = 0;
            this.lblEntrega.Text = "—";
            this.lblEntrega.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblEntregaTitulo
            //
            this.lblEntregaTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblEntregaTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEntregaTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEntregaTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEntregaTitulo.Name = "lblEntregaTitulo";
            this.lblEntregaTitulo.Size = new System.Drawing.Size(180, 22);
            this.lblEntregaTitulo.TabIndex = 1;
            this.lblEntregaTitulo.Text = "Entrega esperada · recibido";
            //
            // sepAviso
            //
            this.sepAviso.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepAviso.Location = new System.Drawing.Point(24, 100);
            this.sepAviso.Name = "sepAviso";
            this.sepAviso.Size = new System.Drawing.Size(892, 12);
            this.sepAviso.TabIndex = 1;
            //
            // aviso
            //
            this.aviso.BackColor = System.Drawing.Color.FromArgb(252, 236, 219);
            this.aviso.Controls.Add(this.lblAviso);
            this.aviso.Dock = System.Windows.Forms.DockStyle.Top;
            this.aviso.Location = new System.Drawing.Point(24, 112);
            this.aviso.Name = "aviso";
            this.aviso.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.aviso.Size = new System.Drawing.Size(892, 44);
            this.aviso.TabIndex = 2;
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(162, 89, 4);
            this.lblAviso.Location = new System.Drawing.Point(14, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(864, 44);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.Text = "Aviso según el estado de la orden (aprobación pendiente, motivo u observaciones).";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 156);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(892, 12);
            this.separador.TabIndex = 3;
            //
            // det
            //
            this.det.Controls.Add(this.grilla);
            this.det.Controls.Add(this.lblRecepciones);
            this.det.Controls.Add(this.lblTituloDetalle);
            this.det.Dock = System.Windows.Forms.DockStyle.Fill;
            this.det.Location = new System.Drawing.Point(24, 168);
            this.det.Name = "det";
            this.det.Size = new System.Drawing.Size(892, 360);
            this.det.TabIndex = 4;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colPedido,
            this.colRecibido,
            this.colPendiente,
            this.colPrecio,
            this.colSubtotal});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 52);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(856, 246);
            this.grilla.TabIndex = 0;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 30F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPedido
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPedido.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPedido.FillWeight = 10F;
            this.colPedido.HeaderText = "Pedido";
            this.colPedido.Name = "colPedido";
            this.colPedido.ReadOnly = true;
            this.colPedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colRecibido
            //
            this.colRecibido.DefaultCellStyle = dataGridViewCellStyle1;
            this.colRecibido.FillWeight = 10F;
            this.colRecibido.HeaderText = "Recibido";
            this.colRecibido.Name = "colRecibido";
            this.colRecibido.ReadOnly = true;
            this.colRecibido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            // colPrecio
            //
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrecio.FillWeight = 14F;
            this.colPrecio.HeaderText = "Precio unit.";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            this.colPrecio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSubtotal
            //
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSubtotal.FillWeight = 15F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // lblRecepciones
            //
            this.lblRecepciones.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblRecepciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRecepciones.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRecepciones.Location = new System.Drawing.Point(18, 298);
            this.lblRecepciones.Name = "lblRecepciones";
            this.lblRecepciones.Size = new System.Drawing.Size(856, 44);
            this.lblRecepciones.TabIndex = 1;
            this.lblRecepciones.Text = "Sin recepciones registradas.";
            this.lblRecepciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloDetalle
            //
            this.lblTituloDetalle.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDetalle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDetalle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDetalle.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDetalle.Name = "lblTituloDetalle";
            this.lblTituloDetalle.Size = new System.Drawing.Size(856, 34);
            this.lblTituloDetalle.TabIndex = 2;
            this.lblTituloDetalle.Text = "Productos pedidos";
            //
            // btnAprobar
            //
            this.btnAprobar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnAprobar.Icono = "";
            this.btnAprobar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAprobar.Name = "btnAprobar";
            this.btnAprobar.Size = new System.Drawing.Size(112, 36);
            this.btnAprobar.TabIndex = 0;
            this.btnAprobar.Text = "Aprobar";
            //
            // btnRechazar
            //
            this.btnRechazar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Peligro;
            this.btnRechazar.Icono = "";
            this.btnRechazar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRechazar.Name = "btnRechazar";
            this.btnRechazar.Size = new System.Drawing.Size(116, 36);
            this.btnRechazar.TabIndex = 1;
            this.btnRechazar.Text = "Rechazar";
            //
            // btnConfirmar
            //
            this.btnConfirmar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnConfirmar.Icono = "";
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(162, 36);
            this.btnConfirmar.TabIndex = 2;
            this.btnConfirmar.Text = "Confirmar orden";
            //
            // btnEditar
            //
            this.btnEditar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnEditar.Icono = "";
            this.btnEditar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(97, 36);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "Editar";
            //
            // btnEnviar
            //
            this.btnEnviar.Icono = "";
            this.btnEnviar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(193, 36);
            this.btnEnviar.TabIndex = 4;
            this.btnEnviar.Text = "Marcar como enviada";
            //
            // btnRecepcion
            //
            this.btnRecepcion.Icono = "";
            this.btnRecepcion.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRecepcion.Name = "btnRecepcion";
            this.btnRecepcion.Size = new System.Drawing.Size(178, 36);
            this.btnRecepcion.TabIndex = 5;
            this.btnRecepcion.Text = "Registrar recepción";
            //
            // btnCerrarFaltante
            //
            this.btnCerrarFaltante.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCerrarFaltante.Icono = "";
            this.btnCerrarFaltante.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCerrarFaltante.Name = "btnCerrarFaltante";
            this.btnCerrarFaltante.Size = new System.Drawing.Size(175, 36);
            this.btnCerrarFaltante.TabIndex = 6;
            this.btnCerrarFaltante.Text = "Cerrar con faltante";
            //
            // btnAnular
            //
            this.btnAnular.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnAnular.Icono = "";
            this.btnAnular.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(102, 36);
            this.btnAnular.TabIndex = 7;
            this.btnAnular.Text = "Anular";
            //
            // btnCerrar
            //
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(77, 36);
            this.btnCerrar.TabIndex = 8;
            this.btnCerrar.Text = "Cerrar";
            //
            // PantallaDetalleOrden
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(940, 680);
            this.Name = "PantallaDetalleOrden";
            this.Text = "Orden de compra";
            this.Titulo = "Orden de compra";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.resumen.ResumeLayout(false);
            this.resumen.PerformLayout();
            this.datoNumero.ResumeLayout(false);
            this.datoNumero.PerformLayout();
            this.datoEstado.ResumeLayout(false);
            this.datoEstado.PerformLayout();
            this.datoTotal.ResumeLayout(false);
            this.datoTotal.PerformLayout();
            this.datoEntrega.ResumeLayout(false);
            this.datoEntrega.PerformLayout();
            this.aviso.ResumeLayout(false);
            this.aviso.PerformLayout();
            this.det.ResumeLayout(false);
            this.det.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel resumen;
        private ERPyME.Presentacion.Controles.Tarjeta datoNumero;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblNumeroTitulo;
        private ERPyME.Presentacion.Controles.Tarjeta datoEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblEstadoTitulo;
        private ERPyME.Presentacion.Controles.Tarjeta datoTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalTitulo;
        private ERPyME.Presentacion.Controles.Tarjeta datoEntrega;
        private System.Windows.Forms.Label lblEntrega;
        private System.Windows.Forms.Label lblEntregaTitulo;
        private System.Windows.Forms.Panel sepAviso;
        private System.Windows.Forms.Panel aviso;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta det;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecibido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendiente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblRecepciones;
        private System.Windows.Forms.Label lblTituloDetalle;
        private ERPyME.Presentacion.Controles.BotonModerno btnAprobar;
        private ERPyME.Presentacion.Controles.BotonModerno btnRechazar;
        private ERPyME.Presentacion.Controles.BotonModerno btnConfirmar;
        private ERPyME.Presentacion.Controles.BotonModerno btnEditar;
        private ERPyME.Presentacion.Controles.BotonModerno btnEnviar;
        private ERPyME.Presentacion.Controles.BotonModerno btnRecepcion;
        private ERPyME.Presentacion.Controles.BotonModerno btnCerrarFaltante;
        private ERPyME.Presentacion.Controles.BotonModerno btnAnular;
        private ERPyME.Presentacion.Controles.BotonModerno btnCerrar;
    }
}
