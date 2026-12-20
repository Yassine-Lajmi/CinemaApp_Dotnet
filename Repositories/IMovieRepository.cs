
using TP2_EFCore.Models;
using TP2_EFCore.Data;

namespace TP2_EFCore.Repositories;

public interface IMovieRepository
    : IGenericRepository<Movie, ApplicationDbContext>
{
    Task<List<Movie>> GetByGenreAsync(int genreId);

    Task<List<Movie>> GetAvailableAsync();

    Task<List<Movie>> GetByIdsAsync(IEnumerable<int> movieIds);

    void SetOriginalRowVersion(Movie movie, byte[] rowVersion);
}
