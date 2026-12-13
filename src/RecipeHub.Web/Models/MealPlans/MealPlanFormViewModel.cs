using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Models.MealPlans;

/// <summary>
/// ViewModel pro vytvoření nebo úpravu soukromého jídelníčku.
/// </summary>
public class MealPlanFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Název jídelníčku je povinný.")]
    [StringLength(150, ErrorMessage = "Název jídelníčku může mít maximálně {1} znaků.")]
    [Display(Name = "Název jídelníčku")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Datum začátku týdne je povinné.")]
    [DataType(DataType.Date)]
    [Display(Name = "Začátek týdne")]
    public DateTime WeekStart { get; set; } = GetNextMonday();

    private static DateTime GetNextMonday()
    {
        var today = DateTime.Today;
        var daysUntilMonday = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
        return today.AddDays(daysUntilMonday);
    }
}
