using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class ItemForCreation
    {
        //[Required]
        //public int BillId { get; set; }

        
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int OrderQuantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }
    }
}
