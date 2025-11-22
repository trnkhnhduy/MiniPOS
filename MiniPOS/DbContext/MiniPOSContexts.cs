using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniPOS.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MiniPOS.DbContexts
{
    public class MiniPOSContexts : DbContext
    {

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        // public DbSet<Audit> Audits { get; set; } 

        public MiniPOSContexts(DbContextOptions<MiniPOSContexts> options)
            : base(options)
        {
        }

        // =========================================================
        // PHẦN 1: TỰ ĐỘNG CẬP NHẬT AUDIT (CreatedAt, LastUpdatedAt)
        // =========================================================
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.Now;

            
            foreach (var entry in ChangeTracker.Entries<Audit>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                }

                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    entry.Entity.LastUpdatedAt = now;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }


        // =========================================================
        // PHẦN 2: CẤU HÌNH MODEL VÀ DỮ LIỆU MẪU (SEEDING)
        // =========================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Ignore<Audit>();
            modelBuilder.Entity<Item>()
        .Property(i => i.SeriesNumber)
        .ValueGeneratedOnAdd();

            // --- 1. Seed Data cho Customer ---
            modelBuilder.Entity<Customer>().HasData(
                // ĐÃ THÊM CreatedAt cho tất cả các bản ghi
                new { CustomerId = 1, FullName = "Nguyễn Văn A", Phone = "0901xxxxxx", Address = "123 Đường A", CreatedAt = DateTime.Now.AddDays(-5) },
                new { CustomerId = 2, FullName = "Trần Thị B", Phone = "0902xxxxxx", Address = "456 Đường B", CreatedAt = DateTime.Now.AddDays(-5) },
                new { CustomerId = 3, FullName = "Lê Văn C", Phone = "0903xxxxxx", Address = "789 Đường C", CreatedAt = DateTime.Now.AddDays(-4) },
                new { CustomerId = 4, FullName = "Phạm Thị D", Phone = "0904xxxxxx", Address = "321 Đường D", CreatedAt = DateTime.Now.AddDays(-3) },
                new { CustomerId = 5, FullName = "Vũ Văn E", Phone = "0905xxxxxx", Address = "654 Đường E", CreatedAt = DateTime.Now.AddDays(-2) }
            );

            // --- 2. Seed Data cho Product ---
            modelBuilder.Entity<Product>().HasData(
                new { ProductId = 101, ProductName = "Laptop X", ProductCode = 1001,StockQuantity = 5, ProductDescription = "Máy tính xách tay mạnh mẽ", price = 1500.00m, CreatedAt = DateTime.Now.AddDays(-5) },
                new { ProductId = 102, ProductName = "Mouse Z", ProductCode = 1002, StockQuantity = 5, ProductDescription = "Chuột không dây", price = 25.50m, CreatedAt = DateTime.Now.AddDays(-5) },
                new { ProductId = 103, ProductName = "Keyboard Y", ProductCode = 1003, StockQuantity = 5, ProductDescription = "Bàn phím cơ", price = 75.00m, CreatedAt = DateTime.Now.AddDays(-4) },
                new { ProductId = 104, ProductName = "Monitor P", ProductCode = 1004, StockQuantity = 5, ProductDescription = "Màn hình 27 inch", price = 300.00m, CreatedAt = DateTime.Now.AddDays(-3) },
                new { ProductId = 105, ProductName = "Webcam W", ProductCode = 1005, StockQuantity = 5, ProductDescription = "Webcam Full HD", price = 50.00m, CreatedAt = DateTime.Now.AddDays(-2) }
            );

            // --- 3. Seed Data cho Order (SỬA LỖI CustomerId BẮT BUỘC) ---
            modelBuilder.Entity<Order>().HasData(
                new { OrderId = 1001, CustomerId = 1, OrderDate = DateTime.Now.AddDays(-5), Status = "Completed", CreatedAt = DateTime.Now.AddDays(-5) },
                new { OrderId = 1002, CustomerId = 2, OrderDate = DateTime.Now.AddDays(-4), Status = "Completed", CreatedAt = DateTime.Now.AddDays(-4) },
                new { OrderId = 1003, CustomerId = 3, OrderDate = DateTime.Now.AddDays(-3), Status = "Completed", CreatedAt = DateTime.Now.AddDays(-3) },
                new { OrderId = 1004, CustomerId = 4, OrderDate = DateTime.Now.AddDays(-2), Status = "Completed", CreatedAt = DateTime.Now.AddDays(-2) },
                new { OrderId = 1005, CustomerId = 5, OrderDate = DateTime.Now.AddDays(-1), Status = "Completed", CreatedAt = DateTime.Now.AddDays(-1) }
            );

            // --- 4. Seed Data cho Bill ---
            modelBuilder.Entity<Bill>().HasData(
                new { BillId = 1, CustomerId = 1, OrderId = 1001, CreatedAt = DateTime.Now.AddDays(-4) },
                new { BillId = 2, CustomerId = 2, OrderId = 1002, CreatedAt = DateTime.Now.AddDays(-3) },
                new { BillId = 3, CustomerId = 3, OrderId = 1003, CreatedAt = DateTime.Now.AddDays(-2) },
                new { BillId = 4, CustomerId = 4, OrderId = 1004, CreatedAt = DateTime.Now.AddDays(-1) },
                new { BillId = 5, CustomerId = 5, OrderId = 1005, CreatedAt = DateTime.Now }
            );

            // --- 5. Seed Data cho Item ---
            modelBuilder.Entity<Item>().HasData(
                // ... (Các Items đã được sửa lỗi CreatedAt) ...
                new { ItemId = 1, BillId = 1, OrderId = 1001, ProductId = 101, OrderQuantity = 1, UnitPrice = 1500.00m, SeriesNumber = 101, CreatedAt = DateTime.Now.AddDays(-5) },
                new { ItemId = 3, BillId = 2, OrderId = 1002, ProductId = 103, OrderQuantity = 1, UnitPrice = 75.00m, SeriesNumber = 102, CreatedAt = DateTime.Now.AddDays(-4) },
                new { ItemId = 4, BillId = 2, OrderId = 1002, ProductId = 105, OrderQuantity = 1, UnitPrice = 50.00m, SeriesNumber = 103, CreatedAt = DateTime.Now.AddDays(-4) },
                new { ItemId = 5, BillId = 3, OrderId = 1003, ProductId = 104, OrderQuantity = 1, UnitPrice = 300.00m, SeriesNumber = 104, CreatedAt = DateTime.Now.AddDays(-3) },
                new { ItemId = 6, BillId = 4, OrderId = 1004, ProductId = 102, OrderQuantity = 20, UnitPrice = 25.50m, SeriesNumber = 105, CreatedAt = DateTime.Now.AddDays(-2) },
                new { ItemId = 7, BillId = 5, OrderId = 1005, ProductId = 101, OrderQuantity = 1, UnitPrice = 1500.00m, SeriesNumber = 106, CreatedAt = DateTime.Now.AddDays(-1) },
                new { ItemId = 8, BillId = 5, OrderId = 1005, ProductId = 104, OrderQuantity = 1, UnitPrice = 300.00m, SeriesNumber = 107, CreatedAt = DateTime.Now.AddDays(-1) },
                new { ItemId = 9, BillId = 5, OrderId = 1005, ProductId = 102, OrderQuantity = 1, UnitPrice = 25.50m, SeriesNumber = 108, CreatedAt = DateTime.Now.AddDays(-1) }
            );

            // --- 6. Seed Data cho Invoice ---
            modelBuilder.Entity<Invoice>().HasData(
                new { InvoiceId = 1, BillId = 1, InvoiceNumber = 10001f, Tax = 155.10m, Total = 1706.10m, CreatedAt = DateTime.Now.AddDays(-4) },
                new { InvoiceId = 2, BillId = 2, InvoiceNumber = 10002f, Tax = 12.50m, Total = 137.50m, CreatedAt = DateTime.Now.AddDays(-3) },
                new { InvoiceId = 3, BillId = 3, InvoiceNumber = 10003f, Tax = 30.00m, Total = 330.00m, CreatedAt = DateTime.Now.AddDays(-2) },
                new { InvoiceId = 4, BillId = 4, InvoiceNumber = 10004f, Tax = 51.00m, Total = 561.00m, CreatedAt = DateTime.Now.AddDays(-1) },
                new { InvoiceId = 5, BillId = 5, InvoiceNumber = 10005f, Tax = 182.55m, Total = 2008.05m, CreatedAt = DateTime.Now }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}