using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnimalShop.API.Models;
using AnimalShop.API.Data;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalShopDbContext _context;

        public AnimalsController(AnimalShopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals([FromQuery] string? category = null)
        {
            var query = _context.Animals.AsQueryable();
            
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(a => a.Category == category);
            }
            
            var animals = await query.ToListAsync();
            return Ok(animals);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> GetAnimal(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return NotFound(new { message = "Không tìm thấy động vật" });
            }
            return Ok(animal);
        }

        [HttpPost]
        public async Task<ActionResult<Animal>> CreateAnimal(Animal animal)
        {
            animal.CreatedDate = DateTime.Now;
            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAnimal), new { id = animal.Id }, animal);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnimal(int id, Animal animal)
        {
            if (id != animal.Id)
            {
                return BadRequest(new { message = "ID không khớp" });
            }

            var existing = await _context.Animals.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = "Không tìm thấy động vật" });
            }

            existing.Name = animal.Name;
            existing.Species = animal.Species;
            existing.Category = animal.Category;
            existing.Price = animal.Price;
            existing.Age = animal.Age;
            existing.Description = animal.Description;
            existing.ImageUrl = animal.ImageUrl;
            existing.Stock = animal.Stock;
            existing.IsAvailable = animal.IsAvailable;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return NotFound(new { message = "Không tìm thấy động vật" });
            }

            _context.Animals.Remove(animal);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Animal>>> SearchAnimals([FromQuery] string keyword)
        {
            var animals = await _context.Animals
                .Where(a => a.Name.Contains(keyword) ||
                           a.Species.Contains(keyword) ||
                           a.Description.Contains(keyword))
                .ToListAsync();

            return Ok(animals);
        }

        // Advanced Search & Filter
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Animal>>> FilterAnimals(
            [FromQuery] string? category = null,
            [FromQuery] string? species = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? minAge = null,
            [FromQuery] int? maxAge = null,
            [FromQuery] string? sortBy = "name",
            [FromQuery] string? order = "asc",
            [FromQuery] string? keyword = null)
        {
            var query = _context.Animals.AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(a => a.Category == category);
            }

            if (!string.IsNullOrEmpty(species))
            {
                query = query.Where(a => a.Species == species);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(a => a.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(a => a.Price <= maxPrice.Value);
            }

            if (minAge.HasValue)
            {
                query = query.Where(a => a.Age >= minAge.Value);
            }

            if (maxAge.HasValue)
            {
                query = query.Where(a => a.Age <= maxAge.Value);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(a => a.Name.Contains(keyword) ||
                                       a.Species.Contains(keyword) ||
                                       a.Description.Contains(keyword));
            }

            // Apply sorting
            query = sortBy?.ToLower() switch
            {
                "price" => order == "desc" ? query.OrderByDescending(a => a.Price) : query.OrderBy(a => a.Price),
                "age" => order == "desc" ? query.OrderByDescending(a => a.Age) : query.OrderBy(a => a.Age),
                "date" => order == "desc" ? query.OrderByDescending(a => a.CreatedDate) : query.OrderBy(a => a.CreatedDate),
                _ => order == "desc" ? query.OrderByDescending(a => a.Name) : query.OrderBy(a => a.Name)
            };

            var animals = await query.ToListAsync();
            return Ok(animals);
        }
    }
}

