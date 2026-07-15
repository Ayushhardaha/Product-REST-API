using Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<PagedResult<ItemDto>> GetItemsByProductIdAsync(int productId, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<ItemDto?> GetItemByIdAsync(int productId, int itemId, CancellationToken cancellationToken = default);
        Task<ItemDto> CreateItemAsync(int productId, CreateItemDto dto, CancellationToken cancellationToken = default);
        Task<bool> UpdateItemAsync(int productId, int itemId, UpdateItemDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteItemAsync(int productId, int itemId, CancellationToken cancellationToken = default);
    }
}
