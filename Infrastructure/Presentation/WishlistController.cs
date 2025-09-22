using DomainLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Shared;

namespace Presentation
{
    public class WishlistController:BaseController
    {
        private readonly StoreDbContext _dbContext;

        public WishlistController(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddToWishlist(AddWishlistDto dto)
        {
            var item = new WishlistItem { ProductId = dto.ProductId, UserId = dto.UserId };
            _dbContext.WishlistItems.Add(item);
            await _dbContext.SaveChangesAsync();
            return Ok(item);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetWishlist(string userId)
        {
            var list = await _dbContext.WishlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                .ToListAsync();

            return Ok(list.Select(w => new WishlistItemDto
            {
                ProductId = w.ProductId,
                ProductName = w.Product.Name,
                Price = w.Product.Price,
                AddedAt = w.AddedAt
            }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWishlist(int id)
        {
            var item = await _dbContext.WishlistItems.FindAsync(id);
            if (item == null) return NotFound();
            _dbContext.WishlistItems.Remove(item);
            await _dbContext.SaveChangesAsync();
            return Ok();
        }
    }
}
