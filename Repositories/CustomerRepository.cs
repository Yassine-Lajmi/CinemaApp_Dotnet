using TP2_EFCore.Data;
using TP2_EFCore.Models;

namespace TP2_EFCore.Repositories;

public class CustomerRepository
    : GenericRepository<Customer, RentalDbContext>,
      ICustomerRepository
{
    public CustomerRepository(RentalDbContext context)
        : base(context)
    {
    }
}