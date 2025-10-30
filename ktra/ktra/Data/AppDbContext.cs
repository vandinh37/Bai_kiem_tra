using Microsoft.EntityFrameworkCore;
using ktra.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ktra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed dữ liệu mẫu cho bảng Product
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop ASUS Vivobook", Price = 15990000, Stock = 10, Description = "Laptop 15.6 inch, Intel Core i5, SSD 512GB, RAM 16GB" },
                new Product { Id = 2, Name = "iPhone 15 Pro Max", Price = 32990000, Stock = 8, Description = "Điện thoại cao cấp, chip A17 Pro, camera 48MP, 256GB" },
                new Product { Id = 3, Name = "Samsung Galaxy S24 Ultra", Price = 28990000, Stock = 12, Description = "Màn hình Dynamic AMOLED 2X, bút S-Pen, 12GB RAM" },
                new Product { Id = 4, Name = "Tai nghe Sony WH-1000XM5", Price = 8990000, Stock = 25, Description = "Tai nghe chống ồn cao cấp, pin 30 giờ, sạc nhanh" },
                new Product { Id = 5, Name = "Chuột Logitech MX Master 3S", Price = 2490000, Stock = 30, Description = "Chuột không dây ergonomic, cảm biến chính xác, pin sạc USB-C" },
                new Product { Id = 6, Name = "Bàn phím Keychron K6", Price = 2190000, Stock = 20, Description = "Bàn phím cơ Bluetooth, switch Red, layout nhỏ gọn 65%" },
                new Product { Id = 7, Name = "Màn hình LG UltraGear 27\"", Price = 6990000, Stock = 15, Description = "Tần số quét 144Hz, IPS, Full HD, hỗ trợ G-Sync" },
                new Product { Id = 8, Name = "Ổ cứng SSD Samsung 980 Pro 1TB", Price = 3190000, Stock = 18, Description = "NVMe PCIe Gen4, tốc độ đọc 7000MB/s" },
                new Product { Id = 9, Name = "Máy in Canon LBP2900", Price = 3690000, Stock = 14, Description = "In laser trắng đen, tốc độ 12 trang/phút" },
                new Product { Id = 10, Name = "Router Wi-Fi TP-Link Archer AX50", Price = 2490000, Stock = 22, Description = "Chuẩn Wi-Fi 6, băng tần kép, tốc độ 3000Mbps" }
            );
        }
    }
}
