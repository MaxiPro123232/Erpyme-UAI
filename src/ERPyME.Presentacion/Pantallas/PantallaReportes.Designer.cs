namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaReportes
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
            this.tip = new System.Windows.Forms.ToolTip(this.components);
            this.barra = new System.Windows.Forms.Panel();
            this.izquierda = new System.Windows.Forms.FlowLayoutPanel();
            this.cboReporte = new System.Windows.Forms.ComboBox();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.cboActivos = new System.Windows.Forms.ComboBox();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnExportar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnImprimir = new ERPyME.Presentacion.Controles.BotonModerno();
            this.separador = new System.Windows.Forms.Panel();
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.barraVista = new System.Windows.Forms.Panel();
            this.selectorVista = new ERPyME.Presentacion.Controles.SelectorVista();
            this.opcionesGrafico = new System.Windows.Forms.FlowLayoutPanel();
            this.lblValor = new System.Windows.Forms.Label();
            this.cboValor = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.btnGuardarImagen = new ERPyME.Presentacion.Controles.BotonModerno();
            this.grafico = new ERPyME.Presentacion.Controles.Grafico();
            this.barra.SuspendLayout();
            this.izquierda.SuspendLayout();
            this.derecha.SuspendLayout();
            this.tarjeta.SuspendLayout();
            this.barraVista.SuspendLayout();
            this.opcionesGrafico.SuspendLayout();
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
            this.izquierda.Controls.Add(this.cboReporte);
            this.izquierda.Controls.Add(this.dtpDesde);
            this.izquierda.Controls.Add(this.dtpHasta);
            this.izquierda.Controls.Add(this.cboActivos);
            this.izquierda.Controls.Add(this.cboCliente);
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.izquierda.Location = new System.Drawing.Point(0, 0);
            this.izquierda.Name = "izquierda";
            this.izquierda.Size = new System.Drawing.Size(632, 52);
            this.izquierda.TabIndex = 0;
            this.izquierda.WrapContents = false;
            //
            // cboReporte
            //
            this.cboReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboReporte.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.cboReporte.Name = "cboReporte";
            this.cboReporte.Size = new System.Drawing.Size(220, 25);
            this.cboReporte.TabIndex = 0;
            //
            // dtpDesde
            //
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(120, 25);
            this.dtpDesde.TabIndex = 1;
            //
            // dtpHasta
            //
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(4, 10, 0, 0);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(120, 25);
            this.dtpHasta.TabIndex = 2;
            //
            // cboActivos
            //
            this.cboActivos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActivos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboActivos.Items.AddRange(new object[] {
            "Solo activos",
            "Activos e inactivos"});
            this.cboActivos.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.cboActivos.Name = "cboActivos";
            this.cboActivos.Size = new System.Drawing.Size(140, 25);
            this.cboActivos.TabIndex = 3;
            //
            // cboCliente
            //
            this.cboCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboCliente.DropDownWidth = 320;
            this.cboCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCliente.Margin = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(200, 25);
            this.cboCliente.TabIndex = 4;
            this.cboCliente.Visible = false;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnGenerar);
            this.derecha.Controls.Add(this.btnExportar);
            this.derecha.Controls.Add(this.btnImprimir);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(632, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(400, 52);
            this.derecha.TabIndex = 1;
            this.derecha.WrapContents = false;
            //
            // btnGenerar
            //
            this.btnGenerar.Icono = "";
            this.btnGenerar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(110, 36);
            this.btnGenerar.TabIndex = 0;
            this.btnGenerar.Text = "Generar";
            //
            // btnExportar
            //
            this.btnExportar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnExportar.Icono = "";
            this.btnExportar.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(160, 36);
            this.btnExportar.TabIndex = 1;
            this.btnExportar.Text = "Exportar a Excel";
            //
            // btnImprimir
            //
            this.btnImprimir.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnImprimir.Icono = "";
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(114, 36);
            this.btnImprimir.TabIndex = 2;
            this.btnImprimir.Text = "Imprimir";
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
            this.tarjeta.Controls.Add(this.grafico);
            this.tarjeta.Controls.Add(this.grilla);
            this.tarjeta.Controls.Add(this.paginador);
            this.tarjeta.Controls.Add(this.barraVista);
            this.tarjeta.Controls.Add(this.lblDescripcion);
            this.tarjeta.Controls.Add(this.lblResumen);
            this.tarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjeta.Location = new System.Drawing.Point(24, 78);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Padding = new System.Windows.Forms.Padding(12);
            this.tarjeta.Size = new System.Drawing.Size(1032, 618);
            this.tarjeta.TabIndex = 2;
            //
            // barraVista
            //
            this.barraVista.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barraVista.Controls.Add(this.opcionesGrafico);
            this.barraVista.Controls.Add(this.selectorVista);
            this.barraVista.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraVista.Location = new System.Drawing.Point(12, 40);
            this.barraVista.Name = "barraVista";
            this.barraVista.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.barraVista.Size = new System.Drawing.Size(1008, 48);
            this.barraVista.TabIndex = 3;
            //
            // selectorVista
            //
            this.selectorVista.Dock = System.Windows.Forms.DockStyle.Left;
            this.selectorVista.Location = new System.Drawing.Point(0, 4);
            this.selectorVista.Name = "selectorVista";
            this.selectorVista.Size = new System.Drawing.Size(282, 36);
            this.selectorVista.TabIndex = 0;
            this.tip.SetToolTip(this.selectorVista, "Ver el reporte como tabla o como gráfico");
            //
            // opcionesGrafico
            //
            this.opcionesGrafico.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.opcionesGrafico.Controls.Add(this.lblValor);
            this.opcionesGrafico.Controls.Add(this.cboValor);
            this.opcionesGrafico.Controls.Add(this.lblCategoria);
            this.opcionesGrafico.Controls.Add(this.cboCategoria);
            this.opcionesGrafico.Controls.Add(this.btnGuardarImagen);
            this.opcionesGrafico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionesGrafico.Location = new System.Drawing.Point(282, 4);
            this.opcionesGrafico.Name = "opcionesGrafico";
            this.opcionesGrafico.Size = new System.Drawing.Size(726, 36);
            this.opcionesGrafico.TabIndex = 1;
            this.opcionesGrafico.Visible = false;
            this.opcionesGrafico.WrapContents = false;
            //
            // lblValor
            //
            this.lblValor.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblValor.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(46, 34);
            this.lblValor.TabIndex = 0;
            this.lblValor.Text = "Valor";
            this.lblValor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboValor
            //
            this.cboValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboValor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboValor.Margin = new System.Windows.Forms.Padding(6, 5, 0, 0);
            this.cboValor.Name = "cboValor";
            this.cboValor.Size = new System.Drawing.Size(170, 25);
            this.cboValor.TabIndex = 1;
            this.tip.SetToolTip(this.cboValor, "Qué se mide: el largo de cada barra o el tamaño de cada porción");
            //
            // lblCategoria
            //
            this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCategoria.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(84, 34);
            this.lblCategoria.TabIndex = 2;
            this.lblCategoria.Text = "Agrupar por";
            this.lblCategoria.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCategoria
            //
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCategoria.Margin = new System.Windows.Forms.Padding(6, 5, 0, 0);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(170, 25);
            this.cboCategoria.TabIndex = 3;
            this.tip.SetToolTip(this.cboCategoria, "Cada barra o porción suma los registros que tienen el mismo valor en esta columna");
            //
            // btnGuardarImagen
            //
            this.btnGuardarImagen.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnGuardarImagen.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnGuardarImagen.Name = "btnGuardarImagen";
            this.btnGuardarImagen.Size = new System.Drawing.Size(140, 34);
            this.btnGuardarImagen.TabIndex = 4;
            this.btnGuardarImagen.Text = "Guardar imagen";
            this.tip.SetToolTip(this.btnGuardarImagen, "Guardar el gráfico como imagen PNG");
            //
            // grafico
            //
            this.grafico.BackColor = System.Drawing.Color.White;
            this.grafico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grafico.Location = new System.Drawing.Point(12, 88);
            this.grafico.Name = "grafico";
            this.grafico.Size = new System.Drawing.Size(1008, 488);
            this.grafico.TabIndex = 4;
            this.grafico.Visible = false;
            //
            // paginador
            //
            this.paginador.Grilla = this.grilla;
            this.paginador.Name = "paginador";
            this.paginador.TabIndex = 9;
            //
            // grilla
            //
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 40);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.grilla.Size = new System.Drawing.Size(1008, 536);
            this.grilla.TabIndex = 0;
            //
            // lblDescripcion
            //
            this.lblDescripcion.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblDescripcion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescripcion.Location = new System.Drawing.Point(12, 12);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(1008, 28);
            this.lblDescripcion.TabIndex = 1;
            this.lblDescripcion.Text = "Descripción del reporte y período";
            this.lblDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblResumen.Location = new System.Drawing.Point(12, 576);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1008, 30);
            this.lblResumen.TabIndex = 2;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PantallaReportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.barra);
            this.Name = "PantallaReportes";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.opcionesGrafico.ResumeLayout(false);
            this.barraVista.ResumeLayout(false);
            this.tarjeta.ResumeLayout(false);
            this.tarjeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.FlowLayoutPanel izquierda;
        private System.Windows.Forms.ComboBox cboReporte;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.ComboBox cboActivos;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnGenerar;
        private ERPyME.Presentacion.Controles.BotonModerno btnExportar;
        private ERPyME.Presentacion.Controles.BotonModerno btnImprimir;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel barraVista;
        private ERPyME.Presentacion.Controles.SelectorVista selectorVista;
        private System.Windows.Forms.FlowLayoutPanel opcionesGrafico;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.ComboBox cboValor;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardarImagen;
        private ERPyME.Presentacion.Controles.Grafico grafico;
        private System.Windows.Forms.ToolTip tip;
    }
}
