using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ktra.Migrations
{
    /// <inheritdoc />
    public partial class dinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Laptop 15.6 inch, Intel Core i5, SSD 512GB, RAM 16GB", "Laptop ASUS Vivobook", 15990000m, 10 },
                    { 2, "Điện thoại cao cấp, chip A17 Pro, camera 48MP, 256GB", "iPhone 15 Pro Max", 32990000m, 8 },
                    { 3, "Màn hình Dynamic AMOLED 2X, bút S-Pen, 12GB RAM", "Samsung Galaxy S24 Ultra", 28990000m, 12 },
                    { 4, "Tai nghe chống ồn cao cấp, pin 30 giờ, sạc nhanh", "Tai nghe Sony WH-1000XM5", 8990000m, 25 },
                    { 5, "Chuột không dây ergonomic, cảm biến chính xác, pin sạc USB-C", "Chuột Logitech MX Master 3S", 2490000m, 30 },
                    { 6, "Bàn phím cơ Bluetooth, switch Red, layout nhỏ gọn 65%", "Bàn phím Keychron K6", 2190000m, 20 },
                    { 7, "Tần số quét 144Hz, IPS, Full HD, hỗ trợ G-Sync", "Màn hình LG UltraGear 27\"", 6990000m, 15 },
                    { 8, "NVMe PCIe Gen4, tốc độ đọc 7000MB/s", "Ổ cứng SSD Samsung 980 Pro 1TB", 3190000m, 18 },
                    { 9, "In laser trắng đen, tốc độ 12 trang/phút", "Máy in Canon LBP2900", 3690000m, 14 },
                    { 10, "Chuẩn Wi-Fi 6, băng tần kép, tốc độ 3000Mbps", "Router Wi-Fi TP-Link Archer AX50", 2490000m, 22 }
                });
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
