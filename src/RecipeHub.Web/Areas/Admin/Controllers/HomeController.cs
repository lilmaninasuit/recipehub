using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Hlavní přehled (Dashboard) administrace RecipeHub.
/// </summary>
public class HomeController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IIngredientService _ingredientService;
    private readonly IDietaryPreferenceService _preferenceService;
    private readonly IRecipeService _recipeService;
    private readonly ICommentService _commentService;
    private readonly IMealPlanService _mealPlanService;
    private readonly IUserAdminService _userAdminService;

    public HomeController(
        ICategoryService categoryService,
        IIngredientService ingredientService,
        IDietaryPreferenceService preferenceService,
        IRecipeService recipeService,
        ICommentService commentService,
        IMealPlanService mealPlanService,
        IUserAdminService userAdminService)
    {
        _categoryService = categoryService;
        _ingredientService = ingredientService;
        _preferenceService = preferenceService;
        _recipeService = recipeService;
        _commentService = commentService;
        _mealPlanService = mealPlanService;
        _userAdminService = userAdminService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            CategoriesCount = (await _categoryService.GetAllAsync()).Count,
            IngredientsCount = (await _ingredientService.GetAllAsync()).Count,
            DietaryPreferencesCount = (await _preferenceService.GetAllAsync()).Count,
            RecipesCount = (await _recipeService.GetAllAsync()).Count,
            CommentsCount = (await _commentService.GetAllAsync()).Count,
            MealPlansCount = (await _mealPlanService.GetAllAsync()).Count,
            UsersCount = (await _userAdminService.GetAllUsersAsync()).Count
        };

        return View(model);
    }
}
