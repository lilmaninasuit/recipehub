using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RecipeHub.Domain.Constants;
using RecipeHub.Domain.Entities;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Infrastructure.Data;

/// <summary>
/// Inicializuje databázi při startu aplikace:
/// aplikuje migrace, vytvoří výchozí role, účet administrátora (z User Secrets / env)
/// a základní číselníky kategorií, stravovacích preferencí a ingrediencí.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<RecipeHubDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));

        // Automatická aplikace případných čekajících migrací
        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager);
        await SeedAdminUserAsync(userManager, configuration, logger);
        await SeedCategoriesAsync(context);
        await SeedDietaryPreferencesAsync(context);
        await SeedIngredientsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = [Roles.Admin, Roles.User];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@recipehub.cz";
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is not null)
        {
            // Ujistíme se, že existující admin účet má roli Admin
            if (!await userManager.IsInRoleAsync(existingAdmin, Roles.Admin))
            {
                await userManager.AddToRoleAsync(existingAdmin, Roles.Admin);
            }
            return;
        }

        // Heslo nesmí být uloženo ve zdrojovém kódu ani v appsettings.json
        var adminPassword = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning(
                "Heslo pro výchozího administrátora (Seed:AdminPassword) není nastaveno v User Secrets ani v proměnných prostředí. Účet administrátora nebyl vytvořen.");
            return;
        }

        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            DisplayName = "Administrátor"
        };

        var createResult = await userManager.CreateAsync(adminUser, adminPassword);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            logger.LogError("Nepodařilo se vytvořit účet administrátora: {Errors}", errors);
            return;
        }

        await userManager.AddToRoleAsync(adminUser, Roles.Admin);
    }

    private static async Task SeedCategoriesAsync(RecipeHubDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Polévky", Description = "Teplé i studené polévky pro každé roční období." },
            new Category { Name = "Hlavní jídla", Description = "Syté obědy a večeře z masa, ryb i zeleniny." },
            new Category { Name = "Dezerty", Description = "Sladké pečivo, dorty a rychlé zákusky." },
            new Category { Name = "Saláty", Description = "Čerstvé zeleninové, těstovinové i luštěninové saláty." },
            new Category { Name = "Snídaně", Description = "Kaše, vajíčka, pomazánky a další ranní recepty." },
            new Category { Name = "Nápoje", Description = "Smoothie, domácí limonády a teplé nápoje." }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDietaryPreferencesAsync(RecipeHubDbContext context)
    {
        if (await context.DietaryPreferences.AnyAsync())
        {
            return;
        }

        var preferences = new[]
        {
            new DietaryPreference { Name = "Vegetariánské" },
            new DietaryPreference { Name = "Veganské" },
            new DietaryPreference { Name = "Bez lepku" },
            new DietaryPreference { Name = "Bez laktózy" },
            new DietaryPreference { Name = "Nízkosacharidové" },
            new DietaryPreference { Name = "Vysokobílkovinné" }
        };

        await context.DietaryPreferences.AddRangeAsync(preferences);
        await context.SaveChangesAsync();
    }

    private static async Task SeedIngredientsAsync(RecipeHubDbContext context)
    {
        if (await context.Ingredients.AnyAsync())
        {
            return;
        }

        var ingredients = new[]
        {
            new Ingredient { Name = "Hladká mouka" },
            new Ingredient { Name = "Vejce" },
            new Ingredient { Name = "Mléko" },
            new Ingredient { Name = "Máslo" },
            new Ingredient { Name = "Cukr" },
            new Ingredient { Name = "Sůl" },
            new Ingredient { Name = "Pepř" },
            new Ingredient { Name = "Česnek" },
            new Ingredient { Name = "Cibule" },
            new Ingredient { Name = "Olivový olej" },
            new Ingredient { Name = "Rajčata" },
            new Ingredient { Name = "Kuřecí prsa" },
            new Ingredient { Name = "Rýže" },
            new Ingredient { Name = "Brambory" },
            new Ingredient { Name = "Těstoviny" }
        };

        await context.Ingredients.AddRangeAsync(ingredients);
        await context.SaveChangesAsync();
    }
}
