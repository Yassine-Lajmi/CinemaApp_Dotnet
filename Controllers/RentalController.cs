using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP2_EFCore.Models;
using TP2_EFCore.Services;
using TP2_EFCore.ViewModels;

namespace TP2_EFCore.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(
        IRentalService rentalService,
        UserManager<ApplicationUser> userManager)
    {
        _rentalService = rentalService;
        _userManager = userManager;
    }

    [HttpPost("/Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId)
    {
        // Récupérer l'utilisateur actuellement connecté
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        // Retrouver ou créer son Customer
        var customerId = await _rentalService
            .GetOrCreateCustomerAsync(userId);

        if (!customerId.HasValue)
        {
            TempData["Error"] =
                "Impossible de retrouver ou créer votre profil client.";

            return RedirectToAction(
                "Details", "Movie", new { id = movieId });
        }

        // Effectuer la location
        var result = await _rentalService.Rent(
            movieId,
            customerId.Value);

        if (result.Success)
        {
            TempData["Success"] = result.Message;
        }
        else
        {
            TempData["Error"] = result.Message;
        }

        return RedirectToAction(
            "Details", "Movie", new { id = movieId });
    }

    [HttpGet]
    public async Task<IActionResult> MyRentals()
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        // Retrouver le Customer associé à l'utilisateur
        var customerId = await _rentalService
            .GetCustomerIdForUserAsync(userId);

        // Si aucun Customer n'existe, afficher une liste vide
        if (!customerId.HasValue)
            return View(new List<RentalHistoryVm>());

        // Récupérer uniquement les locations de ce Customer
        var rentals = await _rentalService
            .GetRentalHistoryAsync(customerId.Value);

        return View(rentals);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var rental = await _rentalService
            .GetRentalDetailsForUserAsync(id, userId);

        // Location inexistante ou appartenant à un autre client
        if (rental == null)
            return NotFound();

        return View(rental);
    }
}