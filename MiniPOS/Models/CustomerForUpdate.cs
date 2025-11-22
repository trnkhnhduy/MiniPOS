using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class CustomerForUpdate
    {
        [Required(ErrorMessage = "You should provie a name value.")]
        [MaxLength(50)]
        public string FullName { get; set; } = string.Empty;
        [MaxLength(10)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Address { get; set; } = string.Empty;
        public bool isActive = true;
    }
}
