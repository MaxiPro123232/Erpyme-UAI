namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaCobroCliente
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
            this.tarjetaSaldo = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.lblSaldoTitulo = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblImporte = new System.Windows.Forms.Label();
            this.importe = new System.Windows.Forms.Panel();
            this.txtImporte = new ERPyME.Presentacion.Controles.CampoTexto();
            this.btnTotal = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblForma = new System.Windows.Forms.Label();
            this.cboForma = new System.Windows.Forms.ComboBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnRegistrar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.tarjetaSaldo.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.importe.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.tarjetaSaldo);
            this.Contenido.Size = new System.Drawing.Size(600, 376);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnRegistrar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 456);
            this.Botonera.Size = new System.Drawing.Size(600, 64);
            //
            // tarjetaSaldo
            //
            this.tarjetaSaldo.BackColor = System.Drawing.Color.FromArgb(231, 245, 236);
            this.tarjetaSaldo.ColorBorde = System.Drawing.Color.FromArgb(185, 227, 200);
            this.tarjetaSaldo.Controls.Add(this.lblSaldo);
            this.tarjetaSaldo.Controls.Add(this.lblSaldoTitulo);
            this.tarjetaSaldo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaSaldo.Location = new System.Drawing.Point(24, 16);
            this.tarjetaSaldo.Name = "tarjetaSaldo";
            this.tarjetaSaldo.Size = new System.Drawing.Size(552, 84);
            this.tarjetaSaldo.TabIndex = 0;
            //
            // lblSaldo
            //
            this.lblSaldo.BackColor = System.Drawing.Color.FromArgb(231, 245, 236);
            this.lblSaldo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI Semibold", 19F);
            this.lblSaldo.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblSaldo.Location = new System.Drawing.Point(18, 36);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(516, 30);
            this.lblSaldo.TabIndex = 0;
            this.lblSaldo.Text = "$ 0,00";
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSaldoTitulo
            //
            this.lblSaldoTitulo.BackColor = System.Drawing.Color.FromArgb(231, 245, 236);
            this.lblSaldoTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSaldoTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSaldoTitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSaldoTitulo.Location = new System.Drawing.Point(18, 18);
            this.lblSaldoTitulo.Name = "lblSaldoTitulo";
            this.lblSaldoTitulo.Size = new System.Drawing.Size(516, 18);
            this.lblSaldoTitulo.TabIndex = 1;
            this.lblSaldoTitulo.Text = "Saldo a cobrar";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 100);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(552, 12);
            this.separador.TabIndex = 1;
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datos.Location = new System.Drawing.Point(24, 112);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(552, 256);
            this.datos.TabIndex = 2;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Controls.Add(this.lblFecha, 0, 0);
            this.tabla.Controls.Add(this.dtpFecha, 1, 0);
            this.tabla.Controls.Add(this.lblImporte, 0, 1);
            this.tabla.Controls.Add(this.importe, 1, 1);
            this.tabla.Controls.Add(this.lblForma, 0, 2);
            this.tabla.Controls.Add(this.cboForma, 1, 2);
            this.tabla.Controls.Add(this.lblObservaciones, 0, 3);
            this.tabla.Controls.Add(this.txtObservaciones, 1, 3);
            this.tabla.Controls.Add(this.lblResultado, 0, 4);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 18);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 5;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.Size = new System.Drawing.Size(516, 220);
            this.tabla.TabIndex = 0;
            //
            // lblFecha
            //
            this.lblFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.TabIndex = 10;
            this.lblFecha.Text = "Fecha";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpFecha
            //
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Left;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(160, 25);
            this.dtpFecha.TabIndex = 0;
            //
            // lblImporte
            //
            this.lblImporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblImporte.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.TabIndex = 11;
            this.lblImporte.Text = "Importe";
            this.lblImporte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // importe
            //
            this.importe.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.importe.Controls.Add(this.txtImporte);
            this.importe.Controls.Add(this.btnTotal);
            this.importe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.importe.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.importe.Name = "importe";
            this.importe.Size = new System.Drawing.Size(376, 36);
            this.importe.TabIndex = 1;
            //
            // txtImporte
            //
            this.txtImporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtImporte.Location = new System.Drawing.Point(0, 0);
            this.txtImporte.Marcador = "0,00";
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(266, 36);
            this.txtImporte.TabIndex = 0;
            //
            // btnTotal
            //
            this.btnTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnTotal.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Fantasma;
            this.btnTotal.Location = new System.Drawing.Point(266, 0);
            this.btnTotal.Name = "btnTotal";
            this.btnTotal.Size = new System.Drawing.Size(110, 36);
            this.btnTotal.TabIndex = 1;
            this.btnTotal.Text = "Cobrar total";
            //
            // lblForma
            //
            this.lblForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblForma.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblForma.Name = "lblForma";
            this.lblForma.TabIndex = 12;
            this.lblForma.Text = "Forma de cobro";
            this.lblForma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboForma
            //
            this.cboForma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboForma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboForma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboForma.Items.AddRange(new object[] {
            "Efectivo",
            "Transferencia",
            "Cheque",
            "Tarjeta de débito"});
            this.cboForma.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboForma.Name = "cboForma";
            this.cboForma.TabIndex = 2;
            //
            // lblObservaciones
            //
            this.lblObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblObservaciones.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.TabIndex = 13;
            this.lblObservaciones.Text = "Observaciones";
            this.lblObservaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtObservaciones
            //
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtObservaciones.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtObservaciones.Marcador = "Ej.: recibo 0001-00000123";
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.TabIndex = 3;
            //
            // lblResultado
            //
            this.lblResultado.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.SetColumnSpan(this.lblResultado, 2);
            this.lblResultado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblResultado.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.TabIndex = 14;
            this.lblResultado.Text = "Ingresá el importe cobrado.";
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnRegistrar
            //
            this.btnRegistrar.Estilo = ERPyME.Presentacion.Controles.EstiloBoton.Exito;
            this.btnRegistrar.Icono = "";
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(155, 36);
            this.btnRegistrar.TabIndex = 0;
            this.btnRegistrar.Text = "Registrar cobro";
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
            // PantallaCobroCliente
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(600, 520);
            this.Name = "PantallaCobroCliente";
            this.Subtitulo = "Nombre del cliente";
            this.Text = "Registrar cobro";
            this.Titulo = "Registrar cobro";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.tarjetaSaldo.ResumeLayout(false);
            this.tarjetaSaldo.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.importe.ResumeLayout(false);
            this.importe.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta tarjetaSaldo;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Label lblSaldoTitulo;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Panel importe;
        private ERPyME.Presentacion.Controles.CampoTexto txtImporte;
        private ERPyME.Presentacion.Controles.BotonModerno btnTotal;
        private System.Windows.Forms.Label lblForma;
        private System.Windows.Forms.ComboBox cboForma;
        private System.Windows.Forms.Label lblObservaciones;
        private ERPyME.Presentacion.Controles.CampoTexto txtObservaciones;
        private System.Windows.Forms.Label lblResultado;
        private ERPyME.Presentacion.Controles.BotonModerno btnRegistrar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
