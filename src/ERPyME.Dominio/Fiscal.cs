using System;
using System.Collections.Generic;

namespace ERPyME.Dominio
{
    /// <summary>
    /// Reglas de IVA de Argentina para la facturación de ventas.
    /// - Tipo de comprobante (RG AFIP 1415 y RG 5003/2021): un Responsable Inscripto emite factura A a Responsables
    ///   Inscriptos y a Monotributistas, y factura B a Consumidores Finales y Exentos. Monotributistas y Exentos emiten C.
    /// - Los precios de venta son finales (IVA incluido): el total no cambia según el comprobante.
    ///   En la A se discrimina el neto gravado y el IVA de cada alícuota; en la B se informa el IVA contenido
    ///   (Ley 27.743, Régimen de Transparencia Fiscal al Consumidor); la C no lleva IVA.
    /// </summary>
    public static class Fiscal
    {
        public const string ResponsableInscripto = "Responsable Inscripto";
        public const string Monotributo = "Monotributo";
        public const string Exento = "Exento";
        public const string ConsumidorFinal = "Consumidor Final";

        public static readonly string[] CondicionesIva = { ResponsableInscripto, Monotributo, Exento, ConsumidorFinal };

        /// <summary>Alícuotas de IVA: general 21 %, reducida 10,5 %, diferencial 27 % y 0 % (exento / no gravado).</summary>
        public static readonly decimal[] Alicuotas = { 21m, 10.5m, 27m, 0m };

        public const decimal AlicuotaGeneral = 21m;

        public static string TipoFactura(string condicionEmisor, string condicionCliente)
        {
            if (condicionEmisor != ResponsableInscripto) return "C";
            return condicionCliente == ResponsableInscripto || condicionCliente == Monotributo ? "A" : "B";
        }

        /// <summary>Neto gravado contenido en un importe con IVA incluido, redondeado al centavo.</summary>
        public static decimal Neto(decimal importeConIva, decimal alicuota)
        {
            return Math.Round(importeConIva / (1 + alicuota / 100m), 2, MidpointRounding.AwayFromZero);
        }

        public static bool CondicionValida(string condicion)
        {
            return Array.IndexOf(CondicionesIva, condicion) >= 0;
        }

        public static bool AlicuotaValida(decimal alicuota)
        {
            return Array.IndexOf(Alicuotas, alicuota) >= 0;
        }

        public static string DescribirAlicuota(decimal alicuota)
        {
            return alicuota == 0 ? "0 % (exento)" : alicuota.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("es-AR")) + " %";
        }
    }

    /// <summary>Neto gravado e IVA de una alícuota dentro de una venta.</summary>
    public class LineaIva
    {
        public decimal Alicuota { get; set; }
        public decimal Neto { get; set; }
        public decimal Iva { get; set; }
    }
}
