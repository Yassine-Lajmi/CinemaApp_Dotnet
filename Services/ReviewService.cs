using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using TP2_EFCore.Models;

namespace TP2_EFCore.Services
{
    public class ReviewService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReviewService> _logger;

        private IMongoClient? _client;
        private IMongoCollection<Review>? _reviews;

        public ReviewService(
            IConfiguration configuration,
            ILogger<ReviewService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(
                _configuration["MongoDb:ConnectionString"])
            &&
            !string.IsNullOrWhiteSpace(
                _configuration["MongoDb:Database"]);

        private IMongoCollection<Review> GetCollection()
        {
            if (!IsConfigured)
            {
                throw new InvalidOperationException(
                    "La configuration MongoDB est absente."
                );
            }

            if (_reviews == null)
            {
                var connectionString =
                    _configuration["MongoDb:ConnectionString"]!;

                var databaseName =
                    _configuration["MongoDb:Database"]!;

                // Création du client uniquement lors de la première utilisation
                _client ??= new MongoClient(connectionString);

                var database = _client.GetDatabase(databaseName);

                _reviews = database.GetCollection<Review>("Reviews");
            }

            return _reviews;
        }

        // Récupérer tous les avis d'un film
        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await GetCollection()
                .Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Insérer un avis
        public async Task AddAsync(Review review)
        {
            review.CreatedAt = DateTime.UtcNow;

            await GetCollection().InsertOneAsync(review);
        }

        // Calculer la moyenne des notes
        public async Task<double?> GetAverageRatingAsync(int movieId)
        {
            var ratings = await GetCollection()
                .Find(r => r.MovieId == movieId)
                .Project(r => r.Rating)
                .ToListAsync();

            if (ratings.Count == 0)
                return null;

            return ratings.Average();
        }
    }
}
