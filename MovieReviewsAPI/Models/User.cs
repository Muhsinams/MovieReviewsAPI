using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieReviewsAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Navigation property → A user can write many reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}