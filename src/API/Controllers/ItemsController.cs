using Application.DTOs;
using Application.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/products/{productId}/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }

        /// <summary>
        /// Gets all items for a specific product with pagination.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(int productId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            if (pageSize > 50) pageSize = 50;
            if (page < 1) page = 1;
            var items = await _itemService.GetItemsByProductIdAsync(productId, page, pageSize, cancellationToken);
            return Ok(items);
        }

        /// <summary>
        /// Gets a specific item by ID within a product.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int productId, int id, CancellationToken cancellationToken = default)
        {
            var item = await _itemService.GetItemByIdAsync(productId, id, cancellationToken);
            if (item == null) return NotFound();
            return Ok(item);
        }

        /// <summary>
        /// Creates a new item for a product. Requires authentication.
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(int productId, [FromBody] CreateItemDto dto, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var item = await _itemService.CreateItemAsync(productId, dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { productId, id = item.Id }, item);
        }

        /// <summary>
        /// Updates an existing item. Requires authentication.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int productId, int id, [FromBody] UpdateItemDto dto, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _itemService.UpdateItemAsync(productId, id, dto, cancellationToken);
            if (!updated) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Deletes an item. Requires authentication.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int productId, int id, CancellationToken cancellationToken = default)
        {
            var deleted = await _itemService.DeleteItemAsync(productId, id, cancellationToken);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
