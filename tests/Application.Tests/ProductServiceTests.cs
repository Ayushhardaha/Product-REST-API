using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IGenericRepository<Product>> _mockRepo;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IGenericRepository<Product>>();
            _mockLogger = new Mock<ILogger<ProductService>>();

            _mockUow.Setup(u => u.Repository<Product>()).Returns(_mockRepo.Object);

            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();

            _service = new ProductService(_mockUow.Object, _mapper, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAllProductsAsync_ReturnsMappedPagedProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, ProductName = "Test", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow }
            };
            _mockRepo.Setup(r => r.GetAllAsync(1, 10, It.IsAny<CancellationToken>())).ReturnsAsync(products);
            _mockRepo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _service.GetAllProductsAsync(1, 10);

            // Assert
            Assert.Single(result.Items);
            Assert.Equal(1, result.TotalCount);
            Assert.Equal("Test", result.Items.First().ProductName);
        }

        [Fact]
        public async Task GetProductByIdAsync_ReturnsNull_WhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdWithIncludesAsync(1, It.IsAny<CancellationToken>(), It.IsAny<Expression<Func<Product, object>>[]>()))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _service.GetProductByIdAsync(1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetProductByIdAsync_ReturnsMappedProduct_WhenFound()
        {
            // Arrange
            var product = new Product { Id = 1, ProductName = "Test", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow };
            _mockRepo.Setup(r => r.GetByIdWithIncludesAsync(1, It.IsAny<CancellationToken>(), It.IsAny<Expression<Func<Product, object>>[]>()))
                .ReturnsAsync(product);

            // Act
            var result = await _service.GetProductByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test", result.ProductName);
        }

        [Fact]
        public async Task CreateProductAsync_SetsCreatedOnAndSaves()
        {
            // Arrange
            var createDto = new CreateProductDto { ProductName = "New Product", CreatedBy = "Admin" };
            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _mockUow.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _service.CreateProductAsync(createDto);

            // Assert
            Assert.Equal("New Product", result.ProductName);
            Assert.Equal("Admin", result.CreatedBy);
            _mockUow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteProductAsync_ReturnsFalse_WhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

            // Act
            var result = await _service.DeleteProductAsync(1);

            // Assert
            Assert.False(result);
        }
    }
}
