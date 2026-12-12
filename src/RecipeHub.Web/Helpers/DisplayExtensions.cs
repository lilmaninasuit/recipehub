using RecipeHub.Domain.Enums;

namespace RecipeHub.Web.Helpers;

/// <summary>
/// Pomocné metody pro české popisky výčtových typů a UI štítky.
/// </summary>
public static class DisplayExtensions
{
    public static string ToCzechName(this Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => "Snadná",
        Difficulty.Medium => "Střední",
        Difficulty.Hard => "Náročná",
        _ => difficulty.ToString()
    };

    public static string ToBadgeClass(this Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => "bg-success",
        Difficulty.Medium => "bg-warning text-dark",
        Difficulty.Hard => "bg-danger",
        _ => "bg-secondary"
    };

    public static string ToCzechName(this DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Pondělí",
        DayOfWeek.Tuesday => "Úterý",
        DayOfWeek.Wednesday => "Středa",
        DayOfWeek.Thursday => "Čtvrtek",
        DayOfWeek.Friday => "Pátek",
        DayOfWeek.Saturday => "Sobota",
        DayOfWeek.Sunday => "Neděle",
        _ => day.ToString()
    };
}
