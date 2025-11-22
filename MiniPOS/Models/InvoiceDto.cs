namespace MiniPOS.Models
{
    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public int BillId { get; set; }
        public float InvoiceNumber { get; set; }
        public decimal Tax { get; set; }

        public decimal Total { get; set; }
    }
}
