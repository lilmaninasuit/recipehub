using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Helpers;
using RecipeHub.Web.Models.Recipes;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa všech receptů v systému.
/// </summary>
public class RecipesController : AdminBaseController
{
    private readonly IRecipeService _recipeService;
    private readonly ICategoryService _categoryService;
    private readonly IIngredientService _ingredientService;
    private readonly IDietaryPreferenceService _preferenceService;

    public RecipesController(
        IRecipeService recipeService,
        ICategoryService categoryService,
        IIngredientService ingredientService,
        IDietaryPreferenceService preferenceService)
    {
        _recipeService = recipeService;
        _categoryService = categoryService;
        _ingredientService = ingredientService;
        _preferenceService = preferenceService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var recipes = await _recipeService.GetAllAsync();
        return View(recipes);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new RecipeFormViewModel
        {
            Ingredients = new List<RecipeIngredientInputViewModel> { new() }
        };

        await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecipeFormViewModel model)
    {
        var validIngredients = RecipeFormHelper.ValidateAndExtractIngredients(model, ModelState);
        if (!ModelState.IsValid)
        {
            await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
            return View(model);
        }

        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var recipe = new Recipe
        {
            Title = model.Title,
            Description = model.Description,
            Instructions = model.Instructions,
            PreparationMinutes = model.PreparationMinutes,
            Difficulty = model.Difficulty,
            ImageUrl = model.ImageUrl,
            CategoryId = model.CategoryId,
            AuthorId = authorId
        };

        await _recipeService.CreateAsync(recipe, validIngredients, model.SelectedDietaryPreferenceIds);
        TempData["SuccessMessage"] = "Recept byl vytvořen.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        var model = RecipeFormHelper.MapToFormViewModel(recipe);
        await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecipeFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var validIngredients = RecipeFormHelper.ValidateAndExtractIngredients(model, ModelState);
        if (!ModelState.IsValid)
        {
            await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
            return View(model);
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var recipe = new Recipe
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            Instructions = model.Instructions,
            PreparationMinutes = model.PreparationMinutes,
            Difficulty = model.Difficulty,
            ImageUrl = model.ImageUrl,
            CategoryId = model.CategoryId
        };

        var result = await _recipeService.UpdateAsync(
            recipe,
            validIngredients,
            model.SelectedDietaryPreferenceIds,
            currentUserId,
            isAdmin: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Recept se nepodařilo upravit.");
            await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
            return View(model);
        }

        TempData["SuccessMessage"] = "Recept byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _recipeService.DeleteAsync(id, currentUserId, isAdmin: true);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Recept byl smazán.";
        }

        return RedirectToAction(nameof(Index));
    }
}
