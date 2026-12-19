
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;
using TP2_EFCore.Data;

namespace TP2_EFCore.Repositories;

public class RentalRepository
    : GenericRepository<Rental, RentalDbContext>,
      IRentalRepository
{
    public RentalRepository(RentalDbContext context)
        : base(context)
    {
    }

    public async Task<List<Rental>> GetByCustomerIdAsync(
        int customerId)
    {
        return await _dbSet
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();
    }

    public async Task<List<Rental>> GetLastRentalsAsync(
        int customerId,
        int n)
    {
        return await _dbSet
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();
    }
}
