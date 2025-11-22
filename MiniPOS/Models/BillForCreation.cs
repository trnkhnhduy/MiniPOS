using System.ComponentModel.DataAnnotations;
namespace MiniPOS.Models
{
    public class BillForCreation
    {
        [Required]
        public int CustomerId { get; set; }
        [Required]
        public int OrderId { get; set; }
    }
}
