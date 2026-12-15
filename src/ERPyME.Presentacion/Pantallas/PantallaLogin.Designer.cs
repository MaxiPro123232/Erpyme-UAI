namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaLogin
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
            this.lateral = new ERPyME.Presentacion.Controles.PanelMarca();
            this.derecha = new System.Windows.Forms.Panel();
            this.btnIngresar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.lblError = new System.Windows.Forms.Label();
            this.txtClave = new ERPyME.Presentacion.Controles.CampoTexto();
            this.sepClave = new System.Windows.Forms.Panel();
            this.lblClave = new System.Windows.Forms.Label();
            this.txtUsuario = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.derecha.SuspendLayout();
            this.SuspendLayout();
            //
            // lateral
            //
            this.lateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.lateral.Location = new System.Drawing.Point(0, 0);
            this.lateral.Name = "lateral";
            this.lateral.Size = new System.Drawing.Size(380, 540);
            this.lateral.TabIndex = 1;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.derecha.Controls.Add(this.btnIngresar);
            this.derecha.Controls.Add(this.lblError);
            this.derecha.Controls.Add(this.txtClave);
            this.derecha.Controls.Add(this.sepClave);
            this.derecha.Controls.Add(this.lblClave);
            this.derecha.Controls.Add(this.txtUsuario);
            this.derecha.Controls.Add(this.lblUsuario);
            this.derecha.Controls.Add(this.lblSubtitulo);
            this.derecha.Controls.Add(this.lblTitulo);
            this.derecha.Controls.Add(this.lblAyuda);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.derecha.Location = new System.Drawing.Point(380, 0);
            this.derecha.Name = "derecha";
            this.derecha.Padding = new System.Windows.Forms.Padding(64, 70, 64, 30);
            this.derecha.Size = new System.Drawing.Size(500, 540);
            this.derecha.TabIndex = 0;
            //
            // btnIngresar
            //
            this.btnIngresar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnIngresar.Location = new System.Drawing.Point(64, 326);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(372, 42);
            this.btnIngresar.TabIndex = 2;
            this.btnIngresar.Text = "Ingresar";
            //
            // lblError
            //
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(64, 292);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(372, 34);
            this.lblError.TabIndex = 9;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtClave
            //
            this.txtClave.Clave = true;
            this.txtClave.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtClave.Location = new System.Drawing.Point(64, 256);
            this.txtClave.Marcador = "••••••••";
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new System.Drawing.Size(372, 36);
            this.txtClave.TabIndex = 1;
            //
            // sepClave
            //
            this.sepClave.Dock = System.Windows.Forms.DockStyle.Top;
            this.sepClave.Location = new System.Drawing.Point(64, 252);
            this.sepClave.Name = "sepClave";
            this.sepClave.Size = new System.Drawing.Size(372, 4);
            this.sepClave.TabIndex = 8;
            //
            // lblClave
            //
            this.lblClave.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblClave.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblClave.Location = new System.Drawing.Point(64, 216);
            this.lblClave.Name = "lblClave";
            this.lblClave.Size = new System.Drawing.Size(372, 36);
            this.lblClave.TabIndex = 7;
            this.lblClave.Text = "Clave";
            this.lblClave.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // txtUsuario
            //
            this.txtUsuario.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtUsuario.Location = new System.Drawing.Point(64, 180);
            this.txtUsuario.Marcador = "Tu nombre de usuario";
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(372, 36);
            this.txtUsuario.TabIndex = 0;
            //
            // lblUsuario
            //
            this.lblUsuario.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblUsuario.Location = new System.Drawing.Point(64, 154);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(372, 26);
            this.lblUsuario.TabIndex = 6;
            this.lblUsuario.Text = "Usuario";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSubtitulo.Location = new System.Drawing.Point(64, 114);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(372, 40);
            this.lblSubtitulo.TabIndex = 5;
            this.lblSubtitulo.Text = "Ingresá con tu usuario para continuar.";
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitulo.Location = new System.Drawing.Point(64, 70);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(372, 44);
            this.lblTitulo.TabIndex = 4;
            this.lblTitulo.Text = "Iniciar sesión";
            //
            // lblAyuda
            //
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAyuda.Location = new System.Drawing.Point(64, 470);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(372, 40);
            this.lblAyuda.TabIndex = 3;
            this.lblAyuda.Text = "¿Olvidaste tu clave? Pedile al administrador del sistema que te asigne una nueva.";
            //
            // PantallaLogin
            //
            this.AcceptButton = this.btnIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.ClientSize = new System.Drawing.Size(880, 540);
            this.Controls.Add(this.derecha);
            this.Controls.Add(this.lateral);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PantallaLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ERPyME - Iniciar sesión";
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.PanelMarca lateral;
        private System.Windows.Forms.Panel derecha;
        private ERPyME.Presentacion.Controles.BotonModerno btnIngresar;
        private System.Windows.Forms.Label lblError;
        private ERPyME.Presentacion.Controles.CampoTexto txtClave;
        private System.Windows.Forms.Panel sepClave;
        private System.Windows.Forms.Label lblClave;
        private ERPyME.Presentacion.Controles.CampoTexto txtUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAyuda;
    }
}
