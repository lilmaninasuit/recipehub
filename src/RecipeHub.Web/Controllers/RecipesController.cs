using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Constants;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;
using RecipeHub.Web.Helpers;
using RecipeHub.Web.Models.Recipes;

namespace RecipeHub.Web.Controllers;

/// <summary>
/// Řadič pro veřejné prohlížení, vyhledávání, tvorbu, editaci a mazání receptů a komentářů.
/// </summary>
public class RecipesController : Controller
{
    private readonly IRecipeService _recipeService;
    private readonly ICategoryService _categoryService;
    private readonly IIngredientService _ingredientService;
    private readonly IDietaryPreferenceService _preferenceService;
    private readonly ICommentService _commentService;

    public RecipesController(
        IRecipeService recipeService,
        ICategoryService categoryService,
        IIngredientService ingredientService,
        IDietaryPreferenceService preferenceService,
        ICommentService commentService)
    {
        _recipeService = recipeService;
        _categoryService = categoryService;
        _ingredientService = ingredientService;
        _preferenceService = preferenceService;
        _commentService = commentService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        int? categoryId,
        int[]? dietaryPreferenceIds,
        string? searchTerm,
        Difficulty? difficulty)
    {
        var prefIds = dietaryPreferenceIds ?? Array.Empty<int>();
        var model = new RecipeListViewModel
        {
            SearchTerm = searchTerm,
            SelectedCategoryId = categoryId,
            SelectedDifficulty = difficulty,
            SelectedDietaryPreferenceIds = prefIds.ToList(),
            Categories = await _categoryService.GetAllAsync(),
            DietaryPreferences = await _preferenceService.GetAllAsync(),
            Recipes = await _recipeService.GetAllAsync(categoryId, prefIds, searchTerm, difficulty)
        };

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole(Roles.Admin);

        var model = new RecipeDetailsViewModel
        {
            Recipe = recipe,
            CurrentUserId = currentUserId,
            IsAdmin = isAdmin,
            CanEdit = currentUserId is not null && (recipe.AuthorId == currentUserId || isAdmin)
        };

        return View(model);
    }

    [HttpGet]
    [Authorize]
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
    [Authorize]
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

        var newId = await _recipeService.CreateAsync(recipe, validIngredients, model.SelectedDietaryPreferenceIds);
        TempData["SuccessMessage"] = "Recept byl úspěšně vytvořen.";
        return RedirectToAction(nameof(Details), new { id = newId });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        if (!CanModify(recipe.AuthorId))
        {
            return Forbid();
        }

        var model = RecipeFormHelper.MapToFormViewModel(recipe);

        await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
        return View(model);
    }

    [HttpPost]
    [Authorize]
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
        var isAdmin = User.IsInRole(Roles.Admin);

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
            isAdmin);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Recept se nepodařilo upravit.");
            await RecipeFormHelper.PopulateLookupsAsync(model, _categoryService, _ingredientService, _preferenceService);
            return View(model);
        }

        TempData["SuccessMessage"] = "Recept byl úspěšně upraven.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        if (!CanModify(recipe.AuthorId))
        {
            return Forbid();
        }

        return View(recipe);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var result = await _recipeService.DeleteAsync(id, currentUserId, isAdmin);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = "Recept byl smazán.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int recipeId, string newCommentContent)
    {
        if (string.IsNullOrWhiteSpace(newCommentContent))
        {
            TempData["ErrorMessage"] = "Text komentáře nesmí být prázdný.";
            return RedirectToAction(nameof(Details), new { id = recipeId });
        }

        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _commentService.AddAsync(recipeId, authorId, newCommentContent);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Komentář byl přidán.";
        }

        return RedirectToAction(nameof(Details), new { id = recipeId });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int commentId, int recipeId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var result = await _commentService.DeleteAsync(commentId, currentUserId, isAdmin);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Komentář byl smazán.";
        }

        return RedirectToAction(nameof(Details), new { id = recipeId });
    }

    private bool CanModify(string authorId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return currentUserId is not null && (authorId == currentUserId || User.IsInRole(Roles.Admin));
    }
}
