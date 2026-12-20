
using TP2_EFCore.Models;

namespace TP2_EFCore.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllGenresAsync();

    Task CreateGenreAsync(Genre genre);
}
