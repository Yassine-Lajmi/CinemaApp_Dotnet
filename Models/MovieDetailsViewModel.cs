
using System.ComponentModel.DataAnnotations;

namespace TP2_EFCore.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new();

        public List<Review> Reviews { get; set; } = new();

        public double? AverageRating { get; set; }

        public ReviewInputViewModel NewReview { get; set; }
            = new();
    }

    public class ReviewInputViewModel
    {
        public int MovieId { get; set; }

        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Le commentaire est obligatoire.")]
        public string Comment { get; set; } = "";

        public string? TagsText { get; set; } 

        public bool Spoiler { get; set; }

        public string? Language { get; set; }
    }
}
