//using MiniPOS.Models;
//using System.Collections.Generic;

//namespace MiniPOS
//{

//    public class MiniPOSDataStore
//    {
//        internal static readonly object _miniposDataStore;

//        public List<CustomerDto> Customers { get; set; }
//        public List<ProductDto> Products { get; set; }
//        public List<OrderDto> Orders { get; set; }
//        public List<ItemDto> Items { get; set; }
//        public List<InvoiceDto> Invoices { get; set; }
//        public List<BillDto> Bills { get; set; }

//        public static MiniPOSDataStore Current { get; } = new MiniPOSDataStore();

//        public MiniPOSDataStore()
//        {
//            // --- 1. Products (Sản phẩm) ---
//            Products = new List<ProductDto>()
//            {
//                new ProductDto() { ProductId = 101, ProductName = "Laptop X",ProductCode = 1001, Price = 1500.00m },
//                new ProductDto() { ProductId = 102, ProductName = "Mouse Z",ProductCode = 1002, Price = 25.50m },
//                new ProductDto() { ProductId = 103, ProductName = "Keyboard Y",ProductCode = 1003, Price = 75.00m },
//                new ProductDto() { ProductId = 104, ProductName = "Monitor P",ProductCode = 1004, Price = 300.00m },
//                new ProductDto() { ProductId = 105, ProductName = "Webcam W",ProductCode = 1005, Price = 50.00m }
//            };

//            // --- 2. Customers (Khách hàng) ---
//            Customers = new List<CustomerDto>()
//            {
//                new CustomerDto() { CustomerId = 1, FullName = "Nguyễn Văn A", Phone = "0901xxxxxx", Address = "123 Đường A" },
//                new CustomerDto() { CustomerId = 2, FullName = "Trần Thị B", Phone = "0902xxxxxx", Address = "456 Đường B" },
//                new CustomerDto() { CustomerId = 3, FullName = "Lê Văn C", Phone = "0903xxxxxx", Address = "789 Đường C" },
//                new CustomerDto() { CustomerId = 4, FullName = "Phạm Thị D", Phone = "0904xxxxxx", Address = "321 Đường D" },
//                new CustomerDto() { CustomerId = 5, FullName = "Vũ Văn E", Phone = "0905xxxxxx", Address = "654 Đường E" }
//            };

//            // --- 3. Orders (Chỉ ID) ---
//            Orders = new List<OrderDto>()
//            {
//                new OrderDto() { OrderId = 1001 },
//                new OrderDto() { OrderId = 1002 },
//                new OrderDto() { OrderId = 1003 },
//                new OrderDto() { OrderId = 1004 },
//                new OrderDto() { OrderId = 1005 }
//            };

//            // --- 4. Items (Chi tiết đơn hàng) ---
//            // Lưu ý: Trong DataStore, Items thường được nhúng vào Bill, nhưng chúng ta vẫn tạo danh sách riêng
//            // để tái sử dụng chúng trong Bills, tương tự như cách bạn làm với PointOfInterest.
//            Items = new List<ItemDto>()
//            {
//                // Bill 1 (Tổng: 1551.00)
//                new ItemDto() { ItemId = 1, ProductId = 101, OrderId = 1001, OrderQuantity = 1, UnitPrice = 1500.00m },
//                new ItemDto() { ItemId = 2, ProductId = 102, OrderId = 1001, OrderQuantity = 2, UnitPrice = 25.50m },

//                // Bill 2 (Tổng: 125.00)
//                new ItemDto() { ItemId = 3, ProductId = 103,  OrderId = 1002, OrderQuantity = 1, UnitPrice = 75.00m },
//                new ItemDto() { ItemId = 4, ProductId = 105, OrderId = 1002, OrderQuantity = 1, UnitPrice = 50.00m },

//                // Bill 3 (Tổng: 300.00)
//                new ItemDto() { ItemId = 5, ProductId = 104, OrderId = 1003, OrderQuantity = 1, UnitPrice = 300.00m },

//                // Bill 4 (Tổng: 510.00)
//                new ItemDto() { ItemId = 6, ProductId = 102, OrderId = 1004, OrderQuantity = 20, UnitPrice = 25.50m },

//                // Bill 5 (Tổng: 1825.50)
//                new ItemDto() { ItemId = 7, ProductId = 101, OrderId = 1005, OrderQuantity = 1, UnitPrice = 1500.00m },
//                new ItemDto() { ItemId = 8, ProductId = 104, OrderId = 1005, OrderQuantity = 1, UnitPrice = 300.00m },
//                new ItemDto() { ItemId = 9, ProductId = 102, OrderId = 1005, OrderQuantity = 1, UnitPrice = 25.50m }
//            };

//            // --- 5. Bills (Giao dịch chính) ---
//            // Bills chứa Items, tương tự như CityDto chứa PointsOfInterestDto.
//            Bills = new List<BillDto>()
//            {
//                new BillDto()
//                {
//                    BillId = 1,
//                    CustomerId = 1,
//                    OrderId = 1001,
//                    Items = new List<ItemDto>() { Items[0], Items[1] } // Laptop X (1) + Mouse Z (2)
//                },
//                new BillDto()
//                {
//                    BillId = 2,
//                    CustomerId = 2,
//                    OrderId = 1002,
//                    Items = new List<ItemDto>() { Items[2], Items[3] } // Keyboard Y (1) + Webcam W (1)
//                },
//                new BillDto()
//                {
//                    BillId = 3,
//                    CustomerId = 3,
//                    OrderId = 1003,
//                    Items = new List<ItemDto>() { Items[4] } // Monitor P (1)
//                },
//                new BillDto()
//                {
//                    BillId = 4,
//                    CustomerId = 4,
//                    OrderId = 1004,
//                    Items = new List<ItemDto>() { Items[5] } // Mouse Z (20)
//                },
//                new BillDto()
//                {
//                    BillId = 5,
//                    CustomerId = 5,
//                    OrderId = 1005,
//                    Items = new List<ItemDto>() { Items[6], Items[7], Items[8] } // Laptop X (1) + Monitor P (1) + Mouse Z (1)
//                }
//            };

//            // --- 6. Invoices (Hóa đơn) ---
//            // Dữ liệu Invoice sử dụng Total và Tax đã tính toán từ Seed Data.
//            Invoices = new List<InvoiceDto>()
//            {
//                new InvoiceDto() { InvoiceId = 1, BillId = 1, InvoiceNumber = 10001f, Tax = 155.10m, Total = 1706.10m },
//                new InvoiceDto() { InvoiceId = 2, BillId = 2, InvoiceNumber = 10002f, Tax = 12.50m, Total = 137.50m },
//                new InvoiceDto() { InvoiceId = 3, BillId = 3, InvoiceNumber = 10003f, Tax = 30.00m, Total = 330.00m },
//                new InvoiceDto() { InvoiceId = 4, BillId = 4, InvoiceNumber = 10004f, Tax = 51.00m, Total = 561.00m },
//                new InvoiceDto() { InvoiceId     = 5, BillId = 5, InvoiceNumber = 10005f, Tax = 182.55m, Total = 2008.05m }
//            };
//        }
//    }
//}