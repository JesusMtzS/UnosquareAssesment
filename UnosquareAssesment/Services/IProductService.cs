using System.Collections.Generic;
using System.Threading.Tasks;
using UnosquareAssesment.Models.DTOs;

namespace UnosquareAssesment.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetActiveProductsAsync(string? category = null, decimal? minPrice = null, decimal? maxPrice = null);
        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
        Task<ProductDto> AdjustStockAsync(int id, int stockAdjustment);
        Task DeactivateProductAsync(int id);
    }
}
