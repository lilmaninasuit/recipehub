using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel pro vytvoření a úpravu stravovací preference v administraci.
/// </summary>
public class DietaryPreferenceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Název stravovací preference je povinný.")]
    [StringLength(100, ErrorMessage = "Název může mít maximálně {1} znaků.")]
    [Display(Name = "Název preference")]
    public string Name { get; set; } = string.Empty;
}
