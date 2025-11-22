using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPOS.Entities
{
    public class Product: Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }
        [Required]
        [MaxLength(50)]
        public string ProductName { get; set; }
        public int ProductCode { get; set; }
        [MaxLength(50)]
        public string? ProductDescription { get; set; }
        public int StockQuantity { get; set; }

        public ICollection<Item> Items { get; set; } = new List<Item>();
        //public virtual ICollection<Item> Items { get; set; } = new List<Item>(); // dùng cho lazy loading

    }
}
