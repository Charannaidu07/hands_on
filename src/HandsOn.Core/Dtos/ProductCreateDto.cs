using System.ComponentModel.DataAnnotations;

namespace HandsOn.Core.Dtos
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150, ErrorMessage = "Product name cannot exceed 150 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 100000.0, ErrorMessage = "Price must be between 0.01 and 100,000.00.")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Stock quantity must be between 0 and 10,000.")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Category ID is required.")]
        public int CategoryId { get; set; }
    }
}
