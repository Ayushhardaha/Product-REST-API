using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ItemService> _logger;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ItemService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResult<ItemDto>> GetItemsByProductIdAsync(int productId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Retrieving items for product {ProductId}, page {Page}.", productId, page);

            var allItems = await _unitOfWork.Repository<Item>()
                .FindAsync(i => i.ProductId == productId, cancellationToken);
            var itemsList = allItems.ToList();
            var totalCount = itemsList.Count;
            var pagedItems = itemsList.Skip((page - 1) * pageSize).Take(pageSize);

            return new PagedResult<ItemDto>
            {
                Items = _mapper.Map<IEnumerable<ItemDto>>(pagedItems),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<ItemDto?> GetItemByIdAsync(int productId, int itemId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Retrieving item {ItemId} for product {ProductId}.", itemId, productId);

            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(itemId, cancellationToken);
            if (item == null || item.ProductId != productId) return null;
            return _mapper.Map<ItemDto>(item);
        }

        public async Task<ItemDto> CreateItemAsync(int productId, CreateItemDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating item for product {ProductId}.", productId);

            // Verify product exists
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(productId, cancellationToken);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {productId} not found.");

            var item = _mapper.Map<Item>(dto);
            item.ProductId = productId;

            await _unitOfWork.Repository<Item>().AddAsync(item, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return _mapper.Map<ItemDto>(item);
        }

        public async Task<bool> UpdateItemAsync(int productId, int itemId, UpdateItemDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Updating item {ItemId} for product {ProductId}.", itemId, productId);

            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(itemId, cancellationToken);
            if (item == null || item.ProductId != productId) return false;

            _mapper.Map(dto, item);
            _unitOfWork.Repository<Item>().Update(item);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteItemAsync(int productId, int itemId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting item {ItemId} for product {ProductId}.", itemId, productId);

            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(itemId, cancellationToken);
            if (item == null || item.ProductId != productId) return false;

            _unitOfWork.Repository<Item>().Delete(item);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
