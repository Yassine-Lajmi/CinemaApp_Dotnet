
using TP2_EFCore.Models;
using TP2_EFCore.Data;

namespace TP2_EFCore.Repositories;

public interface IRentalRepository
    : IGenericRepository<Rental, RentalDbContext>
{
    Task<List<Rental>> GetByCustomerIdAsync(int customerId);

    Task<List<Rental>> GetLastRentalsAsync(
        int customerId,
        int n);
}
