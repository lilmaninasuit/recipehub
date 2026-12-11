using Microsoft.AspNetCore.Identity;

namespace RecipeHub.Infrastructure.Identity;

/// <summary>
/// Aplikační uživatel rozšiřující standardní IdentityUser o doplňující vlastnosti.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>Zobrazované jméno uživatele.</summary>
    public string? DisplayName { get; set; }
}
