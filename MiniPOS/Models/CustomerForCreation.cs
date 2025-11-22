using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class CustomerForCreation
    {
        [Required]
        [MaxLength(50)]
        public string FullName { get; set; } = string.Empty;
        [MaxLength(10)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Address { get; set; } = string.Empty;
        public bool isActive = true;
    }
}
