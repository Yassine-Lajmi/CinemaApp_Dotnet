
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Repositories;
using TP2_EFCore.Models;
using TP2_EFCore.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace TP2_EFCore.Services;

public class RentalService : IRentalService
{
    private readonly IRentalRepository _rentalRepository;
    private readonly IMovieRepository _movieRepository;
    private readonly ICustomerRepository _customerRepository;

    private readonly UserManager<ApplicationUser> _userManager;

    public RentalService(
        IRentalRepository rentalRepository,
        IMovieRepository movieRepository,
        ICustomerRepository customerRepository,
        UserManager<ApplicationUser> userManager)
    {
        _rentalRepository = rentalRepository;
        _movieRepository = movieRepository;
        _customerRepository = customerRepository;
        _userManager = userManager;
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

    public async Task<int?> GetOrCreateCustomerAsync(string userId)
    {
        // 1. Retrouver l'utilisateur Identity
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return null;

        // 2. Vérifier si un Customer lui est déjà associé
        if (user.CustomerId.HasValue)
        {
            var existingCustomer = await _customerRepository
                .GetByIdAsync(user.CustomerId.Value);

            if (existingCustomer != null)
                return existingCustomer.Id;
        }

        // 3. Créer un nouveau Customer
        var customer = new Customer
        {
            Name = user.Email ?? user.UserName ?? "Client",
            Email = user.Email,
            MembershipTypeId = 1 // Standard
        };

        try
        {
            // 4. Enregistrer le Customer dans RentalDbContext
            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();

            // 5. Enregistrer son identifiant dans Identity
            user.CustomerId = customer.Id;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                // Compensation : supprimer le Customer créé
                _customerRepository.Remove(customer);
                await _customerRepository.SaveChangesAsync();

                return null;
            }

            return customer.Id;
        }
        catch
        {
            // Éviter de conserver un Customer créé sans association
            if (customer.Id != 0)
            {
                _customerRepository.Remove(customer);
                await _customerRepository.SaveChangesAsync();
            }

            return null;
        }
    }

    public async Task<int?> GetCustomerIdForUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || !user.CustomerId.HasValue)
            return null;

        var customer = await _customerRepository
            .GetByIdAsync(user.CustomerId.Value);

        return customer?.Id;
    }
}
