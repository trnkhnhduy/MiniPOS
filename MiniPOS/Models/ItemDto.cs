namespace MiniPOS.Models
{
    public class ItemDto
    {
        public int ItemId { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        public int OrderQuantity { get; set; }
        public int SeriesNumber { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
