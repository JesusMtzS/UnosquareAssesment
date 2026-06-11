using System.Collections.Generic;
using System.Threading.Tasks;
using UnosquareAssesment.Models.Entities;

namespace UnosquareAssesment.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetActiveProductsAsync(string? category = null, decimal? minPrice = null, decimal? maxPrice = null);
    }
}
