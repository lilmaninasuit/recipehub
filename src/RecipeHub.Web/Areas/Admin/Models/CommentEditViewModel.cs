using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel pro editaci obsahu komentáře v administraci.
/// </summary>
public class CommentEditViewModel
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public string RecipeTitle { get; set; } = string.Empty;
    public string AuthorLabel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Text komentáře je povinný.")]
    [StringLength(1000, ErrorMessage = "Komentář může mít maximálně {1} znaků.")]
    [Display(Name = "Text komentáře")]
    public string Content { get; set; } = string.Empty;
}
