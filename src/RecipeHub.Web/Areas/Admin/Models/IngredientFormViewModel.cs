using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel pro vytvoření a úpravu ingredience v administraci.
/// </summary>
public class IngredientFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Název ingredience je povinný.")]
    [StringLength(200, ErrorMessage = "Název může mít maximálně {1} znaků.")]
    [Display(Name = "Název ingredience")]
    public string Name { get; set; } = string.Empty;
}
