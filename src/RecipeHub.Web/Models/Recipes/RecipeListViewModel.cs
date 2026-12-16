using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;

namespace RecipeHub.Web.Models.Recipes;

/// <summary>
/// ViewModel pro přehled receptů s filtry (kategorie, preference, hledaný text).
/// </summary>
public class RecipeListViewModel
{
    public string? SearchTerm { get; set; }
    public int? SelectedCategoryId { get; set; }
    public Difficulty? SelectedDifficulty { get; set; }
    public List<int> SelectedDietaryPreferenceIds { get; set; } = new();

    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<DietaryPreference> DietaryPreferences { get; set; } = Array.Empty<DietaryPreference>();
    public IReadOnlyList<Recipe> Recipes { get; set; } = Array.Empty<Recipe>();
}
