
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Repositories;
using TP2_EFCore.Models;
using TP2_EFCore.ViewModels;

namespace TP2_EFCore.Services;

public class RentalService : IRentalService
{
    private readonly IRentalRepository _rentalRepository;
    private readonly IMovieRepository _movieRepository;
    private readonly ICustomerRepository _customerRepository;

    public RentalService(
        IRentalRepository rentalRepository,
        IMovieRepository movieRepository,
        ICustomerRepository customerRepository)
    {
        _rentalRepository = rentalRepository;
        _movieRepository = movieRepository;
        _customerRepository = customerRepository;
    }

    public async Task<(bool Success, string Message)> Rent(
        int movieId,
        int customerId)
    {
        var customer = await _customerRepository
            .GetByIdAsync(customerId);

        if (customer == null)
            return (false, "Client introuvable.");

        var movie = await _movieRepository
            .GetByIdAsync(movieId);

        if (movie == null)
            return (false, "Film introuvable.");

        if (!movie.IsAvailable)
            return (false, "Film indisponible.");

        try
        {
            movie.IsAvailable = false;
            _movieRepository.Update(movie);

            await _movieRepository.SaveChangesAsync();

            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            };

            await _rentalRepository.AddAsync(rental);
            await _rentalRepository.SaveChangesAsync();

            return (true, "Location effectuée avec succès.");
        }
        catch
        {
            movie.IsAvailable = true;
            _movieRepository.Update(movie);

            await _movieRepository.SaveChangesAsync();

            return (false, "Erreur lors de la location.");
        }
    }

    public async Task<List<RentalHistoryVm>>
        GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentalRepository
            .GetByCustomerIdAsync(customerId);

        var movieIds = rentals
            .Select(r => r.MovieId)
            .Distinct()
            .ToList();

        if (!movieIds.Any())
            return new List<RentalHistoryVm>();

        var movies = await _movieRepository
            .GetByIdsAsync(movieIds);

        var movieDictionary = movies.ToDictionary(m => m.Id);

        return rentals.Select(r => new RentalHistoryVm
        {
            MovieName = movieDictionary.TryGetValue(
                r.MovieId, out var movie)
                    ? movie.Name
                    : "Film introuvable",

            RentedAt = r.RentedAt

        }).ToList();
    }

    public async Task<List<RentalHistoryVm>>
        GetLastRentalsAsync(int customerId, int n)
    {
        var rentals = await _rentalRepository
            .GetLastRentalsAsync(customerId, n);

        var movieIds = rentals
            .Select(r => r.MovieId)
            .Distinct()
            .ToList();

        if (!movieIds.Any())
            return new List<RentalHistoryVm>();

        var movies = await _movieRepository
            .GetByIdsAsync(movieIds);

        var movieDictionary = movies.ToDictionary(m => m.Id);

        return rentals.Select(r => new RentalHistoryVm
        {
            MovieName = movieDictionary.TryGetValue(
                r.MovieId, out var movie)
                    ? movie.Name
                    : "Film introuvable",

            RentedAt = r.RentedAt

        }).ToList();
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        return await _customerRepository.GetAllAsync();
    }
}
