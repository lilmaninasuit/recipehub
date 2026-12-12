using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Constants;
using RecipeHub.Domain.Entities;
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
    public async Task<IActionResult> Index(int? categoryId, int[]? dietaryPreferenceIds, string? searchTerm)
    {
        var prefIds = dietaryPreferenceIds ?? Array.Empty<int>();
        var model = new RecipeListViewModel
        {
            SearchTerm = searchTerm,
            SelectedCategoryId = categoryId,
            SelectedDietaryPreferenceIds = prefIds.ToList(),
            Categories = await _categoryService.GetAllAsync(),
            DietaryPreferences = await _preferenceService.GetAllAsync(),
            Recipes = await _recipeService.GetAllAsync(categoryId, prefIds, searchTerm)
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

        await PopulateLookupsAsync(model);
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecipeFormViewModel model)
    {
        var validIngredients = ValidateAndExtractIngredients(model);

        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model);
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

        var model = new RecipeFormViewModel
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            PreparationMinutes = recipe.PreparationMinutes,
            Difficulty = recipe.Difficulty,
            ImageUrl = recipe.ImageUrl,
            CategoryId = recipe.CategoryId,
            SelectedDietaryPreferenceIds = recipe.RecipeDietaryPreferences
                .Select(rdp => rdp.DietaryPreferenceId)
                .ToList(),
            Ingredients = recipe.RecipeIngredients
                .Select(ri => new RecipeIngredientInputViewModel
                {
                    IngredientId = ri.IngredientId,
                    Quantity = ri.Quantity,
                    Unit = ri.Unit
                })
                .ToList()
        };

        if (model.Ingredients.Count == 0)
        {
            model.Ingredients.Add(new RecipeIngredientInputViewModel());
        }

        await PopulateLookupsAsync(model);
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

        var validIngredients = ValidateAndExtractIngredients(model);
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model);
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
            await PopulateLookupsAsync(model);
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

    private List<(int IngredientId, decimal Quantity, string Unit)> ValidateAndExtractIngredients(RecipeFormViewModel model)
    {
        var extracted = new List<(int IngredientId, decimal Quantity, string Unit)>();

        for (var i = 0; i < model.Ingredients.Count; i++)
        {
            var item = model.Ingredients[i];
            var hasIngredient = item.IngredientId > 0;
            var hasUnit = !string.IsNullOrWhiteSpace(item.Unit);

            // Zcela prázdný řádek přeskočíme
            if (!hasIngredient && !hasUnit)
            {
                continue;
            }

            if (!hasIngredient)
            {
                ModelState.AddModelError($"Ingredients[{i}].IngredientId", "Vyberte ingredienci.");
            }

            if (!hasUnit)
            {
                ModelState.AddModelError($"Ingredients[{i}].Unit", "Zadejte jednotku (např. g, ml, ks).");
            }

            if (item.Quantity <= 0)
            {
                ModelState.AddModelError($"Ingredients[{i}].Quantity", "Množství musí být větší než 0.");
            }

            if (hasIngredient && hasUnit && item.Quantity > 0)
            {
                extracted.Add((item.IngredientId, item.Quantity, item.Unit.Trim()));
            }
        }

        if (extracted.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Recept musí obsahovat alespoň jednu platnou ingredienci.");
        }

        return extracted;
    }

    private async Task PopulateLookupsAsync(RecipeFormViewModel model)
    {
        var categories = await _categoryService.GetAllAsync();
        var ingredients = await _ingredientService.GetAllAsync();
        var preferences = await _preferenceService.GetAllAsync();

        model.AvailableCategories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });

        model.AvailableIngredients = ingredients.Select(i => new SelectListItem
        {
            Value = i.Id.ToString(),
            Text = i.Name
        });

        model.AvailableDietaryPreferences = preferences;
    }
}
