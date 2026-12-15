
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;
using System.Text.Json;

namespace TP2_EFCore.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Lire les genres depuis le fichier JSON
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "Seed",
            "genres.json"
        );

        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(path),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? new List<Genre>();

        // Seed des genres
        modelBuilder.Entity<Genre>().HasData(genres);

        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                Id = 1,
                Name = "Inception",
                GenreId = 3,
                IsAvailable = true
            },
            new Movie
            {
                Id = 2,
                Name = "Gladiator",
                GenreId = 1,
                IsAvailable = true
            },
            new Movie
            {
                Id = 3,
                Name = "Interstellar",
                GenreId = 3,
                IsAvailable = true
            }
        );
    }
}
