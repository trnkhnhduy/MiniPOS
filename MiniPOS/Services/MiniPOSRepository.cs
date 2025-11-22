using MiniPOS.DbContexts;
using MiniPOS.Entities;
using MiniPOS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MiniPOS.Implementations
{
    public class MiniPOSRepository : IMiniPOSRepository
    {
        private readonly MiniPOSContexts _context;
        private readonly ILogger<MiniPOSRepository> _logger;

        public MiniPOSRepository(MiniPOSContexts context, ILogger<MiniPOSRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // ===================================
        // 1. CHUNG (General Operations)
        // ===================================
        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                _logger.LogInformation($"[DB] SaveChangesAsync executed. Rows affected: {result}");
                return (result >= 0);
            }
            // ... (Xử lý ngoại lệ giữ nguyên) ...
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An unhandled critical error occurred during SaveChangesAsync.");
                return false;
            }
        }

        // ===================================
        // 2. CUSTOMER (Quản lý Khách hàng)
        // ===================================
        
        public async Task<IEnumerable<Customer>> GetCustomersAsync()
        {
            return await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
        }

        public async Task <(IEnumerable<Customer>,PaginationMetadata)>  GetCustomersAsync(string? name, string? searchQuery, int? pageNumber = 1, int? pageSize = 10)
        {

            //if(string.IsNullOrEmpty(name) && string.IsNullOrWhiteSpace(searchQuery))
            //{
            //    return await GetCustomersAsync();
            //} //Use for no filter
            var collection = _context.Customers as IQueryable<Customer>;
            if (!string.IsNullOrEmpty(name))
            {
                name = name.Trim();
                collection = collection.Where(c => c.FullName == name);
            }
            if(!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();
                collection = collection.Where(a => a.FullName.Contains(searchQuery) || (a.Address != null && a.Address.Contains(searchQuery)));

            }   
            var TotalCount = await collection.CountAsync();
            var paginationMetadata = new PaginationMetadata(TotalCount, pageSize?? 10, pageNumber?? 1);

            var collectionToReturn = await collection.OrderBy(c => c.FullName).Skip(pageSize?? 10 * (pageNumber?? 1 - 1)).Take(pageSize ?? 1).ToListAsync(); 
            return(collectionToReturn, paginationMetadata);
            //name = name.Trim();
            //return await _context.Customers 
            //    .Where(f  => f.FullName == name).OrderBy(f => f.FullName).ToListAsync(); // Sử dụng cho search
        }
        public async Task<Customer?> GetCustomerAsync(int customerid)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerid);
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        public void DeleteCustomer(Customer customer)
        {
            _context.Customers.Remove(customer);
        }

        public async Task<IEnumerable<Order>> GetOrdersForCustomerAsync(int customerId)
        {
            return await _context.Orders.Where(o => o.CustomerId == customerId).OrderByDescending(o => o.OrderId).ToListAsync();
        }

        public async Task<IEnumerable<Bill>> GetBillsForCustomerAsync(int customerId)
        {
            return await _context.Bills.Where(b => b.CustomerId == customerId).OrderByDescending(b => b.BillId).ToListAsync();
        }


        // ===================================
        // 3. PRODUCT (Quản lý Sản phẩm)
        // ===================================
        
 
        public async Task<Product?> GetProductAsync(int productid)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productid);
        }
        //Eager loading
        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            var query = _context.Products
              .Include(p => p.Items);

            var sql = query.ToQueryString();
            Console.WriteLine($"Generated SQL Query: {sql}");
            var result = await query.ToListAsync();
            return result;
        }

        //Explicit loading
        public async Task<IEnumerable<Product>> LoadItemExplicitlyAsync(int productid)
        {
            var product = await _context.Products.FindAsync(productid); // Gọi product lên trước
            if (product != null)
            {
                await _context.Entry(product)
                    .Collection(p => p.Items)
                    .LoadAsync();
                Console.WriteLine($"Product '{product.ProductName}' has {product.Items.Count} Items loaded."); // Chỉ gọi khi thực sự cần -> 2 truy vấn riêng biệt
            }
            var productQuery = _context.Products
                .Where(p => p.ProductId == productid);
            Console.WriteLine(productQuery.ToQueryString());
            var itemsQuery = _context.Items
                .Where(i => i.ProductId == productid);

            Console.WriteLine(itemsQuery.ToQueryString());

            // Return the product as a single-item list if found, or an empty list if not found
            if (product != null)
            {
                return new List<Product> { product };
            }
            else
            {
                return new List<Product>();
            }
        }

        ////Lazy loading
        //public async Task<IEnumerable<Product>> LoadItemLazilyAsync(int productid)
        //{
        //    var product = await _context.Products.FindAsync(productid); // Gọi product lên trước
        //    if (product != null)
        //    {
        //        var itemsCount = product.Items.Count; // Truy cập thuộc tính Items sẽ tự động load dữ liệu liên quan
        //        Console.WriteLine($"Product '{product.ProductName}' has {itemsCount} Items loaded."); // Chỉ gọi khi thực sự cần -> Truy vấn sẽ được thực hiện khi truy cập thuộc tính
        //        return new List<Product> { product! };
        //    }
        //    return new List<Product>();
        //}
        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
        }

        public void DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task<bool> ProductExistsAsync(int productId)
        {
            return await _context.Products.AnyAsync(p => p.ProductId == productId);
        }



        // ===================================
        // 4. ORDER (Quản lý Đơn hàng)
        // ===================================


        public async Task<IEnumerable<Order>> GetOrdersAsync()
        {
            
            return await _context.Orders
                .Include(o => o.Items) 
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();
        }


      

        public async Task<Order?> GetOrderAsync(int orderid, bool includeItems = false)
        {
            
            IQueryable<Order> collection = _context.Orders;

            
            if (includeItems)
            {
                collection = collection.Include(o => o.Items);
            }

            
            return await collection.FirstOrDefaultAsync(o => o.OrderId == orderid);
        }

        // ========================================================
        // 4. ORDER (Logic Transaction và Tồn kho)
        // ========================================================

        // 🚨 TRIỂN KHAI LOGIC NẮM BẮT LỖI VÀ TRỪ KHO
        public async Task<(bool Success, string Message)> CreateOrderAndManageStockAsync(Order order)
        {
            // Bắt đầu Transaction để đảm bảo nếu một bước thất bại, mọi thứ sẽ Rollback
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                
                _context.Orders.Add(order);

                
                foreach (var item in order.Items)
                {
                    
                    var product = await _context.Products.FindAsync(item.ProductId);

                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Product ID {item.ProductId} not found.");
                    }

                    
                    if (product.StockQuantity < item.OrderQuantity)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Not enough stock for Product {product.ProductName}. Requested: {item.OrderQuantity}, Available: {product.StockQuantity}");
                    }

                    
                    product.StockQuantity -= item.OrderQuantity;
                    
                }

                
                await _context.SaveChangesAsync();

                
                await transaction.CommitAsync();

                return (true, "Order created and stock updated successfully.");
            }
            catch (Exception ex)
            {
                
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Critical error during order creation/stock management. Transaction rolled back.");
                return (false, "A critical error occurred while saving the order and updating stock.");
            }
        }

        public void DeleteOrder(Order order)
        {
            _context.Orders.Remove(order);
        }


        // ===================================
        // 5. ITEM (Quản lý Dòng đơn hàng - Lồng)
        // ===================================

        public async Task<Item?> GetItemAsync(int productid, int itemid)
        {
            return await _context.Items.Where(p => p.ProductId == productid && p.ItemId == itemid).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Item>> GetItemsAsync(int productid)
        {
            return await _context.Items.Where(p => p.ProductId == productid).ToListAsync();
        }

        public void AddItemForProduct(int productId, Item item)
        {
            item.ProductId = productId;
            var existingItemsCount = _context.Items
        .AsNoTracking()
        .Where(i => i.ProductId == productId)
        .Count();
            item.SeriesNumber = existingItemsCount + 1;
            _context.Items.Add(item);
            _logger.LogInformation($"Item entity prepared for Order ID: {productId}.");
        }

        public void DeleteItem(Item item)
        {
            _context.Items.Remove(item);
        }

        // ===================================
        // 6. BILL (Quản lý Hóa đơn)
        // ===================================

        public async Task<IEnumerable<Bill>> GetBillsAsync()
        {
            return await _context.Bills
                
                .Include(b => b.Invoices)
                
                .Include(b => b.Order)
                    
                    .ThenInclude(o => o.Items)
                .OrderByDescending(b => b.BillId)
                .ToListAsync();
        }

        public async Task<Bill?> GetBillAsync(int billid, bool includeInvoice = false)
        {
            IQueryable<Bill> collection = _context.Bills;

            
            collection = collection.Include(b => b.Order)
                                    .ThenInclude(o => o.Items);

            
            if (includeInvoice)
            {
                collection = collection.Include(b => b.Invoices); 
            }

            return await collection.FirstOrDefaultAsync(b => b.BillId == billid);
        }

        public void AddBill(Bill bill)
        {
            _context.Bills.Add(bill);
        }

        public void DeleteBill(Bill bill)
        {
            _context.Bills.Remove(bill);
        }

        public async Task<bool> BillExistsAsync(int billId)
        {
            return await _context.Bills.AnyAsync(b => b.BillId == billId);
        }

        // ===================================
        // 7. INVOICE (Quản lý Phiếu chi/In - Lồng trong Bill)
        // ===================================
        
        public async Task<Invoice?> GetInvoiceForBillAsync(int billId)
        {
            return await _context.Invoices.FirstOrDefaultAsync(i => i.BillId == billId);
        }

        public void AddInvoiceForBill(int billId, Invoice invoice)
        {
            invoice.BillId = billId;
            _context.Invoices.Add(invoice);
        }

        public void DeleteInvoice(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
        }
    }
}