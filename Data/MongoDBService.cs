
using MongoDB.Driver;
using TP2_EFCore.Models;

namespace TP2_EFCore.Data;

public class MongoDbService
{
    private readonly IMongoCollection<Review> _reviews;

    public MongoDbService(IConfiguration configuration)
    {
        var connectionString = configuration[
            "MongoDbSettings:ConnectionString"];

        var databaseName = configuration[
            "MongoDbSettings:DatabaseName"];

        var client = new MongoClient(connectionString);

        var database = client.GetDatabase(databaseName);

        _reviews = database.GetCollection<Review>("Reviews");
    }

    public async Task<List<Review>> GetReviewsAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .ToListAsync();
    }

    public async Task AddReviewAsync(Review review)
    {
        await _reviews.InsertOneAsync(review);
    }
}
