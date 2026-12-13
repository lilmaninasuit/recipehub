using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Constants;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa uživatelů a jejich rolí.
/// Admin nesmí zobrazit ani měnit hash hesla.
/// </summary>
public class UsersController : AdminBaseController
{
    private readonly IUserAdminService _userAdminService;

    public UsersController(IUserAdminService userAdminService)
    {
        _userAdminService = userAdminService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userAdminService.GetAllUsersAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userAdminService.GetUserByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var allRoles = await _userAdminService.GetAllRolesAsync();
        var model = new UserEditViewModel
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            SelectedRoles = user.Roles.ToList(),
            AvailableRoles = allRoles
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            model.AvailableRoles = await _userAdminService.GetAllRolesAsync();
            return View(model);
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentUserId == model.Id && !model.SelectedRoles.Contains(Roles.Admin))
        {
            ModelState.AddModelError(string.Empty, "Nemůžete odebrat roli Admin vlastnímu účtu.");
            model.AvailableRoles = await _userAdminService.GetAllRolesAsync();
            return View(model);
        }

        var result = await _userAdminService.UpdateUserAsync(
            model.Id,
            model.Email,
            model.DisplayName,
            model.SelectedRoles);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Uživatele se nepodařilo upravit.");
            model.AvailableRoles = await _userAdminService.GetAllRolesAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Údaje uživatele byly upraveny.";
        return RedirectToAction(nameof(Index));
    }
}
