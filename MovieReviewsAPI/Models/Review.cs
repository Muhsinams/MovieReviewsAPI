using System;
using System.ComponentModel.DataAnnotations;

namespace MovieReviewsAPI.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign keys
        public int UserId { get; set; }
        public int MovieId { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public Movie? Movie { get; set; }
    }
}