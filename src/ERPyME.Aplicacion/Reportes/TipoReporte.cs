namespace ERPyME.Aplicacion
{
    /// <summary>Tipos de reporte que sabe crear <see cref="FabricaReportes"/>.</summary>
    public enum TipoReporte
    {
        ComprasPorProveedor,
        ComprasYCumplimiento,
        AntiguedadDeuda,
        ReposicionSugerida,
        OrdenesDeCompra,
        VentasPorCliente,
        VentasDeUnCliente,
        ProductosDeUnCliente,
        ProductosMasVendidos,
        StockValorizado,
        SaldosCuentasCorrientes,
        Sesiones
    }
}
