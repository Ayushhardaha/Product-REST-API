using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Tests
{
    public class GenericRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericRepository<Product> _repository;

        public GenericRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new GenericRepository<Product>(_context);
        }

        [Fact]
        public async Task AddAsync_AddsEntityToDatabase()
        {
            // Arrange
            var product = new Product { ProductName = "Test Product", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow };

            // Act
            await _repository.AddAsync(product);
            await _context.SaveChangesAsync();

            // Assert
            var count = await _context.Products.CountAsync();
            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsCorrectEntity()
        {
            // Arrange
            var product = new Product { ProductName = "Find Me", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Act
            var retrieved = await _repository.GetByIdAsync(product.Id);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("Find Me", retrieved.ProductName);
        }

        [Fact]
        public async Task GetAllAsync_Paged_ReturnsCorrectSubset()
        {
            // Arrange
            for (int i = 1; i <= 15; i++)
            {
                _context.Products.Add(new Product { ProductName = $"Product {i}", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow });
            }
            await _context.SaveChangesAsync();

            // Act
            var paged = await _repository.GetAllAsync(2, 10);

            // Assert
            Assert.Equal(5, paged.Count());
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
