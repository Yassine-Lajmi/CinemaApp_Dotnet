
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;

namespace TP2_EFCore.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(
        DbContextOptions<RentalDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("rental");
    }
}
