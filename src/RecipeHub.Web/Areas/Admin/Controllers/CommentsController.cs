using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Web.Areas.Admin.Models;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Administrátorská správa komentářů u receptů.
/// </summary>
public class CommentsController : AdminBaseController
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var comments = await _commentService.GetAllAsync();
        return View(comments);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var comment = await _commentService.GetByIdAsync(id);
        if (comment is null)
        {
            return NotFound();
        }

        var model = new CommentEditViewModel
        {
            Id = comment.Id,
            RecipeId = comment.RecipeId,
            RecipeTitle = comment.Recipe?.Title ?? $"Recept #{comment.RecipeId}",
            AuthorLabel = comment.Author?.DisplayName ?? comment.Author?.Email ?? "Neznámý uživatel",
            Content = comment.Content
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CommentEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _commentService.UpdateAsync(model.Id, model.Content);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Komentář se nepodařilo upravit.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Komentář byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _commentService.DeleteAsync(id, currentUserId, isAdmin: true);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Komentář byl smazán.";
        }

        return RedirectToAction(nameof(Index));
    }
}
