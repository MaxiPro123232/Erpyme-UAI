namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaCambiarClave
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
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblActual = new System.Windows.Forms.Label();
            this.txtActual = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNueva = new System.Windows.Forms.Label();
            this.txtNueva = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblRepetir = new System.Windows.Forms.Label();
            this.txtRepetir = new ERPyME.Presentacion.Controles.CampoTexto();
            this.btnAceptar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.tabla.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.tabla);
            this.Contenido.Size = new System.Drawing.Size(480, 216);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnAceptar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 296);
            this.Botonera.Size = new System.Drawing.Size(480, 64);
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Controls.Add(this.lblActual, 0, 0);
            this.tabla.Controls.Add(this.txtActual, 1, 0);
            this.tabla.Controls.Add(this.lblNueva, 0, 1);
            this.tabla.Controls.Add(this.txtNueva, 1, 1);
            this.tabla.Controls.Add(this.lblRepetir, 0, 2);
            this.tabla.Controls.Add(this.txtRepetir, 1, 2);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(24, 16);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 3;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tabla.Size = new System.Drawing.Size(432, 192);
            this.tabla.TabIndex = 0;
            //
            // lblActual
            //
            this.lblActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActual.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblActual.Name = "lblActual";
            this.lblActual.TabIndex = 10;
            this.lblActual.Text = "Clave actual";
            this.lblActual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtActual
            //
            this.txtActual.Clave = true;
            this.txtActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtActual.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtActual.Name = "txtActual";
            this.txtActual.TabIndex = 0;
            //
            // lblNueva
            //
            this.lblNueva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNueva.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNueva.Name = "lblNueva";
            this.lblNueva.TabIndex = 11;
            this.lblNueva.Text = "Clave nueva";
            this.lblNueva.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNueva
            //
            this.txtNueva.Clave = true;
            this.txtNueva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNueva.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtNueva.Name = "txtNueva";
            this.txtNueva.TabIndex = 1;
            //
            // lblRepetir
            //
            this.lblRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepetir.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRepetir.Name = "lblRepetir";
            this.lblRepetir.TabIndex = 12;
            this.lblRepetir.Text = "Repetir clave";
            this.lblRepetir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtRepetir
            //
            this.txtRepetir.Clave = true;
            this.txtRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRepetir.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtRepetir.Name = "txtRepetir";
            this.txtRepetir.TabIndex = 2;
            //
            // btnAceptar
            //
            this.btnAceptar.Icono = "";
            this.btnAceptar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(146, 36);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.Text = "Cambiar clave";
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
            // PantallaCambiarClave
            //
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(480, 360);
            this.Name = "PantallaCambiarClave";
            this.Subtitulo = "Mínimo 8 caracteres, con letras y números, distinta de la anterior";
            this.Text = "Cambiar mi clave";
            this.Titulo = "Cambiar mi clave";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblActual;
        private ERPyME.Presentacion.Controles.CampoTexto txtActual;
        private System.Windows.Forms.Label lblNueva;
        private ERPyME.Presentacion.Controles.CampoTexto txtNueva;
        private System.Windows.Forms.Label lblRepetir;
        private ERPyME.Presentacion.Controles.CampoTexto txtRepetir;
        private ERPyME.Presentacion.Controles.BotonModerno btnAceptar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
