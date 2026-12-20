
using TP2_EFCore.ViewModels;
using TP2_EFCore.Models;

namespace TP2_EFCore.Services;

public interface IRentalService
{
    Task<(bool Success, string Message)> Rent(
        int movieId,
        int customerId);

    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(
        int customerId);

    Task<List<RentalHistoryVm>> GetLastRentalsAsync(
        int customerId,
        int n);

    Task<List<Customer>> GetCustomersAsync();

    Task<int?> GetOrCreateCustomerAsync(string userId);

    Task<int?> GetCustomerIdForUserAsync(string userId);

    Task<RentalHistoryVm?> GetRentalDetailsForUserAsync(
        int rentalId,
        string userId);
}
