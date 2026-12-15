
using MongoDB.Driver;
using TP2_EFCore.Models;

namespace TP2_EFCore.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IMongoDatabase database)
        {
            _reviews = database.GetCollection<Review>("Reviews");
        }

        // Récupérer tous les avis d'un film
        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Insérer un avis
        public async Task AddAsync(Review review)
        {
            review.CreatedAt = DateTime.UtcNow;

            await _reviews.InsertOneAsync(review);
        }

        // Calculer la moyenne des notes
        public async Task<double?> GetAverageRatingAsync(int movieId)
        {
            var ratings = await _reviews
                .Find(r => r.MovieId == movieId)
                .Project(r => r.Rating)
                .ToListAsync();

            if (ratings.Count == 0)
                return null;

            return ratings.Average();
        }
    }
}
