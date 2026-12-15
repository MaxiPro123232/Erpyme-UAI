using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Datos fiscales para facturar con IVA (ver Dominio/Fiscal.cs): alícuota de IVA de cada producto y de cada ítem
    /// vendido, condición frente al IVA del cliente y tipo de factura, neto gravado e IVA de cada venta.
    /// Las ventas anteriores se completan como factura B al 21 % (todos los clientes quedan como Consumidor Final).
    /// </summary>
    [DbContext(typeof(ERPyMEContext))]
    [Migration("20261207000000_ImpuestosFacturacion")]
    public partial class ImpuestosFacturacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "alicuota_iva", table: "productos", type: "decimal(5,2)", precision: 5, scale: 2,
                nullable: false, defaultValue: 21m);

            migrationBuilder.AddColumn<string>(
                name: "condicion_iva", table: "clientes", type: "varchar(30)", unicode: false, maxLength: 30,
                nullable: false, defaultValue: "Consumidor Final");

            migrationBuilder.AddColumn<string>(
                name: "tipo_factura", table: "ventas", type: "varchar(1)", unicode: false, maxLength: 1, nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "importe_neto", table: "ventas", type: "decimal(12,2)", precision: 12, scale: 2, nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "importe_iva", table: "ventas", type: "decimal(12,2)", precision: 12, scale: 2, nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "alicuota_iva", table: "detalle_venta", type: "decimal(5,2)", precision: 5, scale: 2,
                nullable: false, defaultValue: 21m);

            migrationBuilder.Sql(@"
UPDATE ventas SET tipo_factura = 'B', importe_neto = ROUND(total / 1.21, 2), importe_iva = total - ROUND(total / 1.21, 2)
WHERE tipo_factura IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "alicuota_iva", table: "detalle_venta");
            migrationBuilder.DropColumn(name: "importe_iva", table: "ventas");
            migrationBuilder.DropColumn(name: "importe_neto", table: "ventas");
            migrationBuilder.DropColumn(name: "tipo_factura", table: "ventas");
            migrationBuilder.DropColumn(name: "condicion_iva", table: "clientes");
            migrationBuilder.DropColumn(name: "alicuota_iva", table: "productos");
        }
    }
}
