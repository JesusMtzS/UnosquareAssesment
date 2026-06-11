using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnosquareAssesment.Helpers;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Services;
using static System.Net.Mime.MediaTypeNames;

namespace UnosquareAssesment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        private ExceptionHandler<ObjectResult> test = new ExceptionHandler<ObjectResult>();

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? category, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
        {
            //return await test.HandlerMethod(() =>
            //{
            //    return _productService.GetActiveProductsAsync(category, minPrice, maxPrice);
            //});
            var products = await _productService.GetActiveProductsAsync(category, minPrice, maxPrice);
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateProductDto createProductDto)
        {
            try
            {
                var product = await _productService.CreateProductAsync(createProductDto);
                return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> PatchStock(int id, [FromBody] UpdateStockDto updateStockDto)
        {
            try
            {
                var product = await _productService.AdjustStockAsync(id, updateStockDto.StockAdjustment);
                return Ok(product);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeactivateProductAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
