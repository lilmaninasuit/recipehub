using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Models.MealPlans;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa všech jídelníčků v systému.
/// </summary>
public class MealPlansController : AdminBaseController
{
    private readonly IMealPlanService _mealPlanService;
    private readonly IRecipeService _recipeService;

    public MealPlansController(IMealPlanService mealPlanService, IRecipeService recipeService)
    {
        _mealPlanService = mealPlanService;
        _recipeService = recipeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var plans = await _mealPlanService.GetAllAsync();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var plan = await _mealPlanService.GetByIdAsync(id, currentUserId, isAdmin: true);
        if (plan is null)
        {
            return NotFound();
        }

        var recipes = await _recipeService.GetAllAsync();
        var model = new MealPlanDetailsViewModel
        {
            MealPlan = plan,
            NewEntry = new MealPlanEntryInputViewModel { MealPlanId = plan.Id },
            AvailableRecipes = recipes.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Category is not null ? $"{r.Title} ({r.Category.Name})" : r.Title
            })
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var plan = await _mealPlanService.GetByIdAsync(id, currentUserId, isAdmin: true);
        if (plan is null)
        {
            return NotFound();
        }

        return View(new MealPlanFormViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            WeekStart = plan.WeekStart
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MealPlanFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _mealPlanService.UpdateAsync(
            new MealPlan
            {
                Id = model.Id,
                Name = model.Name,
                WeekStart = model.WeekStart.Date
            },
            currentUserId,
            isAdmin: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Jídelníček se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Jídelníček byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEntry([Bind(Prefix = "NewEntry")] MealPlanEntryInputViewModel entryModel)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Zkontrolujte vyplněná pole položky jídelníčku.";
            return RedirectToAction(nameof(Details), new { id = entryModel.MealPlanId });
        }

        var result = await _mealPlanService.AddEntryAsync(
            entryModel.MealPlanId,
            entryModel.DayOfWeek,
            entryModel.MealType,
            entryModel.RecipeId,
            currentUserId,
            isAdmin: true);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Položka byla přidána.";
        }

        return RedirectToAction(nameof(Details), new { id = entryModel.MealPlanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveEntry(int entryId, int mealPlanId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _mealPlanService.RemoveEntryAsync(entryId, currentUserId, isAdmin: true);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Položka byla odebrána.";
        }

        return RedirectToAction(nameof(Details), new { id = mealPlanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _mealPlanService.DeleteAsync(id, currentUserId, isAdmin: true);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Jídelníček byl smazán.";
        }

        return RedirectToAction(nameof(Index));
    }
}
