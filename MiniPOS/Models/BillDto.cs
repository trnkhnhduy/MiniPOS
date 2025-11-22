using MiniPOS.Entities;

namespace MiniPOS.Models
{
    public class BillDto
    {
        public int BillId { get; set; }
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public ICollection<InvoiceDto> Invoices { get; set; } = new List<InvoiceDto>();
    }
}
