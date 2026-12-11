using RecipeHub.Domain.Interfaces;

namespace RecipeHub.Domain.Entities;

/// <summary>
/// Jídelníček uživatele (např. týdenní plán stravování).
/// Jídelníčky jsou soukromé – přístupné pouze svému vlastníkovi (OwnerId) nebo administrátorovi.
/// Vazby:
///   - 1:N MealPlanEntry (jednotlivá jídla naplánovaná v rámci jídelníčku)
/// </summary>
public class MealPlan
{
    public int Id { get; set; }

    /// <summary>Název jídelníčku (např. "Plán na hubnutí - 1. týden").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Počáteční datum období jídelníčku (např. pondělí daného týdne).</summary>
    public DateTime WeekStart { get; set; }

    /// <summary>
    /// ID vlastníka jídelníčku (IdentityUser / ApplicationUser).
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    // ── Navigační vlastnosti ──────────────────────────────────────────────────
    /// <summary>Navigační vlastnost na vlastníka jídelníčku (přes doménové rozhraní IUser).</summary>
    public IUser? Owner { get; set; }

    public ICollection<MealPlanEntry> Entries { get; set; } = new List<MealPlanEntry>();
}
