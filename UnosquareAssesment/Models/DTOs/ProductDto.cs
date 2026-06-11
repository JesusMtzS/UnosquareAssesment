using System.ComponentModel.DataAnnotations;

namespace UnosquareAssesment.Models.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        
        public string Category { get; set; }
    }

    public class UpdateStockDto
    {
        [Required]
        public int StockAdjustment { get; set; }
    }
}
