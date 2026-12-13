namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// Přehledové počty entit pro hlavní stránku administrace.
/// </summary>
public class AdminDashboardViewModel
{
    public int CategoriesCount { get; set; }
    public int IngredientsCount { get; set; }
    public int DietaryPreferencesCount { get; set; }
    public int RecipesCount { get; set; }
    public int CommentsCount { get; set; }
    public int MealPlansCount { get; set; }
    public int UsersCount { get; set; }
}
