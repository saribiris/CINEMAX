using System.ComponentModel.DataAnnotations;

namespace CINEMAX.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Director { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Synopsis { get; set; } = string.Empty;

        [Display(Name = "Poster (URL)")]
        public string? PosterUrl { get; set; }

        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}
