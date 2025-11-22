using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class InvoiceForCreation
    {
        [Required]
        public int BillId { get; set; }
        public float InvoiceNumber { get; set; }
        public decimal Tax { get; set; }
        //InvoiceNumber sẽ được sinh ra theo thứ tự

        //public decimal Total { get; set; } Total sẽ được tính ra 
    }
}
