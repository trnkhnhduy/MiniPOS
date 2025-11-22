using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPOS.Entities
{
    public class Customer: Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FullName { get; set; }
        [MaxLength(10)]
        public string Phone { get; set; }
        [MaxLength(50)]
        public string Address { get; set; }
        public bool isActive = true;

        public ICollection<Bill> Bills { get; set; } = new List<Bill>();

    }
}
