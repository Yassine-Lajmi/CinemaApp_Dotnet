
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Data;
using TP2_EFCore.Models;
using TP2_EFCore.Repositories;
using TP2_EFCore.ViewModels;

namespace TP2_EFCore.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movieRepository;
    private readonly IRentalRepository _rentalRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IGenericRepository<Genre, ApplicationDbContext>
        _genreRepository;
    private readonly IRentalService _rentalService;

    public MovieService(
        IMovieRepository movieRepository,
        IRentalRepository rentalRepository,
        ICustomerRepository customerRepository,
        IGenericRepository<Genre, ApplicationDbContext> genreRepository,
        IRentalService rentalService)
    {
        _movieRepository = movieRepository;
        _rentalRepository = rentalRepository;
        _customerRepository = customerRepository;
        _genreRepository = genreRepository;
        _rentalService = rentalService;
    }

    // ==========================================
    // I.4 - OPERATIONS DE BASE
    // ==========================================

    // 1. Films d'un genre choisi
    public async Task<List<Movie>> GetMoviesByGenreAsync(
        int genreId)
    {
        return await _movieRepository
            .GetByGenreAsync(genreId);
    }

    // 2. Tous les films triés par nom puis par genre
    public async Task<List<Movie>> GetAllMoviesOrderedAsync()
    {
        return await _movieRepository.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();
    }

    // 3. Récupérer les films par GenreId
    public async Task<List<Movie>> GetMoviesByGenreIdAsync(
        int genreId)
    {
        return await _movieRepository.Query()
            .Where(m => m.GenreId == genreId)
            .Include(m => m.Genre)
            .ToListAsync();
    }

    // 4. Films disponibles d'un genre avec tri et pagination
    private IQueryable<Movie> GetAvailableMoviesQuery(
        int genreId,
        int page,
        int pageSize)
    {
        return _movieRepository.Query()
            .Where(m =>
                m.GenreId == genreId &&
                m.IsAvailable)
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);
    }

    public async Task<List<Movie>>
        GetAvailableMoviesByGenreAsync(
            int genreId,
            int page,
            int pageSize)
    {
        if (page < 1 || pageSize < 1)
            throw new ArgumentException(
                "La page et la taille doivent être positives.");

        return await GetAvailableMoviesQuery(
            genreId, page, pageSize).ToListAsync();
    }

    // SQL généré pour la requête n°4
    public string GetAvailableMoviesSql(
        int genreId,
        int page,
        int pageSize)
    {
        return GetAvailableMoviesQuery(
            genreId, page, pageSize).ToQueryString();
    }

    // ==========================================
    // I.5 - REQUETES LINQ AVANCEES
    // ==========================================

    // 5. Projection avec Select
    public async Task<List<MovieListItemVm>> GetMovieListAsync()
    {
        return await _movieRepository.Query()
            .Select(m => new MovieListItemVm
            {
                Name = m.Name,
                GenreName = m.Genre!.Name,
                IsAvailable = m.IsAvailable
            })
            .ToListAsync();
    }

    // 6. Nombre de films par genre, y compris les genres vides
    public async Task<List<MovieCountByGenreVm>>
        GetMovieCountByGenreAsync()
    {
        var movieCounts = _movieRepository.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new
            {
                GenreId = g.Key,
                MovieCount = g.Count()
            });

        return await _genreRepository.Query()
            .GroupJoin(
                movieCounts,
                genre => genre.Id,
                count => count.GenreId,
                (genre, counts) => new MovieCountByGenreVm
                {
                    GenreName = genre.Name,
                    MovieCount = counts
                        .Select(c => c.MovieCount)
                        .FirstOrDefault()
                })
            .OrderByDescending(g => g.MovieCount)
            .ThenBy(g => g.GenreName)
            .ToListAsync();
    }

    // 7. Recherche avec filtres optionnels
    public async Task<List<Movie>> SearchAsync(
        string? keyword,
        int? genreId,
        bool onlyAvailable)
    {
        var query = _movieRepository.Query()
            .Include(m => m.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var search = keyword.Trim().ToLower();

            query = query.Where(m =>
                m.Name.ToLower().Contains(search));
        }

        if (genreId.HasValue)
        {
            query = query.Where(m =>
                m.GenreId == genreId.Value);
        }

        if (onlyAvailable)
        {
            query = query.Where(m => m.IsAvailable);
        }

        return await query
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    // 8. Vérifier si un genre peut être supprimé
    public async Task<bool> CanDeleteGenreAsync(int genreId)
    {
        var genre = await _genreRepository.GetByIdAsync(genreId);

        if (genre == null)
            return false;

        var movies = _movieRepository.Query();

        bool noMovieWithAny = !await movies
            .AnyAsync(m => m.GenreId == genreId);

        bool allMoviesAreOutsideGenre = await movies
            .AllAsync(m => m.GenreId != genreId);

        return noMovieWithAny && allMoviesAreOutsideGenre;
    }

    // 9. Les n dernières locations d'un client
    public async Task<List<RentalHistoryVm>> GetLastRentalsAsync(
        int customerId,
        int n)
    {
        if (n <= 0)
            return new List<RentalHistoryVm>();

        return await _rentalService.GetLastRentalsAsync(
            customerId, n);
    }

    // 10. Les films les plus loués
    public async Task<List<MostRentedMovieVm>>
        GetMostRentedMoviesAsync(int top)
    {
        if (top <= 0)
            return new List<MostRentedMovieVm>();

        // Regrouper les locations par MovieId
        var rentalCounts = await _rentalRepository.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new
            {
                MovieId = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        var movieIds = rentalCounts
            .Select(x => x.MovieId)
            .ToList();

        // Deuxième contexte : récupérer les films
        var movies = await _movieRepository
            .GetByIdsAsync(movieIds);

        var movieDictionary = movies.ToDictionary(m => m.Id);

        return rentalCounts
            .Where(x => movieDictionary.ContainsKey(x.MovieId))
            .Select(x => new MostRentedMovieVm
            {
                MovieName = movieDictionary[x.MovieId].Name,
                RentalCount = x.Count
            })
            .ToList();
    }

    // 11. Films jamais loués
    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedMovieIds = await _rentalRepository.Query()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        var allMovies = await _movieRepository.Query()
            .Include(m => m.Genre)
            .ToListAsync();

        // Except : éliminer les films déjà loués
        var neverRentedIds = allMovies
            .Select(m => m.Id)
            .Except(rentedMovieIds)
            .ToHashSet();

        return allMovies
            .Where(m => neverRentedIds.Contains(m.Id))
            .ToList();
    }

    // 12. Moyenne du nombre de locations par client
    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var customers = _customerRepository.Query();

        var rentals = _rentalRepository.Query();

        // GroupJoin conserve aussi les clients sans location
        var rentalCounts = customers
            .GroupJoin(
                rentals,
                customer => customer.Id,
                rental => rental.CustomerId,
                (customer, customerRentals) => new
                {
                    CustomerId = customer.Id,
                    RentalCount = customerRentals.Count()
                });

        var result = await rentalCounts
            .Select(x => (double)x.RentalCount)
            .DefaultIfEmpty(0)
            .AverageAsync();

        return result;
    }

    public async Task<(List<Movie> Movies, int TotalCount)>
    GetMoviesPageAsync(
        string? sortOrder,
        int page,
        int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 5;

        if (pageSize > 100)
            pageSize = 100;

        var query = _movieRepository.Query()
            .Include(m => m.Genre)
            .AsNoTracking();

        int totalCount = await query.CountAsync();

        query = sortOrder switch
        {
            "name" => query.OrderBy(m => m.Name),
            "name_desc" => query.OrderByDescending(m => m.Name),
            "genre" => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _ => query.OrderBy(m => m.Id)
        };

        var movies = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (movies, totalCount);
    }

    public async Task<Movie?> GetMovieByIdAsync(int id)
    {
        return await _movieRepository.Query()
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Genre>> GetAllGenresAsync()
    {
        return await _genreRepository.GetAllAsync();
    }

    public async Task CreateMovieAsync(Movie movie)
    {
        movie.IsAvailable = true;

        await _movieRepository.AddAsync(movie);

        await _movieRepository.SaveChangesAsync();
    }

    public async Task<MovieUpdateResult> UpdateMovieAsync(Movie movie)
    {
        var existingMovie = await _movieRepository
            .GetByIdAsync(movie.Id);

        if (existingMovie == null)
            return MovieUpdateResult.NotFound;

        // Vérifier la version envoyée par le formulaire
        if (movie.RowVersion == null)
            return MovieUpdateResult.Conflict;

        _movieRepository.SetOriginalRowVersion(
            existingMovie,
            movie.RowVersion);

        // Modifier uniquement les champs autorisés
        existingMovie.Name = movie.Name;
        existingMovie.GenreId = movie.GenreId;

        try
        {
            await _movieRepository.SaveChangesAsync();

            return MovieUpdateResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return MovieUpdateResult.Conflict;
        }
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        var movie = await _movieRepository.GetByIdAsync(id);

        if (movie == null)
            return false;

        _movieRepository.Remove(movie);

        await _movieRepository.SaveChangesAsync();

        return true;
    }
}
