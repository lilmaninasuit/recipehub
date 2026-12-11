using RecipeHub.Application.DTOs;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu receptů.
/// Poskytuje metody pro čtení a vytváření receptů pomocí DTO.
/// </summary>
public interface IRecipeService
{
    Task<IEnumerable<RecipeDto>> GetAllAsync();
    Task<RecipeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(RecipeCreateDto dto, string authorId);
}
