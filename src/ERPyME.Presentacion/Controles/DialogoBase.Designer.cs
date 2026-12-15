namespace ERPyME.Presentacion.Controles
{
    partial class DialogoBase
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
            this.Contenido = new System.Windows.Forms.Panel();
            this.linea = new System.Windows.Forms.Panel();
            this.encabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lineaInferior = new System.Windows.Forms.Panel();
            this.Botonera = new System.Windows.Forms.FlowLayoutPanel();
            this.encabezado.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.Contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Contenido.Location = new System.Drawing.Point(0, 79);
            this.Contenido.Name = "Contenido";
            this.Contenido.Padding = new System.Windows.Forms.Padding(24, 16, 24, 8);
            this.Contenido.Size = new System.Drawing.Size(600, 256);
            this.Contenido.TabIndex = 0;
            //
            // linea
            //
            this.linea.BackColor = System.Drawing.Color.FromArgb(223, 228, 236);
            this.linea.Dock = System.Windows.Forms.DockStyle.Top;
            this.linea.Location = new System.Drawing.Point(0, 78);
            this.linea.Name = "linea";
            this.linea.Size = new System.Drawing.Size(600, 1);
            this.linea.TabIndex = 1;
            //
            // encabezado
            //
            this.encabezado.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.encabezado.Controls.Add(this.lblSubtitulo);
            this.encabezado.Controls.Add(this.lblTitulo);
            this.encabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.encabezado.Location = new System.Drawing.Point(0, 0);
            this.encabezado.Name = "encabezado";
            this.encabezado.Padding = new System.Windows.Forms.Padding(24, 14, 24, 0);
            this.encabezado.Size = new System.Drawing.Size(600, 78);
            this.encabezado.TabIndex = 2;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 46);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(552, 22);
            this.lblSubtitulo.TabIndex = 1;
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitulo.Location = new System.Drawing.Point(24, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(552, 32);
            this.lblTitulo.TabIndex = 0;
            //
            // lineaInferior
            //
            this.lineaInferior.BackColor = System.Drawing.Color.FromArgb(223, 228, 236);
            this.lineaInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lineaInferior.Location = new System.Drawing.Point(0, 335);
            this.lineaInferior.Name = "lineaInferior";
            this.lineaInferior.Size = new System.Drawing.Size(600, 1);
            this.lineaInferior.TabIndex = 3;
            //
            // Botonera
            //
            this.Botonera.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.Botonera.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Botonera.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.Botonera.Location = new System.Drawing.Point(0, 336);
            this.Botonera.Name = "Botonera";
            this.Botonera.Padding = new System.Windows.Forms.Padding(18, 14, 18, 0);
            this.Botonera.Size = new System.Drawing.Size(600, 64);
            this.Botonera.TabIndex = 4;
            //
            // DialogoBase
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.Contenido);
            this.Controls.Add(this.linea);
            this.Controls.Add(this.encabezado);
            this.Controls.Add(this.lineaInferior);
            this.Controls.Add(this.Botonera);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DialogoBase";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ERPyME";
            this.encabezado.ResumeLayout(false);
            this.encabezado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel linea;
        private System.Windows.Forms.Panel encabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel lineaInferior;
        /// <summary>Área donde cada diálogo agrega sus controles.</summary>
        public System.Windows.Forms.Panel Contenido;
        /// <summary>Barra inferior de botones (se ordenan de derecha a izquierda).</summary>
        public System.Windows.Forms.FlowLayoutPanel Botonera;
    }
}
