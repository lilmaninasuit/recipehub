namespace RecipeHub.Application.DTOs;

/// <summary>
/// Přenosový objekt pro zobrazení kategorie receptů.
/// </summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
