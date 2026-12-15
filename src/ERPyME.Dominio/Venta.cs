using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPyME.Dominio
{
    public class Venta
    {
        public const string Pagada = "PAGADA";
        public const string PendientePago = "PENDIENTE_PAGO";
        public const string Anulada = "ANULADA";
        public const string FormaCuentaCorriente = "Cuenta corriente";
        public static readonly string[] FormasPago = { "Efectivo", "Transferencia", "Tarjeta de débito", "Tarjeta de crédito", FormaCuentaCorriente };

        public int IdVenta { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string FormaPago { get; set; }
        public decimal ImportePagado { get; set; }
        public Cliente Cliente { get; set; }
        public Usuario Usuario { get; set; }
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

        /// <summary>Tipo de factura: A, B o C (ver <see cref="Fiscal.TipoFactura"/>).</summary>
        public string TipoFactura { get; set; }

        /// <summary>Neto gravado e IVA de la venta (en la C el neto es el total y el IVA es cero).</summary>
        public decimal ImporteNeto { get; set; }
        public decimal ImporteIva { get; set; }

        /// <summary>Descuento del cliente al momento de la venta, en porcentaje (RN22). Queda fijo aunque después cambie el del cliente.</summary>
        public decimal PorcentajeDescuento { get; set; }

        /// <summary>Importe total descontado (suma de los descuentos de los ítems).</summary>
        public decimal ImporteDescuento { get; set; }

        /// <summary>Total antes del descuento.</summary>
        public decimal TotalSinDescuento
        {
            get { return Total + ImporteDescuento; }
        }

        /// <summary>Toma el descuento configurado en el cliente (RN22); sin cliente no hay descuento.</summary>
        public void AplicarDescuentoDelCliente()
        {
            PorcentajeDescuento = Cliente == null ? 0 : Cliente.PorcentajeDescuento;
        }

        private void PropagarDescuento()
        {
            foreach (DetalleVenta d in Detalles) d.PorcentajeDescuento = PorcentajeDescuento;
        }

        /// <summary>
        /// Define el tipo de factura según la condición frente al IVA de la empresa y del cliente, y calcula el neto
        /// gravado y el IVA contenido en los precios (que son finales, con IVA incluido).
        /// </summary>
        public void CalcularImpuestos(string condicionEmisor)
        {
            CalcularTotal();
            TipoFactura = Fiscal.TipoFactura(condicionEmisor, Cliente == null ? Fiscal.ConsumidorFinal : Cliente.CondicionIva);
            if (TipoFactura == "C")
            {
                ImporteNeto = Total;
                ImporteIva = 0;
                return;
            }
            List<LineaIva> desglose = DesgloseIva();
            ImporteNeto = desglose.Sum(l => l.Neto);
            ImporteIva = desglose.Sum(l => l.Iva);
        }

        /// <summary>Neto gravado e IVA por alícuota, de la mayor a la menor.</summary>
        public List<LineaIva> DesgloseIva()
        {
            PropagarDescuento();
            return Detalles.GroupBy(d => d.AlicuotaIva)
                           .OrderByDescending(g => g.Key)
                           .Select(g =>
                           {
                               decimal conIva = g.Sum(d => d.CalcularSubtotal());
                               decimal neto = Fiscal.Neto(conIva, g.Key);
                               return new LineaIva { Alicuota = g.Key, Neto = neto, Iva = conIva - neto };
                           })
                           .ToList();
        }

        public decimal SaldoPendiente
        {
            get { return Estado == Anulada ? 0 : Total - ImportePagado; }
        }

        public bool EsACuentaCorriente
        {
            get { return FormaPago == FormaCuentaCorriente; }
        }

        public decimal CalcularTotal()
        {
            PropagarDescuento();
            Total = Detalles.Sum(d => d.CalcularSubtotal());
            ImporteDescuento = Detalles.Sum(d => d.ImporteDescuento);
            return Total;
        }

        /// <summary>Valida la venta y define su estado: al contado queda pagada; a cuenta corriente, con la entrega indicada.</summary>
        public void Confirmar(decimal entrega)
        {
            if (Cliente == null) throw new ReglaNegocioException("Seleccioná el cliente.");
            if (!Cliente.EstaActivo()) throw new ReglaNegocioException("El cliente está inactivo.");
            if (Detalles.Count == 0) throw new ReglaNegocioException("La venta no tiene productos.");
            if (Detalles.GroupBy(d => d.Producto.IdProducto).Any(g => g.Count() > 1))
                throw new ReglaNegocioException("Hay productos repetidos en la venta.");
            foreach (DetalleVenta d in Detalles) d.Validar();
            if (string.IsNullOrWhiteSpace(FormaPago)) throw new ReglaNegocioException("Seleccioná la forma de pago.");
            AplicarDescuentoDelCliente();                                                // RN22
            CalcularTotal();
            if (EsACuentaCorriente)
            {
                if (entrega < 0 || entrega > Total) throw new ReglaNegocioException("La entrega debe estar entre 0 y el total de la venta.");
                ImportePagado = entrega;
            }
            else
            {
                ImportePagado = Total;
            }
            Estado = ImportePagado >= Total ? Pagada : PendientePago;
        }

        /// <summary>Imputa un cobro a la venta y devuelve el importe efectivamente aplicado.</summary>
        public decimal AplicarCobro(decimal disponible)
        {
            decimal aplicado = Math.Min(disponible, SaldoPendiente);
            if (aplicado <= 0) return 0;
            ImportePagado += aplicado;
            if (ImportePagado >= Total) Estado = Pagada;
            return aplicado;
        }

        public void Anular()
        {
            if (Estado == Anulada) throw new ReglaNegocioException("La venta ya está anulada.");
            Estado = Anulada;
        }
    }
}
