using System.Collections.Generic;
using System.Linq;
using ERPyME.Aplicacion;
using ERPyME.Dominio;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Estilo;

namespace ERPyME.Presentacion.Pantallas
{
    /// <summary>CU14 - Consultar stock, con filtro de productos bajo el mínimo (prototipo 17).</summary>
    public partial class PantallaStock : VistaBase
    {
        private readonly ControladorProducto controlador = new ControladorProducto();
        private List<Producto> productos = new List<Producto>();
        private bool soloBajoMinimo;

        public PantallaStock() : this(false) { }

        public PantallaStock(bool soloBajoMinimo)
        {
            InitializeComponent();
            this.soloBajoMinimo = soloBajoMinimo;
            Titulo = "Stock";
            Subtitulo = "Existencias actuales y productos por debajo del stock mínimo";
            Grillas.Preparar(grilla);
            Grillas.ActivarInsignias(grilla, colEstado.Name);

            txtBuscar.TextoCambiado += (s, e) => Mostrar();
            chipTodos.Click += (s, e) => { this.soloBajoMinimo = false; Mostrar(); };
            chipBajo.Click += (s, e) => { this.soloBajoMinimo = true; Mostrar(); };
        }

        public override void Cargar()
        {
            Ejecutar(() =>
            {
                productos = controlador.ListarStock(null);
                Mostrar();
            });
        }

        private void Mostrar()
        {
            chipTodos.Estilo = soloBajoMinimo ? EstiloBoton.Secundario : EstiloBoton.Primario;
            chipBajo.Estilo = soloBajoMinimo ? EstiloBoton.Primario : EstiloBoton.Secundario;
            int bajo = productos.Count(p => p.EstaBajoMinimo());
            chipTodos.Text = "Todos  " + productos.Count;
            chipBajo.Text = "Bajo mínimo  " + bajo;
            chipTodos.Width = chipTodos.MedirAncho() - Tema.E(8);
            chipBajo.Width = chipBajo.MedirAncho() - Tema.E(8);

            string texto = txtBuscar.Text.Trim().ToLower();
            List<Producto> visibles = productos.Where(p => (!soloBajoMinimo || p.EstaBajoMinimo())
                && (texto == "" || p.Nombre.ToLower().Contains(texto) || p.Codigo.ToLower().Contains(texto) || p.Rubro.Nombre.ToLower().Contains(texto))).ToList();
            grilla.Rows.Clear();
            foreach (Producto p in visibles)
            {
                bool bajoMinimo = p.EstaBajoMinimo();
                int i = grilla.Rows.Add(p.Codigo, p.Nombre, p.Rubro.Nombre, p.StockActual, p.StockMinimo, Tema.Moneda(p.Precio), bajoMinimo ? "Bajo mínimo" : "OK");
                grilla.Rows[i].Tag = p;
                if (bajoMinimo)
                {
                    grilla.Rows[i].Cells[colStock.Index].Style.ForeColor = Tema.Rojo;
                    grilla.Rows[i].Cells[colStock.Index].Style.Font = Tema.FuenteNegrita;
                }
            }
            grilla.ClearSelection();
            lblResumen.Text = visibles.Count + " productos · " + bajo + " por debajo del stock mínimo";
        }
    }
}
