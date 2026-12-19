using TP2_EFCore.Models;

namespace TP2_EFCore.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieIdAsync(int movieId);
    Task AddAsync(Review review);
    Task<double> GetAverageRatingAsync(int movieId);
}