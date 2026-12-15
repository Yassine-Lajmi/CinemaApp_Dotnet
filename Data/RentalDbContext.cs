
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;

namespace TP2_EFCore.Data
{
    public class RentalDbContext : DbContext
    {
        public RentalDbContext(DbContextOptions<RentalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Customer>()
                .HasOne(c => c.MembershipType)
                .WithMany()
                .HasForeignKey(c => c.MembershipTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Rental>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            
            mb.Entity<MembershipType>().HasData(
                new MembershipType
                {
                    Id = 1,
                    Name = "Standard",
                    DiscountPercent = 0
                },
                new MembershipType
                {
                    Id = 2,
                    Name = "Premium",
                    DiscountPercent = 10
                },
                new MembershipType
                {
                    Id = 3,
                    Name = "Gold",
                    DiscountPercent = 20
                }
            );

            mb.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Name = "Amal Ben Salah",
                    Email = "amal@example.com",
                    MembershipTypeId = 2
                },
                new Customer
                {
                    Id = 2,
                    Name = "Youssef Trabelsi",
                    Email = "youssef@example.com",
                    MembershipTypeId = 1
                }
            );

        }
    }
}
