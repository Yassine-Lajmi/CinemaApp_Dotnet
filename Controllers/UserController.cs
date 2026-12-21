
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Models;
using TP2_EFCore.ViewModels;

namespace TP2_EFCore.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // Afficher la liste des utilisateurs
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();

        var userList = new List<UserListVm>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            userList.Add(new UserListVm
            {
                Id = user.Id,
                Email = user.Email ?? "",
                City = user.City,
                Role = roles.FirstOrDefault() ?? "Aucun rôle"
            });
        }

        return View(userList);
    }

    // Modifier le rôle d'un utilisateur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(
        string userId,
        string role)
    {
        // Vérifier que le rôle demandé est autorisé
        if (role != "Admin" && role != "Customer")
        {
            TempData["Error"] = "Rôle invalide.";
            return RedirectToAction(nameof(Index));
        }

        // Vérifier que le rôle existe
        if (!await _roleManager.RoleExistsAsync(role))
        {
            TempData["Error"] = "Ce rôle n'existe pas.";
            return RedirectToAction(nameof(Index));
        }

        // Rechercher l'utilisateur
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            TempData["Error"] = "Utilisateur introuvable.";
            return RedirectToAction(nameof(Index));
        }

        // Récupérer ses rôles actuels
        var currentRoles = await _userManager.GetRolesAsync(user);

        // Vérifier si le rôle demandé est déjà son seul rôle
        if (currentRoles.Count == 1 && currentRoles.Contains(role))
        {
            TempData["Success"] = "Aucune modification nécessaire.";
            return RedirectToAction(nameof(Index));
        }

        // Empêcher la rétrogradation du dernier administrateur
        if (currentRoles.Contains("Admin") && role == "Customer")
        {
            var allUsers = await _userManager.Users.ToListAsync();
            var adminCount = 0;

            foreach (var existingUser in allUsers)
            {
                if (await _userManager.IsInRoleAsync(existingUser, "Admin"))
                {
                    adminCount++;
                }
            }

            if (adminCount <= 1)
            {
                TempData["Error"] =
                    "Impossible de retirer le rôle du dernier administrateur.";

                return RedirectToAction(nameof(Index));
            }
        }

        // Ajouter le nouveau rôle avant de retirer les anciens
        var addedNewRole = false;

        if (!currentRoles.Contains(role))
        {
            var addResult = await _userManager.AddToRoleAsync(user, role);

            if (!addResult.Succeeded)
            {
                TempData["Error"] =
                    "Erreur lors de l'attribution du nouveau rôle.";

                return RedirectToAction(nameof(Index));
            }

            addedNewRole = true;
        }

        // Retirer les anciens rôles
        var removedRoles = new List<string>();

        foreach (var oldRole in currentRoles.Where(r => r != role))
        {
            var removeResult =
                await _userManager.RemoveFromRoleAsync(user, oldRole);

            if (!removeResult.Succeeded)
            {
                // Restaurer les rôles déjà retirés
                foreach (var removedRole in removedRoles)
                {
                    await _userManager.AddToRoleAsync(user, removedRole);
                }

                // Retirer le nouveau rôle si nécessaire
                if (addedNewRole)
                {
                    await _userManager.RemoveFromRoleAsync(user, role);
                }

                TempData["Error"] =
                    "Erreur lors de la modification des rôles.";

                return RedirectToAction(nameof(Index));
            }

            removedRoles.Add(oldRole);
        }

        TempData["Success"] =
            $"Le rôle de {user.Email} a été modifié en {role}.";

        return RedirectToAction(nameof(Index));
    }
}
