using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa stravovacích preferencí.
/// </summary>
public class DietaryPreferencesController : AdminBaseController
{
    private readonly IDietaryPreferenceService _preferenceService;

    public DietaryPreferencesController(IDietaryPreferenceService preferenceService)
    {
        _preferenceService = preferenceService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _preferenceService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DietaryPreferenceFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DietaryPreferenceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _preferenceService.CreateAsync(new DietaryPreference { Name = model.Name });
        TempData["SuccessMessage"] = "Stravovací preference byla vytvořena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var preference = await _preferenceService.GetByIdAsync(id);
        if (preference is null)
        {
            return NotFound();
        }

        return View(new DietaryPreferenceFormViewModel
        {
            Id = preference.Id,
            Name = preference.Name
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DietaryPreferenceFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _preferenceService.UpdateAsync(new DietaryPreference
        {
            Id = model.Id,
            Name = model.Name
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Preferenci se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Stravovací preference byla upravena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _preferenceService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Stravovací preference byla smazána.";
        }

        return RedirectToAction(nameof(Index));
    }
}
