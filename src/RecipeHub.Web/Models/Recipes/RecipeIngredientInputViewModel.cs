using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Models.Recipes;

/// <summary>
/// Položka ingredience ve formuláři receptu (ingredience + množství + jednotka).
/// </summary>
public class RecipeIngredientInputViewModel
{
    [Display(Name = "Ingredience")]
    public int IngredientId { get; set; }

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Množství musí být kladné číslo.")]
    [Display(Name = "Množství")]
    public decimal Quantity { get; set; } = 1;

    [StringLength(50, ErrorMessage = "Jednotka může mít maximálně {1} znaků.")]
    [Display(Name = "Jednotka")]
    public string Unit { get; set; } = string.Empty;
}
