using Microsoft.EntityFrameworkCore.Migrations;

namespace ProgrammingData_project.Migrations
{
    public partial class addbsettosupplierwarehouse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierWarehouse_Supplier_SupplierID",
                table: "SupplierWarehouse");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierWarehouse_warehouse_WarehouseID",
                table: "SupplierWarehouse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SupplierWarehouse",
                table: "SupplierWarehouse");

            migrationBuilder.RenameTable(
                name: "SupplierWarehouse",
                newName: "SupplierWarehouses");

            migrationBuilder.RenameIndex(
                name: "IX_SupplierWarehouse_WarehouseID",
                table: "SupplierWarehouses",
                newName: "IX_SupplierWarehouses_WarehouseID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SupplierWarehouses",
                table: "SupplierWarehouses",
                columns: new[] { "SupplierID", "WarehouseID" });

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierWarehouses_Supplier_SupplierID",
                table: "SupplierWarehouses",
                column: "SupplierID",
                principalTable: "Supplier",
                principalColumn: "SupplierID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierWarehouses_warehouse_WarehouseID",
                table: "SupplierWarehouses",
                column: "WarehouseID",
                principalTable: "warehouse",
                principalColumn: "WarehouseID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierWarehouses_Supplier_SupplierID",
                table: "SupplierWarehouses");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierWarehouses_warehouse_WarehouseID",
                table: "SupplierWarehouses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SupplierWarehouses",
                table: "SupplierWarehouses");

            migrationBuilder.RenameTable(
                name: "SupplierWarehouses",
                newName: "SupplierWarehouse");

            migrationBuilder.RenameIndex(
                name: "IX_SupplierWarehouses_WarehouseID",
                table: "SupplierWarehouse",
                newName: "IX_SupplierWarehouse_WarehouseID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SupplierWarehouse",
                table: "SupplierWarehouse",
                columns: new[] { "SupplierID", "WarehouseID" });

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierWarehouse_Supplier_SupplierID",
                table: "SupplierWarehouse",
                column: "SupplierID",
                principalTable: "Supplier",
                principalColumn: "SupplierID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierWarehouse_warehouse_WarehouseID",
                table: "SupplierWarehouse",
                column: "WarehouseID",
                principalTable: "warehouse",
                principalColumn: "WarehouseID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
