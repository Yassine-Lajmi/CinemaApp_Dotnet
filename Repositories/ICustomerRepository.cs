using TP2_EFCore.Data;
using TP2_EFCore.Models;

namespace TP2_EFCore.Repositories;

public interface ICustomerRepository
    : IGenericRepository<Customer, RentalDbContext>
{
}