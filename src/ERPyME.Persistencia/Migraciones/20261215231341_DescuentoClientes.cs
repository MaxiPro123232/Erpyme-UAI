using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPyME.Persistencia.Migraciones
{
    /// <summary>
    /// Descuento por cliente (RN22): porcentaje configurable en la ficha del cliente, y en cada venta el porcentaje
    /// aplicado y el importe descontado. Clientes y ventas existentes quedan sin descuento.
    /// </summary>
    public partial class DescuentoClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "importe_descuento",
                table: "ventas",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "porcentaje_descuento",
                table: "ventas",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "porcentaje_descuento",
                table: "clientes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_clientes_descuento",
                table: "clientes",
                sql: "porcentaje_descuento >= 0 AND porcentaje_descuento < 100");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_clientes_descuento",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "importe_descuento",
                table: "ventas");

            migrationBuilder.DropColumn(
                name: "porcentaje_descuento",
                table: "ventas");

            migrationBuilder.DropColumn(
                name: "porcentaje_descuento",
                table: "clientes");
        }
    }
}
