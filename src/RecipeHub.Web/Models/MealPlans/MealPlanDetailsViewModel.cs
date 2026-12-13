using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Web.Models.MealPlans;

/// <summary>
/// ViewModel pro detail soukromého jídelníčku včetně týdenního rozvrhu a formuláře pro přidání jídla.
/// </summary>
public class MealPlanDetailsViewModel
{
    public MealPlan MealPlan { get; set; } = null!;
    public MealPlanEntryInputViewModel NewEntry { get; set; } = new();
    public IEnumerable<SelectListItem> AvailableRecipes { get; set; } = Enumerable.Empty<SelectListItem>();

    public static readonly IReadOnlyList<DayOfWeek> OrderedDays =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday
    ];

    public static readonly IReadOnlyList<string> MealTypes =
    [
        "Snídaně",
        "Dopolední svačina",
        "Oběd",
        "Odpolední svačina",
        "Večeře"
    ];
}
