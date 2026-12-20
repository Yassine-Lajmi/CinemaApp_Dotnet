
using Microsoft.AspNetCore.Identity;
using TP2_EFCore.Models;

namespace TP2_EFCore.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        var roleManager =
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Créer les rôles s'ils n'existent pas
        string[] roles = { "Admin", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Impossible de créer le rôle {role}.");
                }
            }
        }

        // 2. Récupérer les identifiants Admin depuis la configuration
        var adminEmail = configuration["Admin:Email"];
        var adminPassword = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new Exception(
                "Les identifiants Admin sont absents de la configuration.");
        }

        // 3. Rechercher le compte Admin
        var admin = await userManager.FindByEmailAsync(adminEmail);

        // 4. Créer le compte s'il n'existe pas
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                City = "Administration"
            };

            var result = await userManager.CreateAsync(
                admin,
                adminPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description));

                throw new Exception(
                    $"Impossible de créer le compte Admin : {errors}");
            }
        }

        // 5. Vérifier que le compte possède le rôle Admin
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Impossible d'attribuer le rôle Admin.");
            }
        }
    }
}
