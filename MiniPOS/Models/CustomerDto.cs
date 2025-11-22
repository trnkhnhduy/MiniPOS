using MiniPOS.Entities;
using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public bool isActive = true;
        public string Phone { get; set; }
        public string Address { get; set; }
        //public ICollection<Bill> Bills { get; set; } = new List<Bill>();
    }
}
