using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniPOS.Migrations
{
    /// <inheritdoc />
    public partial class MiniPOSMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ProductCode = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductDescription = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    price = table.Column<decimal>(type: "TEXT", nullable: false),
                    StockQuantity = table.Column<int>(type: "INTEGER", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bills",
                columns: table => new
                {
                    BillId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bills", x => x.BillId);
                    table.ForeignKey(
                        name: "FK_Bills_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bills_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderQuantity = table.Column<int>(type: "INTEGER", nullable: false),
                    SeriesNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_Items_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Items_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BillId = table.Column<int>(type: "INTEGER", nullable: false),
                    InvoiceNumber = table.Column<float>(type: "REAL", nullable: false),
                    Tax = table.Column<decimal>(type: "TEXT", nullable: false),
                    Total = table.Column<decimal>(type: "TEXT", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.InvoiceId);
                    table.ForeignKey(
                        name: "FK_Invoices_Bills_BillId",
                        column: x => x.BillId,
                        principalTable: "Bills",
                        principalColumn: "BillId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "FullName", "LastUpdatedAt", "Phone" },
                values: new object[,]
                {
                    { 1, "123 Đường A", "Nguyễn Văn A", null, "0901xxxxxx" },
                    { 2, "456 Đường B", "Trần Thị B", null, "0902xxxxxx" },
                    { 3, "789 Đường C", "Lê Văn C", null, "0903xxxxxx" },
                    { 4, "321 Đường D", "Phạm Thị D", null, "0904xxxxxx" },
                    { 5, "654 Đường E", "Vũ Văn E", null, "0905xxxxxx" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "LastUpdatedAt", "ProductCode", "ProductDescription", "ProductName", "StockQuantity", "price" },
                values: new object[,]
                {
                    { 101, null, 1001, "Máy tính xách tay mạnh mẽ", "Laptop X", 5, 1500.00m },
                    { 102, null, 1002, "Chuột không dây", "Mouse Z", 5, 25.50m },
                    { 103, null, 1003, "Bàn phím cơ", "Keyboard Y", 5, 75.00m },
                    { 104, null, 1004, "Màn hình 27 inch", "Monitor P", 5, 300.00m },
                    { 105, null, 1005, "Webcam Full HD", "Webcam W", 5, 50.00m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "LastUpdatedAt" },
                values: new object[,]
                {
                    { 1001, 1, null },
                    { 1002, 2, null },
                    { 1003, 3, null },
                    { 1004, 4, null },
                    { 1005, 5, null }
                });

            migrationBuilder.InsertData(
                table: "Bills",
                columns: new[] { "BillId", "CustomerId", "LastUpdatedAt", "OrderId" },
                values: new object[,]
                {
                    { 1, 1, null, 1001 },
                    { 2, 2, null, 1002 },
                    { 3, 3, null, 1003 },
                    { 4, 4, null, 1004 },
                    { 5, 5, null, 1005 }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "ItemId", "LastUpdatedAt", "OrderId", "OrderQuantity", "ProductId", "SeriesNumber", "UnitPrice" },
                values: new object[,]
                {
                    { 1, null, 1001, 1, 101, 101, 1500.00m },
                    { 3, null, 1002, 1, 103, 102, 75.00m },
                    { 4, null, 1002, 1, 105, 103, 50.00m },
                    { 5, null, 1003, 1, 104, 104, 300.00m },
                    { 6, null, 1004, 20, 102, 105, 25.50m },
                    { 7, null, 1005, 1, 101, 106, 1500.00m },
                    { 8, null, 1005, 1, 104, 107, 300.00m },
                    { 9, null, 1005, 1, 102, 108, 25.50m }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "BillId", "InvoiceNumber", "LastUpdatedAt", "Tax", "Total" },
                values: new object[,]
                {
                    { 1, 1, 10001f, null, 155.10m, 1706.10m },
                    { 2, 2, 10002f, null, 12.50m, 137.50m },
                    { 3, 3, 10003f, null, 30.00m, 330.00m },
                    { 4, 4, 10004f, null, 51.00m, 561.00m },
                    { 5, 5, 10005f, null, 182.55m, 2008.05m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bills_CustomerId",
                table: "Bills",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bills_OrderId",
                table: "Bills",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_BillId",
                table: "Invoices",
                column: "BillId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_OrderId",
                table: "Items",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_ProductId",
                table: "Items",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Bills");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
