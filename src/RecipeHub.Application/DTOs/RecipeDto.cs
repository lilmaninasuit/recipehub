using RecipeHub.Domain.Enums;

namespace RecipeHub.Application.DTOs;

/// <summary>
/// Přenosový objekt pro prezentaci receptu (detail, seznam).
/// </summary>
public class RecipeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int PreparationMinutes { get; set; }
    public Difficulty Difficulty { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
}
