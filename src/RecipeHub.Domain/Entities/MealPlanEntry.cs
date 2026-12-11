namespace RecipeHub.Domain.Entities;

/// <summary>
/// Položka v jídelníčku.
/// Reprezentuje zařazení konkrétního receptu na určitý den a typ jídla (např. Oběd v pondělí).
/// Vazby:
///   - N:1 MealPlan (rodičovský jídelníček)
///   - N:1 Recipe (recept připravený pro toto jídlo)
/// </summary>
public class MealPlanEntry
{
    public int Id { get; set; }

    /// <summary>Den v týdnu pro dané jídlo.</summary>
    public DayOfWeek DayOfWeek { get; set; }

    /// <summary>Typ jídla (např. "Snídaně", "Oběd", "Večeře", "Svačina").</summary>
    public string MealType { get; set; } = string.Empty;

    // ── Cizí klíče a reference ────────────────────────────────────────────────
    public int MealPlanId { get; set; }
    public MealPlan? MealPlan { get; set; }

    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
}
