using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviewsAPI.Data;
using MovieReviewsAPI.Models;
using MovieReviewsAPI.Models.Auth;
using MovieReviewsAPI.Services;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MovieReviewsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email already exists." });
            }

            using var sha = SHA256.Create();
            var passwordHash = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(request.Password)));

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = passwordHash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
                return Unauthorized(new { message = "Invalid email or password." });

            using var sha = SHA256.Create();
            var hashedPassword = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(request.Password)));

            if (user.PasswordHash != hashedPassword)
                return Unauthorized(new { message = "Invalid email or password." });

            var token = _jwtService.GenerateToken(user.Id, user.Email);
            return Ok(new { token });
        }


        
    }
}
