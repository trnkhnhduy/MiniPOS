using System.ComponentModel.DataAnnotations;

namespace MiniPOS.Models
{
    public class ProductForCreation
    {
        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(50)]
        public string ProductName { get; set; }

        // Mã Sản phẩm: Bắt buộc 
        [Required(ErrorMessage = "Product code is required.")]
        public int ProductCode { get; set; }

        // Mô tả: Tùy chọn
        [MaxLength(50)]
        public string? ProductDescription { get; set; }
        [Required]
        public int StockQuantity { get; set; }

        // Giá: Bắt buộc
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
    }
}
