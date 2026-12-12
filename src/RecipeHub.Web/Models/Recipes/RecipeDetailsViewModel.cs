using System.ComponentModel.DataAnnotations;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Web.Models.Recipes;

/// <summary>
/// ViewModel pro detail receptu včetně komentářů a oprávnění k akcím.
/// </summary>
public class RecipeDetailsViewModel
{
    public Recipe Recipe { get; set; } = null!;
    public bool CanEdit { get; set; }
    public string? CurrentUserId { get; set; }
    public bool IsAdmin { get; set; }

    [Required(ErrorMessage = "Text komentáře nesmí být prázdný.")]
    [StringLength(1000, ErrorMessage = "Komentář může mít maximálně {1} znaků.")]
    [Display(Name = "Nový komentář")]
    public string NewCommentContent { get; set; } = string.Empty;
}
