namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaInicio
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
            this.indicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indPendientes = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indPorRecibir = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indStock = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.indDeuda = new ERPyME.Presentacion.Controles.TarjetaIndicador();
            this.separador = new System.Windows.Forms.Panel();
            this.inferior = new System.Windows.Forms.TableLayoutPanel();
            this.actividad = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTituloActividad = new System.Windows.Forms.Label();
            this.accesos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lista = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNuevaOrden = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnRecepcion = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnPago = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnBajoMinimo = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblTituloAccesos = new System.Windows.Forms.Label();
            this.indicadores.SuspendLayout();
            this.inferior.SuspendLayout();
            this.actividad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.accesos.SuspendLayout();
            this.lista.SuspendLayout();
            this.SuspendLayout();
            //
            // indicadores
            //
            this.indicadores.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.indicadores.ColumnCount = 4;
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.Controls.Add(this.indPendientes, 0, 0);
            this.indicadores.Controls.Add(this.indPorRecibir, 1, 0);
            this.indicadores.Controls.Add(this.indStock, 2, 0);
            this.indicadores.Controls.Add(this.indDeuda, 3, 0);
            this.indicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.indicadores.Location = new System.Drawing.Point(24, 18);
            this.indicadores.Name = "indicadores";
            this.indicadores.RowCount = 1;
            this.indicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.indicadores.Size = new System.Drawing.Size(1032, 122);
            this.indicadores.TabIndex = 0;
            //
            // indPendientes
            //
            this.indPendientes.ColorAcento = System.Drawing.Color.FromArgb(217, 119, 6);
            this.indPendientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indPendientes.Icono = "";
            this.indPendientes.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.indPendientes.Name = "indPendientes";
            this.indPendientes.TabIndex = 0;
            this.indPendientes.Titulo = "Pendientes de aprobación";
            //
            // indPorRecibir
            //
            this.indPorRecibir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indPorRecibir.Icono = "";
            this.indPorRecibir.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.indPorRecibir.Name = "indPorRecibir";
            this.indPorRecibir.TabIndex = 1;
            this.indPorRecibir.Titulo = "Órdenes por recibir";
            //
            // indStock
            //
            this.indStock.ColorAcento = System.Drawing.Color.FromArgb(220, 38, 38);
            this.indStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indStock.Icono = "";
            this.indStock.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.indStock.Name = "indStock";
            this.indStock.TabIndex = 2;
            this.indStock.Titulo = "Bajo stock mínimo";
            //
            // indDeuda
            //
            this.indDeuda.ColorAcento = System.Drawing.Color.FromArgb(124, 58, 237);
            this.indDeuda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indDeuda.Icono = "";
            this.indDeuda.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.indDeuda.Name = "indDeuda";
            this.indDeuda.TabIndex = 3;
            this.indDeuda.Titulo = "Deuda con proveedores";
            //
            // separador
            //
            this.separador.BackColor = System.Drawing.Color.Transparent;
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 140);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(1032, 16);
            this.separador.TabIndex = 1;
            //
            // inferior
            //
            this.inferior.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.inferior.ColumnCount = 2;
            this.inferior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.inferior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.inferior.Controls.Add(this.actividad, 0, 0);
            this.inferior.Controls.Add(this.accesos, 1, 0);
            this.inferior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inferior.Location = new System.Drawing.Point(24, 156);
            this.inferior.Name = "inferior";
            this.inferior.RowCount = 1;
            this.inferior.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inferior.Size = new System.Drawing.Size(1032, 540);
            this.inferior.TabIndex = 2;
            //
            // actividad
            //
            this.actividad.Controls.Add(this.grilla);
            this.actividad.Controls.Add(this.lblTituloActividad);
            this.actividad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actividad.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.actividad.Name = "actividad";
            this.actividad.Size = new System.Drawing.Size(693, 540);
            this.actividad.TabIndex = 0;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFecha,
            this.colUsuario,
            this.colAccion,
            this.colDetalle});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 52);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(657, 470);
            this.grilla.TabIndex = 0;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 22F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            //
            // colUsuario
            //
            this.colUsuario.FillWeight = 18F;
            this.colUsuario.HeaderText = "Usuario";
            this.colUsuario.Name = "colUsuario";
            this.colUsuario.ReadOnly = true;
            //
            // colAccion
            //
            this.colAccion.FillWeight = 28F;
            this.colAccion.HeaderText = "Acción";
            this.colAccion.Name = "colAccion";
            this.colAccion.ReadOnly = true;
            //
            // colDetalle
            //
            this.colDetalle.FillWeight = 45F;
            this.colDetalle.HeaderText = "Detalle";
            this.colDetalle.Name = "colDetalle";
            this.colDetalle.ReadOnly = true;
            //
            // lblTituloActividad
            //
            this.lblTituloActividad.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloActividad.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloActividad.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloActividad.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloActividad.Location = new System.Drawing.Point(18, 18);
            this.lblTituloActividad.Name = "lblTituloActividad";
            this.lblTituloActividad.Size = new System.Drawing.Size(657, 34);
            this.lblTituloActividad.TabIndex = 1;
            this.lblTituloActividad.Text = "Actividad reciente";
            //
            // accesos
            //
            this.accesos.Controls.Add(this.lista);
            this.accesos.Controls.Add(this.lblTituloAccesos);
            this.accesos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accesos.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.accesos.Name = "accesos";
            this.accesos.Size = new System.Drawing.Size(322, 540);
            this.accesos.TabIndex = 1;
            //
            // lista
            //
            this.lista.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lista.Controls.Add(this.btnNuevaOrden);
            this.lista.Controls.Add(this.btnRecepcion);
            this.lista.Controls.Add(this.btnPago);
            this.lista.Controls.Add(this.btnBajoMinimo);
            this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lista.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.lista.Location = new System.Drawing.Point(18, 52);
            this.lista.Name = "lista";
            this.lista.Size = new System.Drawing.Size(286, 470);
            this.lista.TabIndex = 0;
            this.lista.WrapContents = false;
            //
            // btnNuevaOrden
            //
            this.btnNuevaOrden.Icono = "";
            this.btnNuevaOrden.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnNuevaOrden.Name = "btnNuevaOrden";
            this.btnNuevaOrden.Size = new System.Drawing.Size(260, 42);
            this.btnNuevaOrden.TabIndex = 0;
            this.btnNuevaOrden.Text = "Nueva orden de compra";
            //
            // btnRecepcion
            //
            this.btnRecepcion.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnRecepcion.Icono = "";
            this.btnRecepcion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnRecepcion.Name = "btnRecepcion";
            this.btnRecepcion.Size = new System.Drawing.Size(260, 42);
            this.btnRecepcion.TabIndex = 1;
            this.btnRecepcion.Text = "Registrar recepción";
            //
            // btnPago
            //
            this.btnPago.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnPago.Icono = "";
            this.btnPago.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnPago.Name = "btnPago";
            this.btnPago.Size = new System.Drawing.Size(260, 42);
            this.btnPago.TabIndex = 2;
            this.btnPago.Text = "Registrar pago a proveedor";
            //
            // btnBajoMinimo
            //
            this.btnBajoMinimo.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnBajoMinimo.Icono = "";
            this.btnBajoMinimo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnBajoMinimo.Name = "btnBajoMinimo";
            this.btnBajoMinimo.Size = new System.Drawing.Size(260, 42);
            this.btnBajoMinimo.TabIndex = 3;
            this.btnBajoMinimo.Text = "Ver productos bajo mínimo";
            //
            // lblTituloAccesos
            //
            this.lblTituloAccesos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloAccesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloAccesos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloAccesos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloAccesos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloAccesos.Name = "lblTituloAccesos";
            this.lblTituloAccesos.Size = new System.Drawing.Size(286, 34);
            this.lblTituloAccesos.TabIndex = 1;
            this.lblTituloAccesos.Text = "Accesos rápidos";
            //
            // PantallaInicio
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.inferior);
            this.Controls.Add(this.separador);
            this.Controls.Add(this.indicadores);
            this.Name = "PantallaInicio";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.indicadores.ResumeLayout(false);
            this.indicadores.PerformLayout();
            this.inferior.ResumeLayout(false);
            this.inferior.PerformLayout();
            this.actividad.ResumeLayout(false);
            this.actividad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.accesos.ResumeLayout(false);
            this.accesos.PerformLayout();
            this.lista.ResumeLayout(false);
            this.lista.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel indicadores;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indPendientes;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indPorRecibir;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indStock;
        private ERPyME.Presentacion.Controles.TarjetaIndicador indDeuda;
        private System.Windows.Forms.Panel separador;
        private System.Windows.Forms.TableLayoutPanel inferior;
        private ERPyME.Presentacion.Controles.Tarjeta actividad;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetalle;
        private System.Windows.Forms.Label lblTituloActividad;
        private ERPyME.Presentacion.Controles.Tarjeta accesos;
        private System.Windows.Forms.FlowLayoutPanel lista;
        private ERPyME.Presentacion.Controles.BotonModerno btnNuevaOrden;
        private ERPyME.Presentacion.Controles.BotonModerno btnRecepcion;
        private ERPyME.Presentacion.Controles.BotonModerno btnPago;
        private ERPyME.Presentacion.Controles.BotonModerno btnBajoMinimo;
        private System.Windows.Forms.Label lblTituloAccesos;
    }
}
