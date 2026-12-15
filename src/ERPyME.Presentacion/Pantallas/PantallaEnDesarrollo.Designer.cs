namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaEnDesarrollo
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
            this.tarjeta = new ERPyME.Presentacion.Controles.Tarjeta();
            this.centro = new System.Windows.Forms.TableLayoutPanel();
            this.espacio = new System.Windows.Forms.Panel();
            this.lblIcono = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.tarjeta.SuspendLayout();
            this.centro.SuspendLayout();
            this.SuspendLayout();
            //
            // tarjeta
            //
            this.tarjeta.Controls.Add(this.centro);
            this.tarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjeta.Location = new System.Drawing.Point(24, 18);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Size = new System.Drawing.Size(1032, 678);
            this.tarjeta.TabIndex = 0;
            //
            // centro
            //
            this.centro.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.centro.ColumnCount = 1;
            this.centro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.centro.Controls.Add(this.espacio, 0, 0);
            this.centro.Controls.Add(this.lblIcono, 0, 1);
            this.centro.Controls.Add(this.lblTitulo, 0, 2);
            this.centro.Controls.Add(this.lblDetalle, 0, 3);
            this.centro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.centro.Location = new System.Drawing.Point(18, 18);
            this.centro.Name = "centro";
            this.centro.RowCount = 5;
            this.centro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.centro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.centro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.centro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centro.Size = new System.Drawing.Size(996, 642);
            this.centro.TabIndex = 0;
            //
            // espacio
            //
            this.espacio.Location = new System.Drawing.Point(3, 3);
            this.espacio.Name = "espacio";
            this.espacio.Size = new System.Drawing.Size(200, 100);
            this.espacio.TabIndex = 0;
            //
            // lblIcono
            //
            this.lblIcono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcono.Font = new System.Drawing.Font("Segoe MDL2 Assets", 30F);
            this.lblIcono.ForeColor = System.Drawing.Color.FromArgb(113, 153, 242);
            this.lblIcono.Location = new System.Drawing.Point(3, 231);
            this.lblIcono.Name = "lblIcono";
            this.lblIcono.Size = new System.Drawing.Size(990, 80);
            this.lblIcono.TabIndex = 1;
            this.lblIcono.Text = "";
            this.lblIcono.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitulo.Location = new System.Drawing.Point(3, 311);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(990, 40);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Módulo en desarrollo";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDetalle
            //
            this.lblDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetalle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDetalle.Location = new System.Drawing.Point(3, 351);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(990, 60);
            this.lblDetalle.TabIndex = 3;
            this.lblDetalle.Text = "Este módulo forma parte del plan de iteraciones del proyecto.";
            this.lblDetalle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // PantallaEnDesarrollo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tarjeta);
            this.Name = "PantallaEnDesarrollo";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.Size = new System.Drawing.Size(1080, 720);
            this.tarjeta.ResumeLayout(false);
            this.tarjeta.PerformLayout();
            this.centro.ResumeLayout(false);
            this.centro.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta tarjeta;
        private System.Windows.Forms.TableLayoutPanel centro;
        private System.Windows.Forms.Panel espacio;
        private System.Windows.Forms.Label lblIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDetalle;
    }
}
