namespace MiniPOS.Models
{
    public class OrderForCreation
    {
        public int CustomerId { get; set; }
        public ICollection<ItemForCreation> Items { get; set; }
    }
}
