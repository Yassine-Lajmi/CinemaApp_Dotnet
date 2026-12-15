
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2_EFCore.Models;
using TP2_EFCore.Services;

namespace TP2_EFCore.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalService _rentalService;

    private readonly ReviewService _reviewService;

    public MovieController(
        ApplicationDbContext db,
        RentalService rentalService,
        ReviewService reviewService)
    {
        _db = db;
        _rentalService = rentalService;
        _reviewService = reviewService;
    }

    
    public async Task<IActionResult> Index(
        string sortOrder,
        int page = 1,
        int pageSize = 5)
    {
        ViewBag.NameSortParm =
            sortOrder == "name" ? "name_desc" : "name";

        ViewBag.GenreSortParm =
            sortOrder == "genre" ? "genre_desc" : "genre";

        ViewBag.CurrentSort = sortOrder;
        ViewBag.CurrentPageSize = pageSize;

        // Requête de départ
        var movies = _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking();

        // Tri
        switch (sortOrder)
        {
            case "name":
                movies = movies.OrderBy(m => m.Name);
                break;

            case "name_desc":
                movies = movies.OrderByDescending(m => m.Name);
                break;

            case "genre":
                movies = movies.OrderBy(m => m.Genre!.Name);
                break;

            case "genre_desc":
                movies = movies.OrderByDescending(m => m.Genre!.Name);
                break;

            default:
                movies = movies.OrderBy(m => m.Id);
                break;
        }

        // Nombre total de films
        int totalMovies = await movies.CountAsync();

        // Pagination
        var result = await movies
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages =
            (int)Math.Ceiling(totalMovies / (double)pageSize);

        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        var reviews = await _reviewService.GetByMovieIdAsync(id);

        var average = await _reviewService.GetAverageRatingAsync(id);

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews,
            AverageRating = average,
            NewReview = new ReviewInputViewModel
            {
                MovieId = id
            }
        };

        var customers = await _rentalService.GetCustomersAsync();

        ViewBag.Customers = new SelectList(
            customers,
            "Id",
            "Name"
        );

        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            await LoadGenres();
            return View(movie);
        }

        movie.IsAvailable = true;

        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // EDIT : afficher le formulaire
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        await LoadGenres();

        return View(movie);
    }

    // EDIT : enregistrer les modifications
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadGenres();
            return View(movie);
        }

        _db.Movies.Update(movie);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // DELETE : afficher la confirmation
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _db.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    // DELETE : supprimer le film
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);

        if (movie != null)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var result = await _rentalService.Rent(movieId, customerId);

        if (!result.Success)
        {
            TempData["Error"] = result.Message;
        }
        else
        {
            TempData["Success"] = result.Message;
        }

        return RedirectToAction(nameof(Details), new { id = movieId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(
        [Bind(Prefix = "NewReview")] ReviewInputViewModel input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Veuillez vérifier les informations de votre avis.";
            return RedirectToAction(nameof(Details), new { id = input.MovieId });
        }

        var review = new Review
        {
            MovieId = input.MovieId,
            Rating = input.Rating,
            Comment = input.Comment,
            Tags = (input.TagsText ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries
                        | StringSplitOptions.TrimEntries)
                .ToList(),
            Spoiler = input.Spoiler,
            Language = input.Language
        };

        await _reviewService.AddAsync(review);
        TempData["Success"] = "Merci pour votre avis !";
        return RedirectToAction(nameof(Details), new { id = input.MovieId });
    }


    // Charger la liste des genres
    private async Task LoadGenres()
    {
        ViewBag.GenreId = new SelectList(
            await _db.Genres.ToListAsync(),
            "Id",
            "Name"
        );
    }
}
