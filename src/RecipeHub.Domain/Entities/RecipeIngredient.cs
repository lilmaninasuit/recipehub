namespace RecipeHub.Domain.Entities;

/// <summary>
/// Vazební entita M:N mezi Recipe a Ingredient.
/// Obsahuje navíc množství (Quantity) a jednotku (Unit) pro daný recept.
/// Primární klíč: vlastní Id (alternativně se dá nakonfigurovat složený PK
/// přes RecipeId+IngredientId v DbContext – zůstáváme u jednoduchého Id).
/// </summary>
public class RecipeIngredient
{
    public int Id { get; set; }

    // ── Cizí klíče ────────────────────────────────────────────────────────────

    public int RecipeId { get; set; }

    public int IngredientId { get; set; }

    // ── Data specifická pro tento vztah ───────────────────────────────────────

    /// <summary>Množství ingredience v receptu (např. 250).</summary>
    public decimal Quantity { get; set; }

    /// <summary>Jednotka množství (např. "g", "ml", "ks", "lžíce").</summary>
    public string Unit { get; set; } = string.Empty;

    // ── Navigační vlastnosti ──────────────────────────────────────────────────

    public Recipe? Recipe { get; set; }

    public Ingredient? Ingredient { get; set; }
}
