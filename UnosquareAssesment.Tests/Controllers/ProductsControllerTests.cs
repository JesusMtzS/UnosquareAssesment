using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnosquareAssesment.Controllers;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Services;
using Xunit;

namespace UnosquareAssesment.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _controller = new ProductsController(_productServiceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WithListOfProducts()
        {
            // Arrange
            var mockProducts = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Product 1", Price = 10, Stock = 5, IsActive = true }
            };
            _productServiceMock.Setup(service => service.GetActiveProductsAsync(null, null, null))
                               .ReturnsAsync(mockProducts);

            // Act
            var result = await _controller.Get(null, null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Single(returnValue);
        }
    }
}
