using API.Controllers;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace API.Tests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _mockService;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockService = new Mock<IProductService>();
            _controller = new ProductsController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithPagedProducts()
        {
            // Arrange
            var pagedResult = new PagedResult<ProductDto>
            {
                Items = new List<ProductDto> { new ProductDto { Id = 1, ProductName = "Test" } },
                Page = 1,
                PageSize = 10,
                TotalCount = 1
            };
            _mockService.Setup(s => s.GetAllProductsAsync(1, 10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetAll(1, 10, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<ProductDto>>(okResult.Value);
            Assert.Single(returnValue.Items);
        }

        [Fact]
        public async Task GetById_ReturnsOkResult_WhenProductExists()
        {
            // Arrange
            var product = new ProductDto { Id = 1, ProductName = "Test" };
            _mockService.Setup(s => s.GetProductByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.GetById(1, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<ProductDto>(okResult.Value);
            Assert.Equal("Test", returnValue.ProductName);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
        {
            // Arrange
            _mockService.Setup(s => s.GetProductByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProductDto?)null);

            // Act
            var result = await _controller.GetById(99, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithProduct()
        {
            // Arrange
            var createDto = new CreateProductDto { ProductName = "New", CreatedBy = "Admin" };
            var productDto = new ProductDto { Id = 1, ProductName = "New", CreatedBy = "Admin" };
            _mockService.Setup(s => s.CreateProductAsync(createDto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(productDto);

            // Act
            var result = await _controller.Create(createDto, CancellationToken.None);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);
            var returnValue = Assert.IsType<ProductDto>(createdResult.Value);
            Assert.Equal("New", returnValue.ProductName);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenProductDoesNotExist()
        {
            // Arrange
            var dto = new UpdateProductDto { ProductName = "Updated", ModifiedBy = "Admin" };
            _mockService.Setup(s => s.UpdateProductAsync(99, dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(99, dto, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenSuccessful()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteProductAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(1, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}
