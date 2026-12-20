
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;
using TP2_EFCore.Data;

namespace TP2_EFCore.Repositories;

public class MovieRepository
    : GenericRepository<Movie, ApplicationDbContext>,
      IMovieRepository
{
    public MovieRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<Movie>> GetByGenreAsync(int genreId)
    {
        return await _dbSet
            .Where(m => m.GenreId == genreId)
            .Include(m => m.Genre)
            .ToListAsync();
    }

    public async Task<List<Movie>> GetAvailableAsync()
    {
        return await _dbSet
            .Where(m => m.IsAvailable)
            .Include(m => m.Genre)
            .ToListAsync();
    }

    public async Task<List<Movie>> GetByIdsAsync(
        IEnumerable<int> movieIds)
    {
        return await _dbSet
            .Where(m => movieIds.Contains(m.Id))
            .Include(m => m.Genre)
            .ToListAsync();
    }

    public void SetOriginalRowVersion(
        Movie movie,
        byte[] rowVersion)
    {
        _context.Entry(movie)
            .Property(m => m.RowVersion)
            .OriginalValue = rowVersion;
    }
}
