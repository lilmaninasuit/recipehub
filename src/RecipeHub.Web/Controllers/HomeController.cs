using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Web.Models;
using RecipeHub.Web.Models.Home;

namespace RecipeHub.Web.Controllers;

public class HomeController : Controller
{
    private readonly IRecipeService _recipeService;
    private readonly ICategoryService _categoryService;

    public HomeController(IRecipeService recipeService, ICategoryService categoryService)
    {
        _recipeService = recipeService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var recipes = await _recipeService.GetAllAsync();
        var categories = await _categoryService.GetAllAsync();

        var model = new HomeIndexViewModel
        {
            LatestRecipes = recipes.Take(6).ToList(),
            Categories = categories
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
