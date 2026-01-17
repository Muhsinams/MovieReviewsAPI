using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviewsAPI.Data;
using MovieReviewsAPI.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MovieReviewsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/movies?page=1&pageSize=5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetMovies(int page = 1, int pageSize = 5)
        {
            var movies = await _context.Movies
                .Include(m => m.Reviews)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = movies.Select(m => new
            {
                m.Id,
                m.Title,
                m.Description,
                m.ReleaseDate,
                m.Genre,
                AverageRating = m.Reviews.Any() ? m.Reviews.Average(r => r.Rating) : 0
            });

            return Ok(result);
        }

        // GET /api/movies/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMovie(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Reviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound(new { message = "Movie not found." });

            var result = new
            {
                movie.Id,
                movie.Title,
                movie.Description,
                movie.ReleaseDate,
                movie.Genre,
                AverageRating = movie.Reviews.Any() ? movie.Reviews.Average(r => r.Rating) : 0,
                Reviews = movie.Reviews.Select(r => new
                {
                    r.Id,
                    r.Rating,
                    r.Text,
                    r.CreatedAt,
                    User = new { r.User.Id, r.User.Name }
                })
            };

            return Ok(result);
        }

        // POST /api/movies (Protected)
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateMovie([FromBody] Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Title) ||
                string.IsNullOrWhiteSpace(movie.Genre))
            {
                return BadRequest(new { message = "Title and Genre are required." });
            }

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            var response = new
            {
                movie.Id,
                movie.Title,
                movie.Description,
                movie.ReleaseDate,
                movie.Genre,
                AverageRating = 0
            };

            return Ok(response);
        }
    }
}