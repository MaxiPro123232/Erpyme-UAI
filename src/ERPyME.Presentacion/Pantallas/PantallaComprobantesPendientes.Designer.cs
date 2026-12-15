namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaComprobantesPendientes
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
            this.lista = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProveedor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporte = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.carga = new ERPyME.Presentacion.Controles.Tarjeta();
            this.fila = new System.Windows.Forms.FlowLayoutPanel();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.txtNumero = new ERPyME.Presentacion.Controles.CampoTexto();
            this.btnCargar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblTituloCarga = new System.Windows.Forms.Label();
            this.btnCerrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.lista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.carga.SuspendLayout();
            this.fila.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.lista);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.carga);
            this.Contenido.Size = new System.Drawing.Size(900, 456);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnCerrar);
            this.Botonera.Location = new System.Drawing.Point(0, 536);
            this.Botonera.Size = new System.Drawing.Size(900, 64);
            //
            // lista
            //
            this.lista.Controls.Add(this.grilla);
            this.lista.Controls.Add(this.lblTituloLista);
            this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lista.Location = new System.Drawing.Point(24, 16);
            this.lista.Name = "lista";
            this.lista.Size = new System.Drawing.Size(852, 320);
            this.lista.TabIndex = 0;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero,
            this.colFecha,
            this.colProveedor,
            this.colOrden,
            this.colRemito,
            this.colImporte});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 52);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(816, 250);
            this.grilla.TabIndex = 0;
            //
            // colNumero
            //
            this.colNumero.FillWeight = 12F;
            this.colNumero.HeaderText = "Recepción";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            this.colNumero.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 11F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colProveedor
            //
            this.colProveedor.FillWeight = 27F;
            this.colProveedor.HeaderText = "Proveedor";
            this.colProveedor.Name = "colProveedor";
            this.colProveedor.ReadOnly = true;
            this.colProveedor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colOrden
            //
            this.colOrden.FillWeight = 11F;
            this.colOrden.HeaderText = "Orden";
            this.colOrden.Name = "colOrden";
            this.colOrden.ReadOnly = true;
            this.colOrden.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colRemito
            //
            this.colRemito.FillWeight = 16F;
            this.colRemito.HeaderText = "Remito";
            this.colRemito.Name = "colRemito";
            this.colRemito.ReadOnly = true;
            this.colRemito.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colImporte
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colImporte.DefaultCellStyle = dataGridViewCellStyle1;
            this.colImporte.FillWeight = 15F;
            this.colImporte.HeaderText = "Importe";
            this.colImporte.Name = "colImporte";
            this.colImporte.ReadOnly = true;
            this.colImporte.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblTituloLista
            //
            this.lblTituloLista.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloLista.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloLista.Location = new System.Drawing.Point(18, 18);
            this.lblTituloLista.Name = "lblTituloLista";
            this.lblTituloLista.Size = new System.Drawing.Size(816, 34);
            this.lblTituloLista.TabIndex = 1;
            this.lblTituloLista.Text = "Seleccioná la recepción";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.separador.Location = new System.Drawing.Point(24, 336);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(852, 12);
            this.separador.TabIndex = 1;
            //
            // carga
            //
            this.carga.Controls.Add(this.fila);
            this.carga.Controls.Add(this.lblTituloCarga);
            this.carga.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.carga.Location = new System.Drawing.Point(24, 348);
            this.carga.Name = "carga";
            this.carga.Size = new System.Drawing.Size(852, 100);
            this.carga.TabIndex = 2;
            //
            // fila
            //
            this.fila.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.fila.Controls.Add(this.cboTipo);
            this.fila.Controls.Add(this.txtNumero);
            this.fila.Controls.Add(this.btnCargar);
            this.fila.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fila.Location = new System.Drawing.Point(18, 52);
            this.fila.Name = "fila";
            this.fila.Size = new System.Drawing.Size(816, 30);
            this.fila.TabIndex = 0;
            this.fila.WrapContents = false;
            //
            // cboTipo
            //
            this.cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTipo.Items.AddRange(new object[] {
            "Factura A",
            "Factura B",
            "Factura C"});
            this.cboTipo.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(140, 25);
            this.cboTipo.TabIndex = 0;
            //
            // txtNumero
            //
            this.txtNumero.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.txtNumero.Marcador = "0001-00001234";
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(220, 36);
            this.txtNumero.TabIndex = 1;
            //
            // btnCargar
            //
            this.btnCargar.Icono = "";
            this.btnCargar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(188, 36);
            this.btnCargar.TabIndex = 2;
            this.btnCargar.Text = "Cargar comprobante";
            //
            // lblTituloCarga
            //
            this.lblTituloCarga.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloCarga.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCarga.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloCarga.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloCarga.Location = new System.Drawing.Point(18, 18);
            this.lblTituloCarga.Name = "lblTituloCarga";
            this.lblTituloCarga.Size = new System.Drawing.Size(816, 34);
            this.lblTituloCarga.TabIndex = 1;
            this.lblTituloCarga.Text = "Comprobante del proveedor";
            //
            // btnCerrar
            //
            this.btnCerrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(77, 36);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "Cerrar";
            //
            // PantallaComprobantesPendientes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Name = "PantallaComprobantesPendientes";
            this.Subtitulo = "Recepciones registradas sin factura del proveedor";
            this.Text = "Comprobantes pendientes";
            this.Titulo = "Comprobantes pendientes";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.lista.ResumeLayout(false);
            this.lista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.carga.ResumeLayout(false);
            this.carga.PerformLayout();
            this.fila.ResumeLayout(false);
            this.fila.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta lista;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProveedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemito;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImporte;
        private System.Windows.Forms.Label lblTituloLista;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta carga;
        private System.Windows.Forms.FlowLayoutPanel fila;
        private System.Windows.Forms.ComboBox cboTipo;
        private ERPyME.Presentacion.Controles.CampoTexto txtNumero;
        private ERPyME.Presentacion.Controles.BotonModerno btnCargar;
        private System.Windows.Forms.Label lblTituloCarga;
        private ERPyME.Presentacion.Controles.BotonModerno btnCerrar;
    }
}
