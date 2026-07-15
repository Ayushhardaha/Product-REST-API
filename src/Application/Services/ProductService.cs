using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProductService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResult<ProductDto>> GetAllProductsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Retrieving products page {Page} with size {PageSize}.", page, pageSize);
            var products = await _unitOfWork.Repository<Product>().GetAllAsync(page, pageSize, cancellationToken);
            var totalCount = await _unitOfWork.Repository<Product>().CountAsync(cancellationToken);

            return new PagedResult<ProductDto>
            {
                Items = _mapper.Map<IEnumerable<ProductDto>>(products),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Retrieving product with ID {ProductId}.", id);
            var product = await _unitOfWork.Repository<Product>()
                .GetByIdWithIncludesAsync(id, cancellationToken, p => p.Items);
            if (product == null) return null;
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating a new product: {ProductName}.", createProductDto.ProductName);
            var product = _mapper.Map<Product>(createProductDto);
            product.CreatedOn = DateTime.UtcNow;

            await _unitOfWork.Repository<Product>().AddAsync(product, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto updateProductDto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Updating product with ID {ProductId}.", id);
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update.", id);
                return false;
            }

            _mapper.Map(updateProductDto, product);
            product.ModifiedOn = DateTime.UtcNow;

            _unitOfWork.Repository<Product>().Update(product);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting product with ID {ProductId}.", id);
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for deletion.", id);
                return false;
            }

            _unitOfWork.Repository<Product>().Delete(product);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
