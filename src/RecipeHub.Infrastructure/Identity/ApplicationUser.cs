using Microsoft.AspNetCore.Identity;
using RecipeHub.Domain.Interfaces;

namespace RecipeHub.Infrastructure.Identity;

/// <summary>
/// Aplikační uživatel rozšiřující standardní IdentityUser o doplňující vlastnosti.
/// Implementuje doménové rozhraní IUser pro čistou vazbu v entitách.
/// </summary>
public class ApplicationUser : IdentityUser, IUser
{
    /// <summary>Zobrazované jméno uživatele.</summary>
    public string? DisplayName { get; set; }
}
