
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using TP2_EFCore.Models;
using TP2_EFCore.Services;

namespace TP2_EFCore.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movieService;
    private readonly ReviewService _reviewService;

    public MovieController(
        IMovieService movieService,
        ReviewService reviewService)
    {
        _movieService = movieService;
        _reviewService = reviewService;
    }

    // INDEX : afficher les films avec tri et pagination
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        string sortOrder,
        int page = 1,
        int pageSize = 5)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        ViewBag.NameSortParm =
            sortOrder == "name" ? "name_desc" : "name";

        ViewBag.GenreSortParm =
            sortOrder == "genre" ? "genre_desc" : "genre";

        ViewBag.CurrentSort = sortOrder;
        ViewBag.CurrentPageSize = pageSize;

        var result = await _movieService.GetMoviesPageAsync(
            sortOrder,
            page,
            pageSize
        );

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize
        );

        return View(result.Movies);
    }

    // DETAILS : afficher les détails d'un film et ses avis
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _movieService.GetMovieByIdAsync(id);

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

    // CREATE : afficher le formulaire
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View();
    }

    // CREATE : enregistrer un nouveau film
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

        await _movieService.CreateMovieAsync(movie);

        return RedirectToAction(nameof(Index));
    }

    // EDIT : afficher le formulaire
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _movieService.GetMovieByIdAsync(id);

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

        var result = await _movieService.UpdateMovieAsync(movie);

        switch (result)
        {
            case MovieUpdateResult.NotFound:
                return NotFound();

            case MovieUpdateResult.Conflict:
                ModelState.AddModelError(
                    string.Empty,
                    "Ce film a été modifié par un autre administrateur. " +
                    "Veuillez recharger la page avant de réessayer."
                );

                await LoadGenres();
                return View(movie);

            case MovieUpdateResult.Success:
                return RedirectToAction(nameof(Index));

            default:
                return StatusCode(500);
        }
    }

    // DELETE : afficher la confirmation
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _movieService.GetMovieByIdAsync(id);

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
        await _movieService.DeleteMovieAsync(id);

        return RedirectToAction(nameof(Index));
    }

    // ADD REVIEW : ajouter un avis
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(
        [Bind(Prefix = "NewReview")] ReviewInputViewModel input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] =
                "Veuillez vérifier les informations de votre avis.";

            return RedirectToAction(
                nameof(Details),
                new { id = input.MovieId }
            );
        }

        var review = new Review
        {
            MovieId = input.MovieId,
            Rating = input.Rating,
            Comment = input.Comment,
            Tags = (input.TagsText ?? "")
                .Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                )
                .ToList(),
            Spoiler = input.Spoiler,
            Language = input.Language
        };

        await _reviewService.AddAsync(review);

        TempData["Success"] = "Merci pour votre avis !";

        return RedirectToAction(
            nameof(Details),
            new { id = input.MovieId }
        );
    }

    // Charger les genres pour les listes déroulantes
    private async Task LoadGenres()
    {
        var genres = await _movieService.GetAllGenresAsync();

        ViewBag.GenreId = new SelectList(
            genres,
            "Id",
            "Name"
        );
    }
}
