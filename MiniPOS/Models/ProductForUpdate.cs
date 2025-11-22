using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class ProductForUpdate
    {
        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(50)]
        public string ProductName { get; set; }

        public int ProductCode { get; set; }

        [MaxLength(50)]
        public string? ProductDescription { get; set; }

        public int StockQuantity { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
    }
}
