
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;

namespace TP2_EFCore.Data;

public class AppIdentityDbContext
    : IdentityDbContext<ApplicationUser>
{
    public AppIdentityDbContext(
        DbContextOptions<AppIdentityDbContext> options)
        : base(options)
    {
    }
}
