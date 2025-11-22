using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPOS.Entities
{
    public class Invoice: Audit 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InvoiceId { get; set; }
        [ForeignKey("BillId")]
        public Bill Bill { get; set; }
        public int BillId { get; set; }
        public float InvoiceNumber { get; set; }
        public decimal Tax { get; set; }

        public decimal Total { get; set; }


    }
}
