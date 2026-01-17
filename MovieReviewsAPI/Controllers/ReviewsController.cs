using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviewsAPI.Data;
using MovieReviewsAPI.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MovieReviewsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: get logged-in userId from JWT
        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue("userId"));
        }


        // POST /api/reviews
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateReview([FromBody] Review reviewRequest)
        {
            var userId = GetUserId();

            // Check if user already reviewed this movie
            var existing = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == reviewRequest.MovieId);

            if (existing != null)
                return BadRequest(new { message = "You already reviewed this movie." });

            var review = new Review
            {
                Rating = reviewRequest.Rating,
                Text = reviewRequest.Text,
                MovieId = reviewRequest.MovieId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Review added successfully", review.Id });
        }

        // PUT /api/reviews/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateReview(int id, [FromBody] Review updateRequest)
        {
            var userId = GetUserId();

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return NotFound(new { message = "Review not found." });

            if (review.UserId != userId)
                return Forbid("You can only edit your own review.");

            review.Rating = updateRequest.Rating;
            review.Text = updateRequest.Text;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Review updated successfully." });
        }

        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = GetUserId();

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return NotFound(new { message = "Review not found." });

            if (review.UserId != userId)
                return Forbid("You can only delete your own review.");

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Review deleted successfully." });
        }

        // GET /api/reviews/movie/{movieId}
        [HttpGet("movie/{movieId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsForMovie(int movieId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.MovieId == movieId)
                .ToListAsync();

            var result = reviews.Select(r => new
            {
                r.Id,
                r.Rating,
                r.Text,
                r.CreatedAt,
                User = new { r.User.Id, r.User.Name }
            });

            return Ok(result);
        }
    }
}