namespace RecipeHub.Domain.Entities;

/// <summary>
/// Kategorie receptu (např. Polévky, Dezerty, Hlavní jídla).
/// Jeden recept patří do právě jedné kategorie (1:N).
/// </summary>
public class Category
{
    public int Id { get; set; }

    /// <summary>Název kategorie – povinný, max. 100 znaků.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Volitelný popis kategorie.</summary>
    public string? Description { get; set; }

    // Navigační vlastnost – recepty v této kategorii
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
