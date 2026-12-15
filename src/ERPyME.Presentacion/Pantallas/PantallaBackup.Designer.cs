namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaBackup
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
            this.lblEstado = new System.Windows.Forms.Label();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBackupAhora = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnAbrirCarpeta = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.indicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indUltimo = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indProximo = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indGuardados = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.separador2 = new System.Windows.Forms.Panel();
            this.cuerpo = new System.Windows.Forms.Panel();
            this.tarjetaHistorial = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArchivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTamano = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.encabezadoHistorial = new System.Windows.Forms.Panel();
            this.btnRestaurar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.sepVertical = new System.Windows.Forms.Panel();
            this.tarjetaConfig = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tablaConfig = new System.Windows.Forms.TableLayoutPanel();
            this.lblConfigTitulo = new System.Windows.Forms.Label();
            this.chkAutomatico = new System.Windows.Forms.CheckBox();
            this.lblFrecuencia = new System.Windows.Forms.Label();
            this.cboFrecuencia = new System.Windows.Forms.ComboBox();
            this.lblCopias = new System.Windows.Forms.Label();
            this.nudCopias = new System.Windows.Forms.NumericUpDown();
            this.lblCarpeta = new System.Windows.Forms.Label();
            this.txtCarpeta = new ERPyME.Presentacion.Controles.CampoTexto();
            this.btnExaminar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblNotaCarpeta = new System.Windows.Forms.Label();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.barra.SuspendLayout();
            this.derecha.SuspendLayout();
            this.indicadores.SuspendLayout();
            this.cuerpo.SuspendLayout();
            this.tarjetaHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.encabezadoHistorial.SuspendLayout();
            this.tarjetaConfig.SuspendLayout();
            this.tablaConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopias)).BeginInit();
            this.SuspendLayout();
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.barra.Controls.Add(this.lblEstado);
            this.barra.Controls.Add(this.derecha);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(24, 18);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(1032, 52);
            this.barra.TabIndex = 0;
            //
            // lblEstado
            //
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEstado.Location = new System.Drawing.Point(0, 0);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblEstado.Size = new System.Drawing.Size(652, 52);
            this.lblEstado.TabIndex = 1;
            this.lblEstado.Text = "Copias de seguridad completas de la base de datos";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnBackupAhora);
            this.derecha.Controls.Add(this.btnAbrirCarpeta);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(652, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(380, 52);
            this.derecha.TabIndex = 0;
            this.derecha.WrapContents = false;
            //
            // btnBackupAhora
            //
            this.btnBackupAhora.Icono = "\uE777";
            this.btnBackupAhora.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnBackupAhora.Name = "btnBackupAhora";
            this.btnBackupAhora.Size = new System.Drawing.Size(200, 36);
            this.btnBackupAhora.TabIndex = 0;
            this.btnBackupAhora.Text = "Hacer backup ahora";
            //
            // btnAbrirCarpeta
            //
            this.btnAbrirCarpeta.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnAbrirCarpeta.Icono = "\uE838";
            this.btnAbrirCarpeta.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnAbrirCarpeta.Name = "btnAbrirCarpeta";
            this.btnAbrirCarpeta.Size = new System.Drawing.Size(150, 36);
            this.btnAbrirCarpeta.TabIndex = 1;
            this.btnAbrirCarpeta.Text = "Abrir carpeta";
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
            // indicadores
            //
            this.indicadores.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.indicadores.ColumnCount = 3;
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.indicadores.Controls.Add(this.indUltimo, 0, 0);
            this.indicadores.Controls.Add(this.indProximo, 1, 0);
            this.indicadores.Controls.Add(this.indGuardados, 2, 0);
            this.indicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.indicadores.Location = new System.Drawing.Point(24, 78);
            this.indicadores.Name = "indicadores";
            this.indicadores.RowCount = 1;
            this.indicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.indicadores.Size = new System.Drawing.Size(1032, 118);
            this.indicadores.TabIndex = 2;
            //
            // indUltimo
            //
            this.indUltimo.ColorAcento = System.Drawing.Color.FromArgb(22, 163, 74);
            this.indUltimo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indUltimo.Icono = "\uE74E";
            this.indUltimo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.indUltimo.Name = "indUltimo";
            this.indUltimo.TabIndex = 0;
            this.indUltimo.Titulo = "Último backup";
            //
            // indProximo
            //
            this.indProximo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indProximo.Icono = "\uE823";
            this.indProximo.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.indProximo.Name = "indProximo";
            this.indProximo.TabIndex = 1;
            this.indProximo.Titulo = "Próximo backup automático";
            //
            // indGuardados
            //
            this.indGuardados.ColorAcento = System.Drawing.Color.FromArgb(124, 58, 237);
            this.indGuardados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indGuardados.Icono = "\uEA35";
            this.indGuardados.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.indGuardados.Name = "indGuardados";
            this.indGuardados.TabIndex = 2;
            this.indGuardados.Titulo = "Backups guardados";
            //
            // separador2
            //
            this.separador2.BackColor = System.Drawing.Color.Transparent;
            this.separador2.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador2.Location = new System.Drawing.Point(24, 196);
            this.separador2.Name = "separador2";
            this.separador2.Size = new System.Drawing.Size(1032, 16);
            this.separador2.TabIndex = 3;
            //
            // cuerpo
            //
            this.cuerpo.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.cuerpo.Controls.Add(this.tarjetaHistorial);
            this.cuerpo.Controls.Add(this.sepVertical);
            this.cuerpo.Controls.Add(this.tarjetaConfig);
            this.cuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cuerpo.Location = new System.Drawing.Point(24, 212);
            this.cuerpo.Name = "cuerpo";
            this.cuerpo.Size = new System.Drawing.Size(1032, 484);
            this.cuerpo.TabIndex = 4;
            //
            // tarjetaHistorial
            //
            this.tarjetaHistorial.Controls.Add(this.grilla);
            this.tarjetaHistorial.Controls.Add(this.paginador);
            this.tarjetaHistorial.Controls.Add(this.lblResumen);
            this.tarjetaHistorial.Controls.Add(this.encabezadoHistorial);
            this.tarjetaHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaHistorial.Location = new System.Drawing.Point(416, 0);
            this.tarjetaHistorial.Name = "tarjetaHistorial";
            this.tarjetaHistorial.Padding = new System.Windows.Forms.Padding(12);
            this.tarjetaHistorial.Size = new System.Drawing.Size(616, 484);
            this.tarjetaHistorial.TabIndex = 2;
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
            this.colFecha,
            this.colArchivo,
            this.colTamano});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 56);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(592, 386);
            this.grilla.TabIndex = 0;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 26F;
            this.colFecha.HeaderText = "Fecha y hora";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colArchivo
            //
            this.colArchivo.FillWeight = 52F;
            this.colArchivo.HeaderText = "Archivo";
            this.colArchivo.Name = "colArchivo";
            this.colArchivo.ReadOnly = true;
            this.colArchivo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colTamano
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTamano.DefaultCellStyle = dataGridViewCellStyle1;
            this.colTamano.FillWeight = 22F;
            this.colTamano.HeaderText = "Tamaño";
            this.colTamano.Name = "colTamano";
            this.colTamano.ReadOnly = true;
            this.colTamano.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblResumen.Location = new System.Drawing.Point(12, 442);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(592, 30);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // encabezadoHistorial
            //
            this.encabezadoHistorial.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.encabezadoHistorial.Controls.Add(this.lblHistorial);
            this.encabezadoHistorial.Controls.Add(this.btnRestaurar);
            this.encabezadoHistorial.Dock = System.Windows.Forms.DockStyle.Top;
            this.encabezadoHistorial.Location = new System.Drawing.Point(12, 12);
            this.encabezadoHistorial.Name = "encabezadoHistorial";
            this.encabezadoHistorial.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.encabezadoHistorial.Size = new System.Drawing.Size(592, 44);
            this.encabezadoHistorial.TabIndex = 2;
            //
            // btnRestaurar
            //
            this.btnRestaurar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRestaurar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnRestaurar.Icono = "";
            this.btnRestaurar.Location = new System.Drawing.Point(412, 0);
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.Size = new System.Drawing.Size(180, 36);
            this.btnRestaurar.TabIndex = 0;
            this.btnRestaurar.Text = "Restaurar este backup";
            //
            // lblHistorial
            //
            this.lblHistorial.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblHistorial.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblHistorial.Location = new System.Drawing.Point(0, 0);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblHistorial.Size = new System.Drawing.Size(412, 36);
            this.lblHistorial.TabIndex = 1;
            this.lblHistorial.Text = "Backups en la carpeta";
            this.lblHistorial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sepVertical
            //
            this.sepVertical.BackColor = System.Drawing.Color.Transparent;
            this.sepVertical.Dock = System.Windows.Forms.DockStyle.Left;
            this.sepVertical.Location = new System.Drawing.Point(400, 0);
            this.sepVertical.Name = "sepVertical";
            this.sepVertical.Size = new System.Drawing.Size(16, 484);
            this.sepVertical.TabIndex = 1;
            //
            // tarjetaConfig
            //
            this.tarjetaConfig.Controls.Add(this.tablaConfig);
            this.tarjetaConfig.Dock = System.Windows.Forms.DockStyle.Left;
            this.tarjetaConfig.Location = new System.Drawing.Point(0, 0);
            this.tarjetaConfig.Name = "tarjetaConfig";
            this.tarjetaConfig.Size = new System.Drawing.Size(400, 484);
            this.tarjetaConfig.TabIndex = 0;
            //
            // tablaConfig
            //
            this.tablaConfig.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tablaConfig.ColumnCount = 2;
            this.tablaConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tablaConfig.Controls.Add(this.lblConfigTitulo, 0, 0);
            this.tablaConfig.Controls.Add(this.chkAutomatico, 0, 1);
            this.tablaConfig.Controls.Add(this.lblFrecuencia, 0, 2);
            this.tablaConfig.Controls.Add(this.cboFrecuencia, 0, 3);
            this.tablaConfig.Controls.Add(this.lblCopias, 0, 4);
            this.tablaConfig.Controls.Add(this.nudCopias, 0, 5);
            this.tablaConfig.Controls.Add(this.lblCarpeta, 0, 6);
            this.tablaConfig.Controls.Add(this.txtCarpeta, 0, 7);
            this.tablaConfig.Controls.Add(this.btnExaminar, 1, 7);
            this.tablaConfig.Controls.Add(this.lblNotaCarpeta, 0, 8);
            this.tablaConfig.Controls.Add(this.btnGuardar, 0, 9);
            this.tablaConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaConfig.Location = new System.Drawing.Point(18, 18);
            this.tablaConfig.Name = "tablaConfig";
            this.tablaConfig.RowCount = 11;
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tablaConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaConfig.Size = new System.Drawing.Size(364, 448);
            this.tablaConfig.TabIndex = 0;
            //
            // lblConfigTitulo
            //
            this.tablaConfig.SetColumnSpan(this.lblConfigTitulo, 2);
            this.lblConfigTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConfigTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblConfigTitulo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblConfigTitulo.Margin = new System.Windows.Forms.Padding(0);
            this.lblConfigTitulo.Name = "lblConfigTitulo";
            this.lblConfigTitulo.TabIndex = 10;
            this.lblConfigTitulo.Text = "Backup automático";
            this.lblConfigTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkAutomatico
            //
            this.chkAutomatico.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkAutomatico.Checked = true;
            this.chkAutomatico.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tablaConfig.SetColumnSpan(this.chkAutomatico, 2);
            this.chkAutomatico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutomatico.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkAutomatico.Margin = new System.Windows.Forms.Padding(0);
            this.chkAutomatico.Name = "chkAutomatico";
            this.chkAutomatico.TabIndex = 0;
            this.chkAutomatico.Text = "Hacer backups automáticos de la base de datos";
            this.chkAutomatico.UseVisualStyleBackColor = false;
            //
            // lblFrecuencia
            //
            this.tablaConfig.SetColumnSpan(this.lblFrecuencia, 2);
            this.lblFrecuencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFrecuencia.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFrecuencia.Margin = new System.Windows.Forms.Padding(0);
            this.lblFrecuencia.Name = "lblFrecuencia";
            this.lblFrecuencia.TabIndex = 11;
            this.lblFrecuencia.Text = "Frecuencia";
            this.lblFrecuencia.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // cboFrecuencia
            //
            this.tablaConfig.SetColumnSpan(this.cboFrecuencia, 2);
            this.cboFrecuencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboFrecuencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFrecuencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFrecuencia.Items.AddRange(new object[] {
            "Cada 6 horas",
            "Cada 12 horas",
            "Una vez por día",
            "Cada 2 días",
            "Una vez por semana"});
            this.cboFrecuencia.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.cboFrecuencia.Name = "cboFrecuencia";
            this.cboFrecuencia.TabIndex = 1;
            //
            // lblCopias
            //
            this.tablaConfig.SetColumnSpan(this.lblCopias, 2);
            this.lblCopias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCopias.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCopias.Margin = new System.Windows.Forms.Padding(0);
            this.lblCopias.Name = "lblCopias";
            this.lblCopias.TabIndex = 12;
            this.lblCopias.Text = "Backups a conservar (se borran los más viejos)";
            this.lblCopias.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // nudCopias
            //
            this.nudCopias.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.nudCopias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudCopias.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.nudCopias.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudCopias.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCopias.Name = "nudCopias";
            this.nudCopias.Size = new System.Drawing.Size(100, 25);
            this.nudCopias.TabIndex = 2;
            this.nudCopias.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            //
            // lblCarpeta
            //
            this.tablaConfig.SetColumnSpan(this.lblCarpeta, 2);
            this.lblCarpeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCarpeta.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCarpeta.Margin = new System.Windows.Forms.Padding(0);
            this.lblCarpeta.Name = "lblCarpeta";
            this.lblCarpeta.TabIndex = 13;
            this.lblCarpeta.Text = "Carpeta de destino";
            this.lblCarpeta.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // txtCarpeta
            //
            this.txtCarpeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCarpeta.Marcador = "C:\\ERPyME\\Backups";
            this.txtCarpeta.Margin = new System.Windows.Forms.Padding(0, 4, 6, 2);
            this.txtCarpeta.Name = "txtCarpeta";
            this.txtCarpeta.TabIndex = 3;
            //
            // btnExaminar
            //
            this.btnExaminar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnExaminar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 2);
            this.btnExaminar.Name = "btnExaminar";
            this.btnExaminar.Size = new System.Drawing.Size(48, 36);
            this.btnExaminar.TabIndex = 4;
            this.btnExaminar.Text = "...";
            //
            // lblNotaCarpeta
            //
            this.tablaConfig.SetColumnSpan(this.lblNotaCarpeta, 2);
            this.lblNotaCarpeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotaCarpeta.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNotaCarpeta.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNotaCarpeta.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNotaCarpeta.Name = "lblNotaCarpeta";
            this.lblNotaCarpeta.TabIndex = 14;
            this.lblNotaCarpeta.Text = "El archivo lo escribe SQL Server: la carpeta tiene que estar en el equipo donde está instalada la base y el servicio de SQL Server tiene que poder escribir en ella.";
            //
            // btnGuardar
            //
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.tablaConfig.SetColumnSpan(this.btnGuardar, 2);
            this.btnGuardar.Icono = "\uE74E";
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(210, 36);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Guardar configuración";
            //
            // PantallaBackup
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.cuerpo);
            this.Controls.Add(this.separador2);
            this.Controls.Add(this.indicadores);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaBackup";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.indicadores.ResumeLayout(false);
            this.indicadores.PerformLayout();
            this.cuerpo.ResumeLayout(false);
            this.cuerpo.PerformLayout();
            this.tarjetaHistorial.ResumeLayout(false);
            this.tarjetaHistorial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.encabezadoHistorial.ResumeLayout(false);
            this.encabezadoHistorial.PerformLayout();
            this.tarjetaConfig.ResumeLayout(false);
            this.tarjetaConfig.PerformLayout();
            this.tablaConfig.ResumeLayout(false);
            this.tablaConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnBackupAhora;
        private ERPyME.Presentacion.Controles.BotonModerno btnAbrirCarpeta;
        private System.Windows.Forms.Panel separador;
        private System.Windows.Forms.TableLayoutPanel indicadores;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indUltimo;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indProximo;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indGuardados;
        private System.Windows.Forms.Panel separador2;
        private System.Windows.Forms.Panel cuerpo;
        private ERPyME.Presentacion.Controles.Tarjeta tarjetaHistorial;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArchivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTamano;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel encabezadoHistorial;
        private ERPyME.Presentacion.Controles.BotonModerno btnRestaurar;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.Panel sepVertical;
        private ERPyME.Presentacion.Controles.Tarjeta tarjetaConfig;
        private System.Windows.Forms.TableLayoutPanel tablaConfig;
        private System.Windows.Forms.Label lblConfigTitulo;
        private System.Windows.Forms.CheckBox chkAutomatico;
        private System.Windows.Forms.Label lblFrecuencia;
        private System.Windows.Forms.ComboBox cboFrecuencia;
        private System.Windows.Forms.Label lblCopias;
        private System.Windows.Forms.NumericUpDown nudCopias;
        private System.Windows.Forms.Label lblCarpeta;
        private ERPyME.Presentacion.Controles.CampoTexto txtCarpeta;
        private ERPyME.Presentacion.Controles.BotonModerno btnExaminar;
        private System.Windows.Forms.Label lblNotaCarpeta;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
    }
}
