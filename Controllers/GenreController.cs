
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TP2_EFCore.Models;
using TP2_EFCore.Services;

namespace TP2_EFCore.Controllers;

[Authorize(Roles = "Admin")]
public class GenreController : Controller
{
    private readonly IGenreService _genreService;

    public GenreController(IGenreService genreService)
    {
        _genreService = genreService;
    }

    // INDEX : afficher tous les genres
    public async Task<IActionResult> Index()
    {
        var genres = await _genreService.GetAllGenresAsync();

        return View(genres);
    }

    // CREATE : afficher le formulaire
    public IActionResult Create()
    {
        return View();
    }

    // CREATE : enregistrer un nouveau genre
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid)
            return View(genre);

        await _genreService.CreateGenreAsync(genre);

        return RedirectToAction(nameof(Index));
    }
}
