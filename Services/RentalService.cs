
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Data;
using TP2_EFCore.Models;

namespace TP2_EFCore.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalService(
            ApplicationDbContext catalog,
            RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }

        public async Task<(bool Success, string Message)> Rent(
            int movieId, int customerId)
        {
            // Vérifier que le client existe
            var customerExists = await _rental.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return (false, "Client introuvable.");

            // Réserver le film uniquement s'il est disponible
            var updated = await _catalog.Movies
                .Where(m => m.Id == movieId && m.IsAvailable)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.IsAvailable, false));

            if (updated == 0)
                return (false, "Film indisponible.");

            try
            {
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                };

                _rental.Rentals.Add(rental);
                await _rental.SaveChangesAsync();

                return (true, "Location effectuée avec succès.");
            }
            catch
            {
                // Compensation : remettre le film disponible
                await _catalog.Movies
                    .Where(m => m.Id == movieId && !m.IsAvailable)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(m => m.IsAvailable, true));

                return (false,
                    "Erreur lors de la location. Le film a été remis disponible.");
            }
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            return await _rental.Customers
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
