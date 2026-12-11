using RecipeHub.Domain.Interfaces;

namespace RecipeHub.Domain.Entities;

/// <summary>
/// Komentář uživatele k receptu.
/// Vazby:
///   - N:1 Recipe (recept, ke kterému komentář patří)
///   - AuthorId představuje ID uživatele (IdentityUser / ApplicationUser).
/// </summary>
public class Comment
{
    public int Id { get; set; }

    /// <summary>Obsah komentáře.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Čas vytvoření komentáře v UTC.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Cizí klíče a reference ────────────────────────────────────────────────
    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }

    /// <summary>
    /// ID uživatele z Identity systému (string).
    /// </summary>
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>Navigační vlastnost na autora komentáře (přes doménové rozhraní IUser).</summary>
    public IUser? Author { get; set; }
}
