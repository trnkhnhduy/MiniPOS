using MiniPOS.Entities;

namespace MiniPOS.Models
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int ProductCode { get; set; }
        public string? ProductDescription { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public ICollection<ItemDto> Items { get; set; } = new List<ItemDto>();
    }
}
