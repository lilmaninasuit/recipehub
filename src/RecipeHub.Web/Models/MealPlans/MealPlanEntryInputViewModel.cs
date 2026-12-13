using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Models.MealPlans;

/// <summary>
/// ViewModel pro přidání jídla (položky) do jídelníčku.
/// </summary>
public class MealPlanEntryInputViewModel
{
    public int MealPlanId { get; set; }

    [Required(ErrorMessage = "Vyberte den v týdnu.")]
    [Display(Name = "Den v týdnu")]
    public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;

    [Required(ErrorMessage = "Vyberte typ jídla.")]
    [StringLength(50, ErrorMessage = "Typ jídla může mít maximálně {1} znaků.")]
    [Display(Name = "Typ jídla")]
    public string MealType { get; set; } = "Oběd";

    [Required(ErrorMessage = "Vyberte recept.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vyberte platný recept.")]
    [Display(Name = "Recept")]
    public int RecipeId { get; set; }
}
