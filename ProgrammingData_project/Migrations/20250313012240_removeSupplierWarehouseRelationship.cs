using Microsoft.EntityFrameworkCore.Migrations;

namespace ProgrammingData_project.Migrations
{
    public partial class removeSupplierWarehouseRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupplierWarehouse");

            migrationBuilder.AddColumn<int>(
                name: "WarehouseID",
                table: "Supplier",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_WarehouseID",
                table: "Supplier",
                column: "WarehouseID");

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_warehouse_WarehouseID",
                table: "Supplier",
                column: "WarehouseID",
                principalTable: "warehouse",
                principalColumn: "WarehouseID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_warehouse_WarehouseID",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_WarehouseID",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "WarehouseID",
                table: "Supplier");

            migrationBuilder.CreateTable(
                name: "SupplierWarehouse",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    WarehousesWarehouseID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierWarehouse", x => new { x.SupplierID, x.WarehousesWarehouseID });
                    table.ForeignKey(
                        name: "FK_SupplierWarehouse_Supplier_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Supplier",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SupplierWarehouse_warehouse_WarehousesWarehouseID",
                        column: x => x.WarehousesWarehouseID,
                        principalTable: "warehouse",
                        principalColumn: "WarehouseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierWarehouse_WarehousesWarehouseID",
                table: "SupplierWarehouse",
                column: "WarehousesWarehouseID");
        }
    }
}
