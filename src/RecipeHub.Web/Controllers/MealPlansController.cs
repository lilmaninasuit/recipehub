using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Constants;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Models.MealPlans;

namespace RecipeHub.Web.Controllers;

/// <summary>
/// Řadič pro správu soukromých týdenních jídelníčků přihlášeného uživatele.
/// Každý jídelníček je přístupný výhradně svému vlastníkovi (OwnerId) nebo administrátorovi.
/// </summary>
[Authorize]
public class MealPlansController : Controller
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
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var plans = await _mealPlanService.GetByOwnerIdAsync(currentUserId);
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var plan = await _mealPlanService.GetByIdAsync(id, currentUserId, isAdmin);
        if (plan is null)
        {
            return NotFound();
        }

        var model = await BuildDetailsViewModelAsync(plan);
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MealPlanFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MealPlanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var mealPlan = new MealPlan
        {
            Name = model.Name,
            WeekStart = model.WeekStart.Date,
            OwnerId = ownerId
        };

        var id = await _mealPlanService.CreateAsync(mealPlan);
        TempData["SuccessMessage"] = "Jídelníček byl úspěšně vytvořen.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var plan = await _mealPlanService.GetByIdAsync(id, currentUserId, isAdmin);
        if (plan is null)
        {
            return NotFound();
        }

        var model = new MealPlanFormViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            WeekStart = plan.WeekStart
        };

        return View(model);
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
        var isAdmin = User.IsInRole(Roles.Admin);

        var result = await _mealPlanService.UpdateAsync(
            new MealPlan
            {
                Id = model.Id,
                Name = model.Name,
                WeekStart = model.WeekStart.Date
            },
            currentUserId,
            isAdmin);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Jídelníček se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Jídelníček byl upraven.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var plan = await _mealPlanService.GetByIdAsync(id, currentUserId, isAdmin);
        if (plan is null)
        {
            return NotFound();
        }

        return View(plan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var result = await _mealPlanService.DeleteAsync(id, currentUserId, isAdmin);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Jídelníček byl smazán.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEntry([Bind(Prefix = "NewEntry")] MealPlanEntryInputViewModel entryModel)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        if (!ModelState.IsValid)
        {
            var plan = await _mealPlanService.GetByIdAsync(entryModel.MealPlanId, currentUserId, isAdmin);
            if (plan is null)
            {
                return NotFound();
            }

            var detailsModel = await BuildDetailsViewModelAsync(plan, entryModel);
            return View(nameof(Details), detailsModel);
        }

        var result = await _mealPlanService.AddEntryAsync(
            entryModel.MealPlanId,
            entryModel.DayOfWeek,
            entryModel.MealType,
            entryModel.RecipeId,
            currentUserId,
            isAdmin);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Položka byla přidána do jídelníčku.";
        }

        return RedirectToAction(nameof(Details), new { id = entryModel.MealPlanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveEntry(int entryId, int mealPlanId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.Admin);

        var result = await _mealPlanService.RemoveEntryAsync(entryId, currentUserId, isAdmin);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Položka byla odebrána z jídelníčku.";
        }

        return RedirectToAction(nameof(Details), new { id = mealPlanId });
    }

    private async Task<MealPlanDetailsViewModel> BuildDetailsViewModelAsync(
        MealPlan plan,
        MealPlanEntryInputViewModel? entryInput = null)
    {
        var recipes = await _recipeService.GetAllAsync();

        var newEntry = entryInput ?? new MealPlanEntryInputViewModel();
        newEntry.MealPlanId = plan.Id;

        return new MealPlanDetailsViewModel
        {
            MealPlan = plan,
            NewEntry = newEntry,
            AvailableRecipes = recipes.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Category is not null ? $"{r.Title} ({r.Category.Name})" : r.Title
            })
        };
    }
}
