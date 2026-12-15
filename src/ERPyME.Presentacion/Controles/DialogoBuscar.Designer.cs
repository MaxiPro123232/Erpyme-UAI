namespace ERPyME.Presentacion.Controles
{
    partial class DialogoBuscar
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
            this.txtBuscar = new ERPyME.Presentacion.Controles.CampoTexto();
            this.separador = new System.Windows.Forms.Panel();
            this.lista = new ERPyME.Presentacion.Controles.Tarjeta();
            this.grilla = new ERPyME.Presentacion.Controles.Grilla();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDato1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDato2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDato3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paginador = new ERPyME.Presentacion.Controles.Paginador();
            this.btnSeleccionar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.btnCancelar = new ERPyME.Presentacion.Controles.BotonModerno();
            this.Contenido.SuspendLayout();
            this.Botonera.SuspendLayout();
            this.lista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.SuspendLayout();
            //
            // Contenido
            //
            this.Contenido.Controls.Add(this.lista);
            this.Contenido.Controls.Add(this.separador);
            this.Contenido.Controls.Add(this.txtBuscar);
            this.Contenido.Size = new System.Drawing.Size(820, 476);
            //
            // Botonera
            //
            this.Botonera.Controls.Add(this.btnSeleccionar);
            this.Botonera.Controls.Add(this.btnCancelar);
            this.Botonera.Location = new System.Drawing.Point(0, 556);
            this.Botonera.Size = new System.Drawing.Size(820, 64);
            //
            // txtBuscar
            //
            this.txtBuscar.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBuscar.Location = new System.Drawing.Point(24, 16);
            this.txtBuscar.Marcador = "Escribí el código o el nombre...";
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(772, 36);
            this.txtBuscar.TabIndex = 0;
            //
            // separador
            //
            this.separador.Dock = System.Windows.Forms.DockStyle.Top;
            this.separador.Location = new System.Drawing.Point(24, 52);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(772, 10);
            this.separador.TabIndex = 1;
            //
            // lista
            //
            this.lista.Controls.Add(this.grilla);
            this.lista.Controls.Add(this.paginador);
            this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lista.Location = new System.Drawing.Point(24, 62);
            this.lista.Name = "lista";
            this.lista.Padding = new System.Windows.Forms.Padding(12);
            this.lista.Size = new System.Drawing.Size(772, 406);
            this.lista.TabIndex = 2;
            //
            // grilla
            //
            this.grilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colDato1,
            this.colDato2,
            this.colDato3});
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Location = new System.Drawing.Point(12, 12);
            this.grilla.Name = "grilla";
            this.grilla.ReadOnly = true;
            this.grilla.Size = new System.Drawing.Size(748, 340);
            this.grilla.TabIndex = 0;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 14F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            //
            // colNombre
            //
            this.colNombre.FillWeight = 38F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            //
            // colDato1
            //
            this.colDato1.FillWeight = 18F;
            this.colDato1.HeaderText = "Dato";
            this.colDato1.Name = "colDato1";
            this.colDato1.ReadOnly = true;
            //
            // colDato2
            //
            this.colDato2.FillWeight = 15F;
            this.colDato2.HeaderText = "Dato";
            this.colDato2.Name = "colDato2";
            this.colDato2.ReadOnly = true;
            //
            // colDato3
            //
            this.colDato3.FillWeight = 15F;
            this.colDato3.HeaderText = "Dato";
            this.colDato3.Name = "colDato3";
            this.colDato3.ReadOnly = true;
            //
            // paginador
            //
            this.paginador.FilasPorPagina = 25;
            this.paginador.Grilla = this.grilla;
            this.paginador.Name = "paginador";
            this.paginador.TabIndex = 1;
            //
            // btnSeleccionar
            //
            this.btnSeleccionar.Icono = "";
            this.btnSeleccionar.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSeleccionar.Name = "btnSeleccionar";
            this.btnSeleccionar.Size = new System.Drawing.Size(130, 36);
            this.btnSeleccionar.TabIndex = 0;
            this.btnSeleccionar.Text = "Seleccionar";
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
            // DialogoBuscar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(820, 620);
            this.Name = "DialogoBuscar";
            this.Subtitulo = "Buscá por código o por nombre y elegí con doble clic o Enter";
            this.Text = "Buscar";
            this.Titulo = "Buscar";
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.Botonera.ResumeLayout(false);
            this.Botonera.PerformLayout();
            this.lista.ResumeLayout(false);
            this.lista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ERPyME.Presentacion.Controles.CampoTexto txtBuscar;
        private System.Windows.Forms.Panel separador;
        private ERPyME.Presentacion.Controles.Tarjeta lista;
        private ERPyME.Presentacion.Controles.Grilla grilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDato1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDato2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDato3;
        private ERPyME.Presentacion.Controles.Paginador paginador;
        private ERPyME.Presentacion.Controles.BotonModerno btnSeleccionar;
        private ERPyME.Presentacion.Controles.BotonModerno btnCancelar;
    }
}
