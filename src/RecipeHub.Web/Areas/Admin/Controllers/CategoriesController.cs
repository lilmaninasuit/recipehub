using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa kategorií receptů.
/// </summary>
public class CategoriesController : AdminBaseController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _categoryService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _categoryService.CreateAsync(new Category
        {
            Name = model.Name,
            Description = model.Description
        });

        TempData["SuccessMessage"] = "Kategorie byla vytvořena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return View(new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _categoryService.UpdateAsync(new Category
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kategorii se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Kategorie byla upravena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Kategorie byla smazána.";
        }

        return RedirectToAction(nameof(Index));
    }
}
