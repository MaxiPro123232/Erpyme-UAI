namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaDetalleVenta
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
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblFormaTitulo = new System.Windows.Forms.Label();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.lblPagadoTitulo = new System.Windows.Forms.Label();
            this.lblPendienteTitulo = new System.Windows.Forms.Label();
            this.lblForma = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPagado = new System.Windows.Forms.Label();
            this.lblPendiente = new System.Windows.Forms.Label();
            this.lblFiscal = new System.Windows.Forms.Label();
            this.lblVendedor = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.items = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTituloItems = new System.Windows.Forms.Label();
            this.btnCerrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnAnular = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.items.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.items);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(820, 504);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnCerrar);
            this.Botonera.Controls.Add(this.btnAnular);
            this.Botonera.Location = new System.Drawing.Point(0, 584);
            this.Botonera.Size = new System.Drawing.Size(820, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblVendedor);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(772, 158);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabla.Controls.Add(this.lblFormaTitulo, 0, 0);
            this.tabla.Controls.Add(this.lblTotalTitulo, 1, 0);
            this.tabla.Controls.Add(this.lblPagadoTitulo, 2, 0);
            this.tabla.Controls.Add(this.lblPendienteTitulo, 3, 0);
            this.tabla.Controls.Add(this.lblForma, 0, 1);
            this.tabla.Controls.Add(this.lblTotal, 1, 1);
            this.tabla.Controls.Add(this.lblPagado, 2, 1);
            this.tabla.Controls.Add(this.lblPendiente, 3, 1);
            this.tabla.Controls.Add(this.lblFiscal, 0, 2);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 3;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tabla.Size = new System.Drawing.Size(736, 88);
            this.tabla.TabIndex = 0;
            //
            // lblFormaTitulo
            //
            this.lblFormaTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblFormaTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFormaTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFormaTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFormaTitulo.Name = "lblFormaTitulo";
            this.lblFormaTitulo.TabIndex = 0;
            this.lblFormaTitulo.Text = "Forma de pago";
            //
            // lblTotalTitulo
            //
            this.lblTotalTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTotalTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.TabIndex = 1;
            this.lblTotalTitulo.Text = "Total";
            //
            // lblPagadoTitulo
            //
            this.lblPagadoTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblPagadoTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPagadoTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPagadoTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPagadoTitulo.Name = "lblPagadoTitulo";
            this.lblPagadoTitulo.TabIndex = 2;
            this.lblPagadoTitulo.Text = "Pagado";
            //
            // lblPendienteTitulo
            //
            this.lblPendienteTitulo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblPendienteTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPendienteTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPendienteTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPendienteTitulo.Name = "lblPendienteTitulo";
            this.lblPendienteTitulo.TabIndex = 3;
            this.lblPendienteTitulo.Text = "Pendiente";
            //
            // lblForma
            //
            this.lblForma.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblForma.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblForma.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblForma.Name = "lblForma";
            this.lblForma.TabIndex = 4;
            this.lblForma.Text = "Contado";
            //
            // lblTotal
            //
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "$ 0,00";
            //
            // lblPagado
            //
            this.lblPagado.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblPagado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPagado.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblPagado.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblPagado.Name = "lblPagado";
            this.lblPagado.TabIndex = 6;
            this.lblPagado.Text = "$ 0,00";
            //
            // lblPendiente
            //
            this.lblPendiente.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblPendiente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPendiente.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblPendiente.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblPendiente.Name = "lblPendiente";
            this.lblPendiente.TabIndex = 7;
            this.lblPendiente.Text = "$ 0,00";
            //
            // lblFiscal
            //
            this.lblFiscal.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.SetColumnSpan(this.lblFiscal, 4);
            this.lblFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFiscal.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFiscal.Name = "lblFiscal";
            this.lblFiscal.TabIndex = 8;
            this.lblFiscal.Text = "Factura B";
            this.lblFiscal.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // lblVendedor
            //
            this.lblVendedor.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblVendedor.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVendedor.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblVendedor.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblVendedor.Location = new System.Drawing.Point(18, 18);
            this.lblVendedor.Name = "lblVendedor";
            this.lblVendedor.Size = new System.Drawing.Size(736, 34);
            this.lblVendedor.TabIndex = 1;
            this.lblVendedor.Text = "Vendedor: Nombre y apellido";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 126);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(772, 12);
            this.separador.TabIndex = 1;
            //
            // items
            //
            this.items.Controls.Add(this.grilla);
            this.items.Controls.Add(this.lblTituloItems);
            this.items.Dock = System.Windows.Forms.DockStyle.Fill;
            this.items.Location = new System.Drawing.Point(24, 138);
            this.items.Name = "items";
            this.items.Size = new System.Drawing.Size(772, 310);
            this.items.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(18, 52);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(736, 240);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 12F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 40F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCantidad
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCantidad.DefaultCellStyle = dataGridViewCellStyle1;
            this.colCantidad.FillWeight = 12F;
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            this.colCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colPrecio
            //
            this.colPrecio.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrecio.FillWeight = 16F;
            this.colPrecio.HeaderText = "Precio unit.";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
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
            // lblTituloItems
            //
            this.lblTituloItems.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloItems.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloItems.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloItems.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloItems.Location = new System.Drawing.Point(18, 18);
            this.lblTituloItems.Name = "lblTituloItems";
            this.lblTituloItems.Size = new System.Drawing.Size(736, 34);
            this.lblTituloItems.TabIndex = 1;
            this.lblTituloItems.Text = "Productos";
            //
            // btnCerrar
            //
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Secundario;
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(77, 36);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "Cerrar";
            //
            // btnAnular
            //
            this.btnAnular.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Peligro;
            this.btnAnular.Icono = "";
            this.btnAnular.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(140, 36);
            this.btnAnular.TabIndex = 1;
            this.btnAnular.Text = "Anular venta";
            //
            // PantallaDetalleVenta
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(820, 648);
            this.Name = "PantallaDetalleVenta";
            this.Text = "Venta";
            this.Titulo = "Venta";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.items.ResumeLayout(false);
            this.items.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblFormaTitulo;
        private System.Windows.Forms.Label lblTotalTitulo;
        private System.Windows.Forms.Label lblPagadoTitulo;
        private System.Windows.Forms.Label lblPendienteTitulo;
        private System.Windows.Forms.Label lblForma;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPagado;
        private System.Windows.Forms.Label lblPendiente;
        private System.Windows.Forms.Label lblVendedor;
        private System.Windows.Forms.Label lblFiscal;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta items;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblTituloItems;
        private ERPyME.Presentacion.Controles.BotonModerno btnCerrar;
        private ERPyME.Presentacion.Controles.BotonModerno btnAnular;
    }
}
