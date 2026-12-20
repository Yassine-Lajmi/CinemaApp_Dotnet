
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Data;
using TP2_EFCore.Models;
using TP2_EFCore.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;


namespace TP2_EFCore.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;

    private readonly ReviewService _reviewService;

    public MovieController(
        ApplicationDbContext db,
        ReviewService reviewService)
    {
        _db = db;
        _reviewService = reviewService;
    }

    [AllowAnonymous]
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

    [AllowAnonymous]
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

        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View();
    }

    [Authorize(Roles = "Admin")]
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
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        await LoadGenres();

        return View(movie);
    }

    // EDIT : enregistrer les modifications
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,GenreId,RowVersion")] Movie movie)
    {
        if (id != movie.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadGenres();
            return View(movie);
        }

        // Récupérer le film existant depuis la base
        var existingMovie = await _db.Movies.FindAsync(id);

        if (existingMovie == null)
            return NotFound();

        // Utiliser la version envoyée par le formulaire
        // comme valeur originale pour la vérification de concurrence
        _db.Entry(existingMovie)
            .Property(m => m.RowVersion)
            .OriginalValue = movie.RowVersion;

        // Modifier uniquement les champs autorisés
        existingMovie.Name = movie.Name;
        existingMovie.GenreId = movie.GenreId;

        try
        {
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Ce film a été modifié par un autre administrateur. " +
                "Veuillez recharger la page avant de réessayer."
            );

            await LoadGenres();
            return View(movie);
        }
    }

    // DELETE : afficher la confirmation
    [Authorize(Roles = "Admin")]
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
    [Authorize(Roles = "Admin")]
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
