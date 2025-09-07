using Microsoft.EntityFrameworkCore.Migrations;

namespace ProgrammingData_project.Migrations
{
    public partial class ToFixFkInStockTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransfer_warehouse_WarehouseID",
                table: "StockTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransfer_warehouse_WarehouseID1",
                table: "StockTransfer");

            migrationBuilder.DropIndex(
                name: "IX_StockTransfer_WarehouseID",
                table: "StockTransfer");

            migrationBuilder.DropIndex(
                name: "IX_StockTransfer_WarehouseID1",
                table: "StockTransfer");

            migrationBuilder.DropColumn(
                name: "WarehouseID",
                table: "StockTransfer");

            migrationBuilder.DropColumn(
                name: "WarehouseID1",
                table: "StockTransfer");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WarehouseID",
                table: "StockTransfer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WarehouseID1",
                table: "StockTransfer",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_WarehouseID",
                table: "StockTransfer",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_WarehouseID1",
                table: "StockTransfer",
                column: "WarehouseID1");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransfer_warehouse_WarehouseID",
                table: "StockTransfer",
                column: "WarehouseID",
                principalTable: "warehouse",
                principalColumn: "WarehouseID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransfer_warehouse_WarehouseID1",
                table: "StockTransfer",
                column: "WarehouseID1",
                principalTable: "warehouse",
                principalColumn: "WarehouseID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
