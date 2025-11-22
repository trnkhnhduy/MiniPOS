using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPOS.Entities
{
    public class Item: Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ItemId { get; set; }
       

        [ForeignKey("ProductId")]
        public Product Product { get; set; }
        //public virtual Product Product { get; set; } // dùng cho lazy loading 
        public int ProductId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        public int OrderId { get; set; }
        public int OrderQuantity { get; set; }
        public int SeriesNumber { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
