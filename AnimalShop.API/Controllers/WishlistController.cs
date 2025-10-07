using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnimalShop.API.Data;
using AnimalShop.API.Models;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly AnimalShopDbContext _context;

        public WishlistController(AnimalShopDbContext context)
        {
            _context = context;
        }

        // GET: api/wishlist/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Wishlist>>> GetUserWishlist(int userId)
        {
            var wishlist = await _context.Wishlists
                .Include(w => w.Animal)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedDate)
                .ToListAsync();

            return Ok(wishlist);
        }

        // POST: api/wishlist
        [HttpPost]
        public async Task<ActionResult<Wishlist>> AddToWishlist(Wishlist wishlist)
        {
            // Check if already exists
            var exists = await _context.Wishlists
                .AnyAsync(w => w.UserId == wishlist.UserId && w.AnimalId == wishlist.AnimalId);

            if (exists)
            {
                return BadRequest("Item already in wishlist");
            }

            wishlist.AddedDate = DateTime.Now;
            _context.Wishlists.Add(wishlist);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserWishlist), new { userId = wishlist.UserId }, wishlist);
        }

        // DELETE: api/wishlist/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWishlist(int id)
        {
            var wishlist = await _context.Wishlists.FindAsync(id);
            if (wishlist == null)
            {
                return NotFound();
            }

            _context.Wishlists.Remove(wishlist);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/wishlist/user/{userId}/animal/{animalId}
        [HttpDelete("user/{userId}/animal/{animalId}")]
        public async Task<IActionResult> RemoveByUserAndAnimal(int userId, int animalId)
        {
            var wishlist = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.AnimalId == animalId);

            if (wishlist == null)
            {
                return NotFound();
            }

            _context.Wishlists.Remove(wishlist);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/wishlist/check/{userId}/{animalId}
        [HttpGet("check/{userId}/{animalId}")]
        public async Task<ActionResult<bool>> CheckInWishlist(int userId, int animalId)
        {
            var exists = await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.AnimalId == animalId);

            return Ok(exists);
        }
    }
}
