using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Tests
{
    public class UnitOfWorkTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly UnitOfWork _unitOfWork;

        public UnitOfWorkTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _unitOfWork = new UnitOfWork(_context);
        }

        [Fact]
        public void Repository_ReturnsSameInstance_ForSameEntityType()
        {
            // Act
            var repo1 = _unitOfWork.Repository<Product>();
            var repo2 = _unitOfWork.Repository<Product>();

            // Assert
            Assert.NotNull(repo1);
            Assert.Same(repo1, repo2);
        }

        [Fact]
        public async Task CompleteAsync_SavesChangesToDatabase()
        {
            // Arrange
            var repo = _unitOfWork.Repository<Product>();
            await repo.AddAsync(new Product { ProductName = "UOW Test", CreatedBy = "Admin", CreatedOn = DateTime.UtcNow });

            // Act
            var result = await _unitOfWork.CompleteAsync();

            // Assert
            Assert.Equal(1, result);
            Assert.Equal(1, await _context.Products.CountAsync());
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
