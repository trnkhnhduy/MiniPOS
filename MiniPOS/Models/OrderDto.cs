using MiniPOS.Entities;

namespace MiniPOS.Models
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public ICollection<ItemDto> Items { get; set; } = new List<ItemDto>();
    }
}
