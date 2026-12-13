using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa katalogu ingrediencí.
/// </summary>
public class IngredientsController : AdminBaseController
{
    private readonly IIngredientService _ingredientService;

    public IngredientsController(IIngredientService ingredientService)
    {
        _ingredientService = ingredientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _ingredientService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new IngredientFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IngredientFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _ingredientService.CreateAsync(new Ingredient { Name = model.Name });
        TempData["SuccessMessage"] = "Ingredience byla vytvořena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ingredient = await _ingredientService.GetByIdAsync(id);
        if (ingredient is null)
        {
            return NotFound();
        }

        return View(new IngredientFormViewModel
        {
            Id = ingredient.Id,
            Name = ingredient.Name
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IngredientFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _ingredientService.UpdateAsync(new Ingredient
        {
            Id = model.Id,
            Name = model.Name
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Ingredienci se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Ingredience byla upravena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _ingredientService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Ingredience byla smazána.";
        }

        return RedirectToAction(nameof(Index));
    }
}
