namespace RecipeHub.Domain.Entities;

/// <summary>
/// Vazební entita M:N pro vztah mezi Recipe a DietaryPreference.
/// Umožňuje přiřadit receptu více stravovacích preferencí (např. Vegan, Bez lepku)
/// a preferencím vyhledat odpovídající recepty.
/// </summary>
public class RecipeDietaryPreference
{
    public int Id { get; set; }

    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }

    public int DietaryPreferenceId { get; set; }
    public DietaryPreference? DietaryPreference { get; set; }
}
