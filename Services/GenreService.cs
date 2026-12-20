
using TP2_EFCore.Data;
using TP2_EFCore.Models;
using TP2_EFCore.Repositories;

namespace TP2_EFCore.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre, ApplicationDbContext>
        _genreRepository;

    public GenreService(
        IGenericRepository<Genre, ApplicationDbContext> genreRepository)
    {
        _genreRepository = genreRepository;
    }

    public async Task<List<Genre>> GetAllGenresAsync()
    {
        return await _genreRepository.GetAllAsync();
    }

    public async Task CreateGenreAsync(Genre genre)
    {
        await _genreRepository.AddAsync(genre);
        await _genreRepository.SaveChangesAsync();
    }
}
