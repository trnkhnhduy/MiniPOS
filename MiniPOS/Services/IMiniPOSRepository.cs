using MiniPOS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MiniPOS.Services
{
    public interface IMiniPOSRepository
    {
        // ===================================
        // 1. CHUNG (General Operations)
        // ===================================
        Task<bool> SaveChangesAsync();

        // ===================================
        // 2. CUSTOMER (Quản lý Khách hàng)
        // ===================================
        Task<IEnumerable<Customer>> GetCustomersAsync();
        Task<(IEnumerable<Customer>,PaginationMetadata)> GetCustomersAsync(string? name, string? searchQuery, int? pageNumber, int? pageSize);
        Task<Customer?> GetCustomerAsync(int customerid);
        void AddCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        Task<IEnumerable<Order>> GetOrdersForCustomerAsync(int customerId);
        Task<IEnumerable<Bill>> GetBillsForCustomerAsync(int customerId);

        // ===================================
        // 3. PRODUCT (Quản lý Sản phẩm)
        // ===================================
        Task<IEnumerable<Product>> GetProductsAsync(); // Eager loading
        Task<IEnumerable<Product>> LoadItemExplicitlyAsync(int productid); // Explicit loading
        //Task<IEnumerable<Product>> LoadItemLazilyAsync(int productid); // Lazy loading
        Task<Product?> GetProductAsync(int productid);
        void AddProduct(Product product);
        void DeleteProduct(Product product);
        Task<bool> ProductExistsAsync(int productId);
        
        // ===================================
        // 4. ORDER (Quản lý Đơn hàng)
        // ===================================
        Task<IEnumerable<Order>> GetOrdersAsync();
        Task<Order?> GetOrderAsync(int orderid, bool includeItems = false);

        Task<(bool Success, string Message)> CreateOrderAndManageStockAsync(Order order);

        void DeleteOrder(Order order);

        // ===================================
        // 5. ITEM (Quản lý Dòng đơn hàng)
        // ===================================
        Task<IEnumerable<Item>> GetItemsAsync(int productId);
        Task<Item?> GetItemAsync(int productId, int itemId);
        void AddItemForProduct(int orderId, Item item);
        void DeleteItem(Item item);

        // ===================================
        // 6. BILL & INVOICE
        // ===================================
        Task<IEnumerable<Bill>> GetBillsAsync();
        Task<Bill?> GetBillAsync(int billid, bool includeInvoice = false);
        void AddBill(Bill bill);
        void DeleteBill(Bill bill);
        Task<bool> BillExistsAsync(int billId);
        Task<Invoice?> GetInvoiceForBillAsync(int billId);
        void AddInvoiceForBill(int billId, Invoice invoice);
        void DeleteInvoice(Invoice invoice);
    }
}