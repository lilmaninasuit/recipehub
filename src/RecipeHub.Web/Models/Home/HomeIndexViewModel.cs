using RecipeHub.Domain.Entities;

namespace RecipeHub.Web.Models.Home;

/// <summary>
/// ViewModel pro úvodní stránku RecipeHubu.
/// </summary>
public class HomeIndexViewModel
{
    public IReadOnlyList<Recipe> LatestRecipes { get; set; } = Array.Empty<Recipe>();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
}
