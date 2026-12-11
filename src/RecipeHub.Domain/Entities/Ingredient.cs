namespace RecipeHub.Domain.Entities;

/// <summary>
/// Katalog ingrediencí (sdílený seznam, ne závislý na konkrétním receptu).
/// Množství a jednotka jsou uloženy ve vazební entitě RecipeIngredient.
/// Vztah s recepty je M:N přes RecipeIngredient.
/// </summary>
public class Ingredient
{
    public int Id { get; set; }

    /// <summary>Název ingredience (např. "Mouka", "Vejce") – povinný, max. 200 znaků.</summary>
    public string Name { get; set; } = string.Empty;

    // Navigační vlastnost – záznamy v receptech
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
