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

    public UserController(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .Select(u => new UserListVm
            {
                Email = u.Email ?? "",
                City = u.City
            })
            .ToListAsync();

        return View(users);
    }
}