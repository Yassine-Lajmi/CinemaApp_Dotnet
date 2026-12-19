using TP2_EFCore.Models;
using TP2_EFCore.ViewModels;

namespace TP2_EFCore.Services;

public interface IMovieService
{
    // I.4 - Opérations de base
    Task<List<Movie>> GetMoviesByGenreAsync(int genreId);

    Task<List<Movie>> GetAllMoviesOrderedAsync();

    Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId);

    Task<List<Movie>> GetAvailableMoviesByGenreAsync(
        int genreId,
        int page,
        int pageSize);

    // I.5 - Requêtes LINQ avancées
    Task<List<MovieListItemVm>> GetMovieListAsync();

    Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync();

    Task<List<Movie>> SearchAsync(
        string? keyword,
        int? genreId,
        bool onlyAvailable);

    Task<bool> CanDeleteGenreAsync(int genreId);

    Task<List<RentalHistoryVm>> GetLastRentalsAsync(
        int customerId,
        int n);

    Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(
        int top);

    Task<List<Movie>> GetNeverRentedMoviesAsync();

    Task<double> GetAverageRentalsPerCustomerAsync();

    string GetAvailableMoviesSql(
        int genreId,
        int page,
        int pageSize);
}