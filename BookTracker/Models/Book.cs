
using System;
using System.ComponentModel.DataAnnotations;

namespace BookTracker.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Author { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Genre { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Pages { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Хочу прочитать";

        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}
