namespace RecipeHub.Domain.Entities;

/// <summary>
/// Stravovací preference / dieta (např. Vegan, Vegetarian, GlutenFree).
/// Vztah s recepty je M:N přes vazební entitu RecipeDietaryPreference.
/// </summary>
public class DietaryPreference
{
    public int Id { get; set; }

    /// <summary>Název preference – povinný, max. 100 znaků.</summary>
    public string Name { get; set; } = string.Empty;

    // Navigační vlastnost – vazební záznamy
    public ICollection<RecipeDietaryPreference> RecipeDietaryPreferences { get; set; } = new List<RecipeDietaryPreference>();
}
