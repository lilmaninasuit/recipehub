using RecipeHub.Domain.Enums;
using RecipeHub.Domain.Interfaces;

namespace RecipeHub.Domain.Entities;

/// <summary>
/// Hlavní entita receptu.
/// Vztahy:
///   - N:1 Category (každý recept má jednu kategorii)
///   - 1:N RecipeIngredient (ingredience přes vazební tabulku)
///   - M:N DietaryPreference přes RecipeDietaryPreference
///   - 1:N Comment
///   - 1:N MealPlanEntry (recept může být v mnoha jídelníčcích)
/// AuthorId je string – odpovídá IdentityUser.Id (nastaven v Infrastructure).
/// </summary>
public class Recipe
{
    public int Id { get; set; }

    /// <summary>Název receptu – povinný, max. 200 znaků.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Krátký popis receptu.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Podrobný postup přípravy.
    /// Bude validován vlastním atributem [MinWords] ve Web vrstvě.
    /// </summary>
    public string Instructions { get; set; } = string.Empty;

    /// <summary>Doba přípravy v minutách.</summary>
    public int PreparationMinutes { get; set; }

    /// <summary>Obtížnost receptu – enum Easy/Medium/Hard.</summary>
    public Difficulty Difficulty { get; set; }

    /// <summary>URL obrázku receptu (volitelné).</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Datum a čas vytvoření receptu (UTC).</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Cizí klíče ────────────────────────────────────────────────────────────

    /// <summary>FK → Category (povinné).</summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// FK → ApplicationUser.Id (string, formát Identity).
    /// Autor receptu – nastaveno přes IdentityUser v Infrastructure.
    /// </summary>
    public string AuthorId { get; set; } = string.Empty;

    // ── Navigační vlastnosti ──────────────────────────────────────────────────

    public Category? Category { get; set; }

    /// <summary>Navigační vlastnost na autora receptu (přes doménové rozhraní IUser).</summary>
    public IUser? Author { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public ICollection<RecipeDietaryPreference> RecipeDietaryPreferences { get; set; } = new List<RecipeDietaryPreference>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<MealPlanEntry> MealPlanEntries { get; set; } = new List<MealPlanEntry>();
}
