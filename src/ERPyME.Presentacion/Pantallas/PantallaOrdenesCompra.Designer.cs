namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaOrdenesCompra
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.barra = new System.Windows.Forms.Panel();
            this.izquierda = new System.Windows.Forms.FlowLayoutPanel();
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.derecha = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNueva = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnVer = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chips = new System.Windows.Forms.FlowLayoutPanel();
            this.chipTodas = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipBorradores = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipPendientes = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipAprobadas = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipEnviadas = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipRecibidasParcial = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipRecibidas = new ERPyME.Presentacion.Controles.BotonModerno();
            this.chipAnuladas = new ERPyME.Presentacion.Controles.BotonModerno();
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProveedor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmisor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecibido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.demora = new System.Windows.Forms.Timer(this.components);
            this.barra.SuspendLayout();
            this.izquierda.SuspendLayout();
            this.derecha.SuspendLayout();
            this.chips.SuspendLayout();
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
            this.izquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.izquierda.Location = new System.Drawing.Point(0, 0);
            this.izquierda.Name = "izquierda";
            this.izquierda.Size = new System.Drawing.Size(512, 52);
            this.izquierda.TabIndex = 0;
            this.izquierda.WrapContents = false;
            //
            // txtBuscar
            //
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.txtBuscar.Marcador = "Buscar por número o proveedor...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(320, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.btnNueva);
            this.derecha.Controls.Add(this.btnVer);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.derecha.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.derecha.Location = new System.Drawing.Point(512, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(520, 52);
            this.derecha.TabIndex = 1;
            this.derecha.WrapContents = false;
            //
            // btnNueva
            //
            this.btnNueva.Icono = "";
            this.btnNueva.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnNueva.Name = "btnNueva";
            this.btnNueva.Size = new System.Drawing.Size(141, 36);
            this.btnNueva.TabIndex = 0;
            this.btnNueva.Text = "Nueva orden";
            //
            // btnVer
            //
            this.btnVer.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnVer.Icono = "";
            this.btnVer.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnVer.Name = "btnVer";
            this.btnVer.Size = new System.Drawing.Size(125, 36);
            this.btnVer.TabIndex = 1;
            this.btnVer.Text = "Ver detalle";
            //
            // chips
            //
            this.chips.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.chips.Controls.Add(this.chipTodas);
            this.chips.Controls.Add(this.chipBorradores);
            this.chips.Controls.Add(this.chipPendientes);
            this.chips.Controls.Add(this.chipAprobadas);
            this.chips.Controls.Add(this.chipEnviadas);
            this.chips.Controls.Add(this.chipRecibidasParcial);
            this.chips.Controls.Add(this.chipRecibidas);
            this.chips.Controls.Add(this.chipAnuladas);
            this.chips.Dock = System.Windows.Forms.DockStyle.Top;
            this.chips.Location = new System.Drawing.Point(24, 70);
            this.chips.Name = "chips";
            this.chips.Size = new System.Drawing.Size(1032, 46);
            this.chips.TabIndex = 1;
            this.chips.WrapContents = false;
            //
            // chipTodas
            //
            this.chipTodas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipTodas.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipTodas.Name = "chipTodas";
            this.chipTodas.Size = new System.Drawing.Size(82, 32);
            this.chipTodas.TabIndex = 0;
            this.chipTodas.Text = "Todas  0";
            //
            // chipBorradores
            //
            this.chipBorradores.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipBorradores.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipBorradores.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipBorradores.Name = "chipBorradores";
            this.chipBorradores.Size = new System.Drawing.Size(114, 32);
            this.chipBorradores.TabIndex = 1;
            this.chipBorradores.Text = "Borradores  0";
            //
            // chipPendientes
            //
            this.chipPendientes.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipPendientes.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipPendientes.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipPendientes.Name = "chipPendientes";
            this.chipPendientes.Size = new System.Drawing.Size(114, 32);
            this.chipPendientes.TabIndex = 2;
            this.chipPendientes.Text = "Pendientes  0";
            //
            // chipAprobadas
            //
            this.chipAprobadas.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipAprobadas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipAprobadas.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipAprobadas.Name = "chipAprobadas";
            this.chipAprobadas.Size = new System.Drawing.Size(113, 32);
            this.chipAprobadas.TabIndex = 3;
            this.chipAprobadas.Text = "Aprobadas  0";
            //
            // chipEnviadas
            //
            this.chipEnviadas.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipEnviadas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipEnviadas.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipEnviadas.Name = "chipEnviadas";
            this.chipEnviadas.Size = new System.Drawing.Size(100, 32);
            this.chipEnviadas.TabIndex = 4;
            this.chipEnviadas.Text = "Enviadas  0";
            //
            // chipRecibidasParcial
            //
            this.chipRecibidasParcial.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipRecibidasParcial.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipRecibidasParcial.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipRecibidasParcial.Name = "chipRecibidasParcial";
            this.chipRecibidasParcial.Size = new System.Drawing.Size(146, 32);
            this.chipRecibidasParcial.TabIndex = 5;
            this.chipRecibidasParcial.Text = "Recibidas parcial  0";
            //
            // chipRecibidas
            //
            this.chipRecibidas.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipRecibidas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipRecibidas.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipRecibidas.Name = "chipRecibidas";
            this.chipRecibidas.Size = new System.Drawing.Size(103, 32);
            this.chipRecibidas.TabIndex = 6;
            this.chipRecibidas.Text = "Recibidas  0";
            //
            // chipAnuladas
            //
            this.chipAnuladas.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.chipAnuladas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chipAnuladas.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chipAnuladas.Name = "chipAnuladas";
            this.chipAnuladas.Size = new System.Drawing.Size(103, 32);
            this.chipAnuladas.TabIndex = 7;
            this.chipAnuladas.Text = "Anuladas  0";
            //
            // tarjeta
            //
            this.tarjeta.Controls.Add(this.grilla);
            this.tarjeta.Controls.Add(this.paginador);
            this.tarjeta.Controls.Add(this.lblResumen);
            this.tarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjeta.Location = new System.Drawing.Point(24, 116);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Padding = new System.Windows.Forms.Padding(12);
            this.tarjeta.Size = new System.Drawing.Size(1032, 580);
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
            this.colNumero,
            this.colFecha,
            this.colProveedor,
            this.colEmisor,
            this.colTotal,
            this.colEstado,
            this.colRecibido,
            this.colEntrega});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 12);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(1008, 526);
            this.grilla.TabIndex = 0;
            //
            // colNumero
            //
            this.colNumero.FillWeight = 9F;
            this.colNumero.HeaderText = "N°";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            this.colNumero.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 10F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colProveedor
            //
            this.colProveedor.FillWeight = 20F;
            this.colProveedor.HeaderText = "Proveedor";
            this.colProveedor.Name = "colProveedor";
            this.colProveedor.ReadOnly = true;
            this.colProveedor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEmisor
            //
            this.colEmisor.FillWeight = 11F;
            this.colEmisor.HeaderText = "Emitida por";
            this.colEmisor.Name = "colEmisor";
            this.colEmisor.ReadOnly = true;
            this.colEmisor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colTotal
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTotal.DefaultCellStyle = dataGridViewCellStyle1;
            this.colTotal.FillWeight = 13F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            this.colTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 15F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colRecibido
            //
            this.colRecibido.FillWeight = 12F;
            this.colRecibido.HeaderText = "Recibido";
            this.colRecibido.Name = "colRecibido";
            this.colRecibido.ReadOnly = true;
            this.colRecibido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // colEntrega
            //
            this.colEntrega.FillWeight = 15F;
            this.colEntrega.HeaderText = "Entrega esperada";
            this.colEntrega.Name = "colEntrega";
            this.colEntrega.ReadOnly = true;
            this.colEntrega.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblResumen.Location = new System.Drawing.Point(12, 538);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1008, 30);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // demora
            //
            this.demora.Interval = 300;
            //
            // PantallaOrdenesCompra
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.chips);
            this.Controls.Add(this.barra);
            this.Name = "PantallaOrdenesCompra";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.izquierda.ResumeLayout(false);
            this.izquierda.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.chips.ResumeLayout(false);
            this.chips.PerformLayout();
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
        private System.Windows.Forms.FlowLayoutPanel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnNueva;
        private ERPyME.Presentacion.Controles.BotonModerno btnVer;
        private System.Windows.Forms.FlowLayoutPanel chips;
        private ERPyME.Presentacion.Controles.BotonModerno chipTodas;
        private ERPyME.Presentacion.Controles.BotonModerno chipBorradores;
        private ERPyME.Presentacion.Controles.BotonModerno chipPendientes;
        private ERPyME.Presentacion.Controles.BotonModerno chipAprobadas;
        private ERPyME.Presentacion.Controles.BotonModerno chipEnviadas;
        private ERPyME.Presentacion.Controles.BotonModerno chipRecibidasParcial;
        private ERPyME.Presentacion.Controles.BotonModerno chipRecibidas;
        private ERPyME.Presentacion.Controles.BotonModerno chipAnuladas;
        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProveedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmisor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecibido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntrega;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Timer demora;
    }
}
