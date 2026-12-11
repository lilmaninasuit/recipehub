using RecipeHub.Domain.Enums;

namespace RecipeHub.Application.DTOs;

/// <summary>
/// Přenosový objekt pro vytvoření nebo editaci receptu.
/// </summary>
public class RecipeCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int PreparationMinutes { get; set; }
    public Difficulty Difficulty { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
}
