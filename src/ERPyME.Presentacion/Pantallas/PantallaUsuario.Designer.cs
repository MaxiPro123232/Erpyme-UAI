namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaUsuario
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
            this.datos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblClave = new System.Windows.Forms.Label();
            this.txtClave = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblRepetir = new System.Windows.Forms.Label();
            this.txtRepetir = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.tGrupos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lstGrupos = new System.Windows.Forms.CheckedListBox();
            this.lblTituloGrupos = new System.Windows.Forms.Label();
            this.sepGrupos = new System.Windows.Forms.Panel();
            this.editorPermisos = new ERPyME.Presentacion.Controles.EditorPermisos();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.tGrupos.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.tGrupos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(1080, 556);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnGuardar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 536);
            this.Botonera.Size = new System.Drawing.Size(1080, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(712, 250);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 4;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.Controls.Add(this.lblUsuario, 0, 0);
            this.tabla.Controls.Add(this.txtUsuario, 1, 0);
            this.tabla.Controls.Add(this.lblEmail, 2, 0);
            this.tabla.Controls.Add(this.txtEmail, 3, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblApellido, 2, 1);
            this.tabla.Controls.Add(this.txtApellido, 3, 1);
            this.tabla.Controls.Add(this.lblClave, 0, 2);
            this.tabla.Controls.Add(this.txtClave, 1, 2);
            this.tabla.Controls.Add(this.lblRepetir, 2, 2);
            this.tabla.Controls.Add(this.txtRepetir, 3, 2);
            this.tabla.Controls.Add(this.chkActivo, 1, 3);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 5;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.Size = new System.Drawing.Size(676, 180);
            this.tabla.TabIndex = 0;
            //
            // lblUsuario
            //
            this.lblUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.TabIndex = 10;
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtUsuario
            //
            this.txtUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtUsuario.Marcador = "sin espacios";
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.TabIndex = 0;
            //
            // lblEmail
            //
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtEmail.Marcador = "correo@empresa.com";
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 1;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 12;
            this.lblNombre.Text = "Nombre";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNombre
            //
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 2;
            //
            // lblApellido
            //
            this.lblApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApellido.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.TabIndex = 13;
            this.lblApellido.Text = "Apellido";
            this.lblApellido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtApellido
            //
            this.txtApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApellido.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.TabIndex = 3;
            //
            // lblClave
            //
            this.lblClave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClave.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblClave.Name = "lblClave";
            this.lblClave.TabIndex = 14;
            this.lblClave.Text = "Clave";
            this.lblClave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtClave
            //
            this.txtClave.Clave = true;
            this.txtClave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtClave.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtClave.Marcador = "mínimo 6, letras y números";
            this.txtClave.Name = "txtClave";
            this.txtClave.TabIndex = 4;
            //
            // lblRepetir
            //
            this.lblRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepetir.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRepetir.Name = "lblRepetir";
            this.lblRepetir.TabIndex = 15;
            this.lblRepetir.Text = "Repetir clave";
            this.lblRepetir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtRepetir
            //
            this.txtRepetir.Clave = true;
            this.txtRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRepetir.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.txtRepetir.Marcador = "mínimo 6, letras y números";
            this.txtRepetir.Name = "txtRepetir";
            this.txtRepetir.TabIndex = 5;
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.TabIndex = 6;
            this.chkActivo.Text = "Usuario activo";
            this.chkActivo.UseVisualStyleBackColor = false;
            //
            // lblTituloDatos
            //
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloDatos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(676, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos del usuario";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 266);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(712, 12);
            this.separador.TabIndex = 1;
            //
            // tGrupos
            //
            this.tGrupos.Controls.Add(this.editorPermisos);
            this.tGrupos.Controls.Add(this.sepGrupos);
            this.tGrupos.Controls.Add(this.lstGrupos);
            this.tGrupos.Controls.Add(this.lblTituloGrupos);
            this.tGrupos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tGrupos.Location = new System.Drawing.Point(24, 278);
            this.tGrupos.Name = "tGrupos";
            this.tGrupos.Size = new System.Drawing.Size(1032, 370);
            this.tGrupos.TabIndex = 2;
            //
            // lstGrupos
            //
            this.lstGrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lstGrupos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstGrupos.CheckOnClick = true;
            this.lstGrupos.Dock = System.Windows.Forms.DockStyle.Left;
            this.lstGrupos.IntegralHeight = false;
            this.lstGrupos.Location = new System.Drawing.Point(18, 52);
            this.lstGrupos.Name = "lstGrupos";
            this.lstGrupos.Size = new System.Drawing.Size(210, 300);
            this.lstGrupos.TabIndex = 0;
            //
            // sepGrupos
            //
            this.sepGrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepGrupos.Dock = System.Windows.Forms.DockStyle.Left;
            this.sepGrupos.Location = new System.Drawing.Point(228, 52);
            this.sepGrupos.Name = "sepGrupos";
            this.sepGrupos.Size = new System.Drawing.Size(14, 300);
            this.sepGrupos.TabIndex = 2;
            //
            // editorPermisos
            //
            this.editorPermisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorPermisos.Location = new System.Drawing.Point(242, 52);
            this.editorPermisos.Name = "editorPermisos";
            this.editorPermisos.Size = new System.Drawing.Size(772, 300);
            this.editorPermisos.TabIndex = 3;
            //
            // lblTituloGrupos
            //
            this.lblTituloGrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloGrupos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloGrupos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloGrupos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloGrupos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloGrupos.Name = "lblTituloGrupos";
            this.lblTituloGrupos.Size = new System.Drawing.Size(676, 34);
            this.lblTituloGrupos.TabIndex = 1;
            this.lblTituloGrupos.Text = "Grupos y permisos";
            //
            // btnGuardar
            //
            this.btnGuardar.Icono = "";
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(111, 36);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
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
            // PantallaUsuario
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1080, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "PantallaUsuario";
            this.Subtitulo = "Datos de acceso y grupos del usuario";
            this.Text = "Nuevo usuario";
            this.Titulo = "Nuevo usuario";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.tGrupos.ResumeLayout(false);
            this.tGrupos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblUsuario;
        private ERPyME.Presentacion.Controles.CampoTexto txtUsuario;
        private System.Windows.Forms.Label lblEmail;
        private ERPyME.Presentacion.Controles.CampoTexto txtEmail;
        private System.Windows.Forms.Label lblNombre;
        private ERPyME.Presentacion.Controles.CampoTexto txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private ERPyME.Presentacion.Controles.CampoTexto txtApellido;
        private System.Windows.Forms.Label lblClave;
        private ERPyME.Presentacion.Controles.CampoTexto txtClave;
        private System.Windows.Forms.Label lblRepetir;
        private ERPyME.Presentacion.Controles.CampoTexto txtRepetir;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta tGrupos;
        private System.Windows.Forms.CheckedListBox lstGrupos;
        private System.Windows.Forms.Label lblTituloGrupos;
        private System.Windows.Forms.Panel sepGrupos;
        private ERPyME.Presentacion.Controles.EditorPermisos editorPermisos;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
