using Microsoft.AspNetCore.Mvc;
using AnimalShop.API.Models;
using AnimalShop.API.Data;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        [HttpGet("animal/{animalId}")]
        public ActionResult<IEnumerable<Review>> GetReviewsByAnimal(int animalId)
        {
            var reviews = AnimalShopData.GetReviewsByAnimalId(animalId);
            return Ok(reviews);
        }

        [HttpPost]
        public ActionResult<Review> CreateReview(Review review)
        {
            if (review.Rating < 1 || review.Rating > 5)
            {
                return BadRequest(new { message = "Đánh giá phải từ 1 đến 5 sao" });
            }

            var animal = AnimalShopData.GetAnimalById(review.AnimalId);
            if (animal == null)
            {
                return NotFound(new { message = "Không tìm thấy động vật" });
            }

            var newReview = AnimalShopData.AddReview(review);
            return CreatedAtAction(nameof(GetReviewsByAnimal), new { animalId = review.AnimalId }, newReview);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteReview(int id)
        {
            var result = AnimalShopData.DeleteReview(id);
            if (!result)
            {
                return NotFound(new { message = "Không tìm thấy đánh giá" });
            }
            return NoContent();
        }

        [HttpGet("stats/{animalId}")]
        public ActionResult<object> GetReviewStats(int animalId)
        {
            var reviews = AnimalShopData.GetReviewsByAnimalId(animalId);
            if (!reviews.Any())
            {
                return Ok(new 
                { 
                    averageRating = 0.0,
                    totalReviews = 0,
                    ratingDistribution = new Dictionary<int, int>()
                });
            }

            var averageRating = reviews.Average(r => r.Rating);
            var ratingDistribution = reviews.GroupBy(r => r.Rating)
                .ToDictionary(g => g.Key, g => g.Count());

            return Ok(new
            {
                averageRating = Math.Round(averageRating, 1),
                totalReviews = reviews.Count(),
                ratingDistribution
            });
        }
    }
}
