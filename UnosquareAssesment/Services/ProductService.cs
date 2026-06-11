using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Models.Entities;
using UnosquareAssesment.Repositories;

namespace UnosquareAssesment.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetActiveProductsAsync(string? category = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            //throw new ArgumentException("Testing exception.");
            var products = await _productRepository.GetActiveProductsAsync(category, minPrice, maxPrice);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            if (createProductDto.Price <= 0)
                throw new ArgumentException("Price must be greater than zero.");
                
            if (createProductDto.Stock < 0)
                throw new ArgumentException("Stock cannot be negative.");

            var product = _mapper.Map<Product>(createProductDto);
            product.IsActive = true;

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> AdjustStockAsync(int id, int stockAdjustment)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null || !product.IsActive)
                throw new KeyNotFoundException($"Product with ID {id} not found or is inactive.");

            var newStock = product.Stock + stockAdjustment;
            if (newStock < 0)
                throw new InvalidOperationException("Stock adjustment would result in negative stock.");

            product.Stock = newStock;
            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task DeactivateProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found.");

            product.IsActive = false;
            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveChangesAsync();
        }
    }
}
