namespace ERPyME.Presentacion.Pantallas
{
    partial class PantallaPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.lateral = new System.Windows.Forms.Panel();
            this.menu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSeccionPrincipal = new System.Windows.Forms.Label();
            this.btnInicio = new ERPyME.Presentacion.Controles.BotonMenu();
            this.lblSeccionCompras = new System.Windows.Forms.Label();
            this.btnProveedores = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnOrdenes = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnRecepcion = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnCuentaCorriente = new ERPyME.Presentacion.Controles.BotonMenu();
            this.lblSeccionComercial = new System.Windows.Forms.Label();
            this.btnStock = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnVentas = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnClientes = new ERPyME.Presentacion.Controles.BotonMenu();
            this.lblSeccionAdministracion = new System.Windows.Forms.Label();
            this.btnReportes = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnUsuarios = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnAuditoria = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnBackup = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnEmpresa = new ERPyME.Presentacion.Controles.BotonMenu();
            this.btnProductos = new ERPyME.Presentacion.Controles.BotonMenu();
            this.marca =new ERPyME.Presentacion.Controles.PanelLogo();
            this.lblContraer = new System.Windows.Forms.Label();
            this.pnlUsuario = new ERPyME.Presentacion.Controles.PanelUsuario();
            this.tmrMenu = new System.Windows.Forms.Timer(this.components);
            this.derecha = new System.Windows.Forms.Panel();
            this.contenido = new System.Windows.Forms.Panel();
            this.lineaBarra = new System.Windows.Forms.Panel();
            this.barra = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.tip = new System.Windows.Forms.ToolTip(this.components);
            this.tmrBackup = new System.Windows.Forms.Timer(this.components);
            this.lateral.SuspendLayout();
            this.menu.SuspendLayout();
            this.derecha.SuspendLayout();
            this.barra.SuspendLayout();
            this.SuspendLayout();
            //
            // lateral
            //
            this.lateral.BackColor = System.Drawing.Color.FromArgb(27, 42, 74);
            this.lateral.Controls.Add(this.menu);
            this.lateral.Controls.Add(this.marca);
            this.lateral.Controls.Add(this.pnlUsuario);
            this.lateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.lateral.Location = new System.Drawing.Point(0, 0);
            this.lateral.Name = "lateral";
            this.lateral.Size = new System.Drawing.Size(240, 800);
            this.lateral.TabIndex = 1;
            //
            // menu
            //
            this.menu.AutoScroll = false;   // el alto de las opciones se adapta a la pantalla (PantallaPrincipal.AjustarDensidadMenu)
            this.menu.BackColor = System.Drawing.Color.FromArgb(27, 42, 74);
            this.menu.Controls.Add(this.lblSeccionPrincipal);
            this.menu.Controls.Add(this.btnInicio);
            this.menu.Controls.Add(this.lblSeccionCompras);
            this.menu.Controls.Add(this.btnProveedores);
            this.menu.Controls.Add(this.btnOrdenes);
            this.menu.Controls.Add(this.btnRecepcion);
            this.menu.Controls.Add(this.btnCuentaCorriente);
            this.menu.Controls.Add(this.lblSeccionComercial);
            this.menu.Controls.Add(this.btnStock);
            this.menu.Controls.Add(this.btnProductos);
            this.menu.Controls.Add(this.btnVentas);
            this.menu.Controls.Add(this.btnClientes);
            this.menu.Controls.Add(this.lblSeccionAdministracion);
            this.menu.Controls.Add(this.btnReportes);
            this.menu.Controls.Add(this.btnUsuarios);
            this.menu.Controls.Add(this.btnAuditoria);
            this.menu.Controls.Add(this.btnBackup);
            this.menu.Controls.Add(this.btnEmpresa);
            this.menu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menu.Location = new System.Drawing.Point(0, 78);
            this.menu.Name = "menu";
            this.menu.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.menu.Size = new System.Drawing.Size(240, 650);
            this.menu.TabIndex = 0;
            this.menu.WrapContents = false;
            //
            // lblSeccionPrincipal
            //
            this.lblSeccionPrincipal.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F);
            this.lblSeccionPrincipal.ForeColor = System.Drawing.Color.FromArgb(120, 138, 176);
            this.lblSeccionPrincipal.Margin = new System.Windows.Forms.Padding(0);
            this.lblSeccionPrincipal.Name = "lblSeccionPrincipal";
            this.lblSeccionPrincipal.Padding = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.lblSeccionPrincipal.Size = new System.Drawing.Size(236, 26);
            this.lblSeccionPrincipal.TabIndex = 0;
            this.lblSeccionPrincipal.Text = "PRINCIPAL";
            this.lblSeccionPrincipal.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // btnInicio
            //
            this.btnInicio.Icono = "";
            this.btnInicio.Margin = new System.Windows.Forms.Padding(0);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(236, 38);
            this.btnInicio.TabIndex = 1;
            this.btnInicio.Text = "Inicio";
            //
            // lblSeccionCompras
            //
            this.lblSeccionCompras.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F);
            this.lblSeccionCompras.ForeColor = System.Drawing.Color.FromArgb(120, 138, 176);
            this.lblSeccionCompras.Margin = new System.Windows.Forms.Padding(0);
            this.lblSeccionCompras.Name = "lblSeccionCompras";
            this.lblSeccionCompras.Padding = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.lblSeccionCompras.Size = new System.Drawing.Size(236, 26);
            this.lblSeccionCompras.TabIndex = 2;
            this.lblSeccionCompras.Text = "COMPRAS";
            this.lblSeccionCompras.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // btnProveedores
            //
            this.btnProveedores.Icono = "";
            this.btnProveedores.Margin = new System.Windows.Forms.Padding(0);
            this.btnProveedores.Name = "btnProveedores";
            this.btnProveedores.Size = new System.Drawing.Size(236, 38);
            this.btnProveedores.TabIndex = 3;
            this.btnProveedores.Text = "Proveedores";
            //
            // btnOrdenes
            //
            this.btnOrdenes.Icono = "";
            this.btnOrdenes.Margin = new System.Windows.Forms.Padding(0);
            this.btnOrdenes.Name = "btnOrdenes";
            this.btnOrdenes.Size = new System.Drawing.Size(236, 38);
            this.btnOrdenes.TabIndex = 4;
            this.btnOrdenes.Text = "Órdenes de compra";
            //
            // btnRecepcion
            //
            this.btnRecepcion.Icono = "";
            this.btnRecepcion.Margin = new System.Windows.Forms.Padding(0);
            this.btnRecepcion.Name = "btnRecepcion";
            this.btnRecepcion.Size = new System.Drawing.Size(236, 38);
            this.btnRecepcion.TabIndex = 5;
            this.btnRecepcion.Text = "Recepción";
            //
            // btnCuentaCorriente
            //
            this.btnCuentaCorriente.Icono = "";
            this.btnCuentaCorriente.Margin = new System.Windows.Forms.Padding(0);
            this.btnCuentaCorriente.Name = "btnCuentaCorriente";
            this.btnCuentaCorriente.Size = new System.Drawing.Size(236, 38);
            this.btnCuentaCorriente.TabIndex = 6;
            this.btnCuentaCorriente.Text = "Cuenta corriente";
            //
            // lblSeccionComercial
            //
            this.lblSeccionComercial.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F);
            this.lblSeccionComercial.ForeColor = System.Drawing.Color.FromArgb(120, 138, 176);
            this.lblSeccionComercial.Margin = new System.Windows.Forms.Padding(0);
            this.lblSeccionComercial.Name = "lblSeccionComercial";
            this.lblSeccionComercial.Padding = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.lblSeccionComercial.Size = new System.Drawing.Size(236, 26);
            this.lblSeccionComercial.TabIndex = 7;
            this.lblSeccionComercial.Text = "COMERCIAL";
            this.lblSeccionComercial.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // btnStock
            //
            this.btnStock.Icono = "";
            this.btnStock.Margin = new System.Windows.Forms.Padding(0);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(236, 38);
            this.btnStock.TabIndex = 8;
            this.btnStock.Text = "Stock";
            //
            // btnVentas
            //
            this.btnVentas.Icono = "";
            this.btnVentas.Margin = new System.Windows.Forms.Padding(0);
            this.btnVentas.Name = "btnVentas";
            this.btnVentas.Size = new System.Drawing.Size(236, 38);
            this.btnVentas.TabIndex = 9;
            this.btnVentas.Text = "Ventas";
            //
            // btnClientes
            //
            this.btnClientes.Icono = "";
            this.btnClientes.Margin = new System.Windows.Forms.Padding(0);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(236, 38);
            this.btnClientes.TabIndex = 10;
            this.btnClientes.Text = "Clientes";
            //
            // lblSeccionAdministracion
            //
            this.lblSeccionAdministracion.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F);
            this.lblSeccionAdministracion.ForeColor = System.Drawing.Color.FromArgb(120, 138, 176);
            this.lblSeccionAdministracion.Margin = new System.Windows.Forms.Padding(0);
            this.lblSeccionAdministracion.Name = "lblSeccionAdministracion";
            this.lblSeccionAdministracion.Padding = new System.Windows.Forms.Padding(22, 0, 0, 4);
            this.lblSeccionAdministracion.Size = new System.Drawing.Size(236, 26);
            this.lblSeccionAdministracion.TabIndex = 11;
            this.lblSeccionAdministracion.Text = "ADMINISTRACIÓN";
            this.lblSeccionAdministracion.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // btnReportes
            //
            this.btnReportes.Icono = "";
            this.btnReportes.Margin = new System.Windows.Forms.Padding(0);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(236, 38);
            this.btnReportes.TabIndex = 12;
            this.btnReportes.Text = "Reportes";
            //
            // btnUsuarios
            //
            this.btnUsuarios.Icono = "";
            this.btnUsuarios.Margin = new System.Windows.Forms.Padding(0);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(236, 38);
            this.btnUsuarios.TabIndex = 13;
            this.btnUsuarios.Text = "Usuarios";
            //
            // btnAuditoria
            //
            this.btnAuditoria.Icono = "";
            this.btnAuditoria.Margin = new System.Windows.Forms.Padding(0);
            this.btnAuditoria.Name = "btnAuditoria";
            this.btnAuditoria.Size = new System.Drawing.Size(236, 38);
            this.btnAuditoria.TabIndex = 14;
            this.btnAuditoria.Text = "Auditoría";
            //
            // btnProductos
            //
            this.btnProductos.Icono = "";
            this.btnProductos.Margin = new System.Windows.Forms.Padding(0);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(236, 38);
            this.btnProductos.TabIndex = 16;
            this.btnProductos.Text = "Productos";
            //
            // btnEmpresa
            //
            this.btnEmpresa.Icono = "";
            this.btnEmpresa.Margin = new System.Windows.Forms.Padding(0);
            this.btnEmpresa.Name = "btnEmpresa";
            this.btnEmpresa.Size = new System.Drawing.Size(236, 38);
            this.btnEmpresa.TabIndex = 17;
            this.btnEmpresa.Text = "Empresa";
            //
            // btnBackup
            //
            this.btnBackup.Icono = "";
            this.btnBackup.Margin = new System.Windows.Forms.Padding(0);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(236, 38);
            this.btnBackup.TabIndex = 15;
            this.btnBackup.Text = "Backup";
            //
            // lblContraer
            //
            this.lblContraer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblContraer.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblContraer.Font = new System.Drawing.Font("Segoe MDL2 Assets", 12F);
            this.lblContraer.ForeColor = System.Drawing.Color.FromArgb(176, 190, 219);
            this.lblContraer.Location = new System.Drawing.Point(196, 0);
            this.lblContraer.Name = "lblContraer";
            this.lblContraer.Size = new System.Drawing.Size(44, 78);
            this.lblContraer.TabIndex = 0;
            this.lblContraer.Text = "";
            this.lblContraer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tip.SetToolTip(this.lblContraer, "Contraer menú");
            //
            // marca
            //
            this.marca.Controls.Add(this.lblContraer);
            this.marca.Dock = System.Windows.Forms.DockStyle.Top;
            this.marca.Location = new System.Drawing.Point(0, 0);
            this.marca.Name = "marca";
            this.marca.Size = new System.Drawing.Size(240, 78);
            this.marca.TabIndex = 1;
            //
            // pnlUsuario
            //
            this.pnlUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUsuario.Location = new System.Drawing.Point(0, 688);
            this.pnlUsuario.Name = "pnlUsuario";
            this.pnlUsuario.Size = new System.Drawing.Size(240, 112);
            this.pnlUsuario.TabIndex = 2;
            //
            // tmrMenu
            //
            this.tmrMenu.Interval = 10;
            //
            // derecha
            //
            this.derecha.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.derecha.Controls.Add(this.contenido);
            this.derecha.Controls.Add(this.lineaBarra);
            this.derecha.Controls.Add(this.barra);
            this.derecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.derecha.Location = new System.Drawing.Point(240, 0);
            this.derecha.Name = "derecha";
            this.derecha.Size = new System.Drawing.Size(1080, 800);
            this.derecha.TabIndex = 0;
            //
            // contenido
            //
            this.contenido.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contenido.Location = new System.Drawing.Point(0, 73);
            this.contenido.Name = "contenido";
            this.contenido.Size = new System.Drawing.Size(1080, 727);
            this.contenido.TabIndex = 0;
            //
            // lineaBarra
            //
            this.lineaBarra.BackColor = System.Drawing.Color.FromArgb(223, 228, 236);
            this.lineaBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineaBarra.Location = new System.Drawing.Point(0, 72);
            this.lineaBarra.Name = "lineaBarra";
            this.lineaBarra.Size = new System.Drawing.Size(1080, 1);
            this.lineaBarra.TabIndex = 1;
            //
            // barra
            //
            this.barra.BackColor = System.Drawing.Color.FromArgb(236, 239, 244);
            this.barra.Controls.Add(this.lblSubtitulo);
            this.barra.Controls.Add(this.lblTitulo);
            this.barra.Controls.Add(this.lblFecha);
            this.barra.Dock = System.Windows.Forms.DockStyle.Top;
            this.barra.Location = new System.Drawing.Point(0, 0);
            this.barra.Name = "barra";
            this.barra.Padding = new System.Windows.Forms.Padding(24, 12, 24, 8);
            this.barra.Size = new System.Drawing.Size(1080, 72);
            this.barra.TabIndex = 2;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(752, 20);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Subtítulo de la vista";
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitulo.Location = new System.Drawing.Point(24, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(752, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Título de la vista";
            //
            // lblFecha
            //
            this.lblFecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFecha.Location = new System.Drawing.Point(776, 12);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(280, 52);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "lunes 1 de enero de 2026";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tmrBackup
            //
            this.tmrBackup.Interval = 15000;
            //
            // PantallaPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.ClientSize = new System.Drawing.Size(1320, 800);
            this.Controls.Add(this.derecha);
            this.Controls.Add(this.lateral);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "PantallaPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ERPyME - Sistema Integral de Gestión Empresarial";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.lateral.ResumeLayout(false);
            this.lateral.PerformLayout();
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.derecha.ResumeLayout(false);
            this.derecha.PerformLayout();
            this.barra.ResumeLayout(false);
            this.barra.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel lateral;
        private System.Windows.Forms.FlowLayoutPanel menu;
        private System.Windows.Forms.Label lblSeccionPrincipal;
        private ERPyME.Presentacion.Controles.BotonMenu btnInicio;
        private System.Windows.Forms.Label lblSeccionCompras;
        private ERPyME.Presentacion.Controles.BotonMenu btnProveedores;
        private ERPyME.Presentacion.Controles.BotonMenu btnOrdenes;
        private ERPyME.Presentacion.Controles.BotonMenu btnRecepcion;
        private ERPyME.Presentacion.Controles.BotonMenu btnCuentaCorriente;
        private System.Windows.Forms.Label lblSeccionComercial;
        private ERPyME.Presentacion.Controles.BotonMenu btnStock;
        private ERPyME.Presentacion.Controles.BotonMenu btnVentas;
        private ERPyME.Presentacion.Controles.BotonMenu btnClientes;
        private System.Windows.Forms.Label lblSeccionAdministracion;
        private ERPyME.Presentacion.Controles.BotonMenu btnReportes;
        private ERPyME.Presentacion.Controles.BotonMenu btnUsuarios;
        private ERPyME.Presentacion.Controles.BotonMenu btnAuditoria;
        private ERPyME.Presentacion.Controles.PanelLogo marca;
        private System.Windows.Forms.Label lblContraer;
        private ERPyME.Presentacion.Controles.PanelUsuario pnlUsuario;
        private System.Windows.Forms.Timer tmrMenu;
        private System.Windows.Forms.Panel derecha;
        private System.Windows.Forms.Panel contenido;
        private System.Windows.Forms.Panel lineaBarra;
        private System.Windows.Forms.Panel barra;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ToolTip tip;
        private System.Windows.Forms.Timer tmrBackup;
        private ERPyME.Presentacion.Controles.BotonMenu btnBackup;
        private ERPyME.Presentacion.Controles.BotonMenu btnEmpresa;
        private ERPyME.Presentacion.Controles.BotonMenu btnProductos;
    }
}
