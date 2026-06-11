using System.ComponentModel.DataAnnotations;

namespace UnosquareAssesment.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        
        public string Category { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
