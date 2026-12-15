namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaGrupo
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
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new ERPyME.Presentacion.Controles.CampoTexto();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new ERPyME.Presentacion.Controles.CampoTexto();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.separador = new System.Windows.Forms.Panel();
            this.permisos = new ERPyME.Presentacion.Controles.Tarjeta();
            this.lstPermisos = new ERPyME.Presentacion.Controles.EditorPermisos();
            this.lblTituloPermisos = new System.Windows.Forms.Label();
            this.lstSubgrupos = new System.Windows.Forms.CheckedListBox();
            this.sepSubgrupos = new System.Windows.Forms.Panel();
            this.btnGuardar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.datos.SuspendLayout();
            this.tabla.SuspendLayout();
            this.permisos.SuspendLayout();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.permisos);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.datos);
            this.Contenido.Size = new System.Drawing.Size(1080, 576);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnGuardar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 576);
            this.Botonera.Size = new System.Drawing.Size(1080, 64);
            //
            // datos
            //
            this.datos.Controls.Add(this.tabla);
            this.datos.Controls.Add(this.lblTituloDatos);
            this.datos.Dock = System.Windows.Forms.DockStyle.Top;
            this.datos.Location = new System.Drawing.Point(24, 16);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(572, 238);
            this.datos.TabIndex = 0;
            //
            // tabla
            //
            this.tabla.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.Controls.Add(this.lblCodigo, 0, 0);
            this.tabla.Controls.Add(this.txtCodigo, 1, 0);
            this.tabla.Controls.Add(this.lblNombre, 0, 1);
            this.tabla.Controls.Add(this.txtNombre, 1, 1);
            this.tabla.Controls.Add(this.lblDescripcion, 0, 2);
            this.tabla.Controls.Add(this.txtDescripcion, 1, 2);
            this.tabla.Controls.Add(this.chkActivo, 1, 3);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Location = new System.Drawing.Point(18, 52);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 4;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tabla.Size = new System.Drawing.Size(536, 144);
            this.tabla.TabIndex = 0;
            //
            // lblCodigo
            //
            this.lblCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.TabIndex = 10;
            this.lblCodigo.Text = "Código";
            this.lblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCodigo
            //
            this.txtCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtCodigo.Marcador = "Ej.: CAJA";
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.TabIndex = 0;
            //
            // lblNombre
            //
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 11;
            this.lblNombre.Text = "Nombre";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtNombre
            //
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 1;
            //
            // lblDescripcion
            //
            this.lblDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.TabIndex = 12;
            this.lblDescripcion.Text = "Descripción";
            this.lblDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtDescripcion
            //
            this.txtDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.TabIndex = 2;
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.TabIndex = 3;
            this.chkActivo.Text = "Grupo activo";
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
            this.lblTituloDatos.Size = new System.Drawing.Size(536, 34);
            this.lblTituloDatos.TabIndex = 1;
            this.lblTituloDatos.Text = "Datos del grupo";
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 230);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(572, 12);
            this.separador.TabIndex = 1;
            //
            // permisos
            //
            this.permisos.Controls.Add(this.lstPermisos);
            this.permisos.Controls.Add(this.sepSubgrupos);
            this.permisos.Controls.Add(this.lstSubgrupos);
            this.permisos.Controls.Add(this.lblTituloPermisos);
            this.permisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.permisos.Location = new System.Drawing.Point(24, 242);
            this.permisos.Name = "permisos";
            this.permisos.Size = new System.Drawing.Size(1032, 400);
            this.permisos.TabIndex = 2;
            //
            // lstSubgrupos
            //
            this.lstSubgrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lstSubgrupos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstSubgrupos.CheckOnClick = true;
            this.lstSubgrupos.Dock = System.Windows.Forms.DockStyle.Left;
            this.lstSubgrupos.IntegralHeight = false;
            this.lstSubgrupos.Location = new System.Drawing.Point(18, 52);
            this.lstSubgrupos.Name = "lstSubgrupos";
            this.lstSubgrupos.Size = new System.Drawing.Size(210, 330);
            this.lstSubgrupos.TabIndex = 2;
            //
            // sepSubgrupos
            //
            this.sepSubgrupos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.sepSubgrupos.Dock = System.Windows.Forms.DockStyle.Left;
            this.sepSubgrupos.Location = new System.Drawing.Point(228, 52);
            this.sepSubgrupos.Name = "sepSubgrupos";
            this.sepSubgrupos.Size = new System.Drawing.Size(14, 330);
            this.sepSubgrupos.TabIndex = 3;
            //
            // lstPermisos
            //
            this.lstPermisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPermisos.Location = new System.Drawing.Point(18, 52);
            this.lstPermisos.Name = "lstPermisos";
            this.lstPermisos.Size = new System.Drawing.Size(772, 330);
            this.lstPermisos.TabIndex = 0;
            //
            // lblTituloPermisos
            //
            this.lblTituloPermisos.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.lblTituloPermisos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloPermisos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTituloPermisos.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTituloPermisos.Location = new System.Drawing.Point(18, 18);
            this.lblTituloPermisos.Name = "lblTituloPermisos";
            this.lblTituloPermisos.Size = new System.Drawing.Size(536, 34);
            this.lblTituloPermisos.TabIndex = 1;
            this.lblTituloPermisos.Text = "Permisos";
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
            // PantallaGrupo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1080, 720);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "PantallaGrupo";
            this.Subtitulo = "Los usuarios del grupo tendrán los permisos marcados";
            this.Text = "Nuevo grupo";
            this.Titulo = "Nuevo grupo";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.datos.ResumeLayout(false);
            this.datos.PerformLayout();
            this.tabla.ResumeLayout(false);
            this.tabla.PerformLayout();
            this.permisos.ResumeLayout(false);
            this.permisos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.Tarjeta datos;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private System.Windows.Forms.Label lblCodigo;
        private ERPyME.Presentacion.Controles.CampoTexto txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private ERPyME.Presentacion.Controles.CampoTexto txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private ERPyME.Presentacion.Controles.CampoTexto txtDescripcion;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta permisos;
        private ERPyME.Presentacion.Controles.EditorPermisos lstPermisos;
        private System.Windows.Forms.Label lblTituloPermisos;
        private System.Windows.Forms.CheckedListBox lstSubgrupos;
        private System.Windows.Forms.Panel sepSubgrupos;
        private ERPyME.Presentacion.Controles.BotonModerno btnGuardar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
