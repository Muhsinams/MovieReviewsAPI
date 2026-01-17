using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieReviewsAPI.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime ReleaseDate { get; set; }

        [Required]
        public string Genre { get; set; } = string.Empty;

        // Navigation property → A movie can have many reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}