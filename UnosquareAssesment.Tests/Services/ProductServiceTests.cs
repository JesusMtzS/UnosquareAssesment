using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Models.Entities;
using UnosquareAssesment.Repositories;
using UnosquareAssesment.Services;
using Xunit;

namespace UnosquareAssesment.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _mapperMock = new Mock<IMapper>();
            _service = new ProductService(_productRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task CreateProductAsync_ValidProduct_ReturnsProductDto()
        {
            // Arrange
            var createDto = new CreateProductDto { Name = "Test Product", Price = 10, Stock = 5, Category = "Test" };
            var product = new Product { Id = 1, Name = "Test Product", Price = 10, Stock = 5, Category = "Test", IsActive = true };
            var productDto = new ProductDto { Id = 1, Name = "Test Product", Price = 10, Stock = 5, Category = "Test", IsActive = true };

            _mapperMock.Setup(m => m.Map<Product>(createDto)).Returns(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            
            _productRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Product>())).ReturnsAsync(product);

            // Act
            var result = await _service.CreateProductAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            _productRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Once);
            _productRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateProductAsync_NegativePrice_ThrowsArgumentException()
        {
            // Arrange
            var createDto = new CreateProductDto { Name = "Test Product", Price = -5, Stock = 5 };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProductAsync(createDto));
        }
    }
}
