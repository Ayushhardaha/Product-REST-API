using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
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
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IGenericRepository<User>> _mockUserRepo;
        private readonly Mock<ILogger<AuthService>> _mockLogger;
        private readonly IConfiguration _configuration;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockUserRepo = new Mock<IGenericRepository<User>>();
            _mockLogger = new Mock<ILogger<AuthService>>();

            _mockUow.Setup(u => u.Repository<User>()).Returns(_mockUserRepo.Object);

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "TestSecretKeyThatIsAtLeast32CharactersLong!" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" },
                { "Jwt:AccessTokenExpirationMinutes", "15" },
                { "Jwt:RefreshTokenExpirationDays", "7" }
            };
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _service = new AuthService(_mockUow.Object, _configuration, _mockLogger.Object);
        }

        [Fact]
        public async Task LoginAsync_ReturnsNull_WhenUserNotFound()
        {
            // Arrange
            var request = new LoginRequestDto { Username = "nonexistent", Password = "password" };
            _mockUserRepo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            // Act
            var result = await _service.LoginAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_ReturnsNull_WhenPasswordIncorrect()
        {
            // Arrange
            var user = new User { Id = 1, Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword"), Role = "Admin" };
            var request = new LoginRequestDto { Username = "admin", Password = "WrongPassword" };
            _mockUserRepo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { user });

            // Act
            var result = await _service.LoginAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_ReturnsTokens_WhenCredentialsValid()
        {
            // Arrange
            var password = "Admin@123";
            var user = new User { Id = 1, Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword(password), Role = "Admin" };
            var request = new LoginRequestDto { Username = "admin", Password = password };
            _mockUserRepo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { user });
            _mockUow.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _service.LoginAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.False(string.IsNullOrEmpty(result.AccessToken));
            Assert.False(string.IsNullOrEmpty(result.RefreshToken));
            Assert.True(result.ExpiresAt > DateTime.UtcNow);
        }
    }
}
