using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel pro vytvoření a úpravu kategorie v administraci.
/// </summary>
public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Název kategorie je povinný.")]
    [StringLength(100, ErrorMessage = "Název může mít maximálně {1} znaků.")]
    [Display(Name = "Název kategorie")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Popis může mít maximálně {1} znaků.")]
    [Display(Name = "Popis")]
    public string? Description { get; set; }
}
