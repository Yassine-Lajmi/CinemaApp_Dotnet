
using TP2_EFCore.Models;

namespace TP2_EFCore.ViewModels
{
    public class ReviewsSectionViewModel
    {
        public List<Review> Reviews { get; set; } = new();

        public double? AverageRating { get; set; }

        public ReviewsStatus Status { get; set; }

        public string? ErrorMessage { get; set; }

        public string? ErrorType { get; set; }
    }

    public enum ReviewsStatus
    {
        Success,
        ConfigurationMissing,
        Unavailable
    }
}
