using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu receptů.
/// </summary>
public interface IRecipeService
{
    Task<IEnumerable<Recipe>> GetAllAsync();
    Task<Recipe?> GetByIdAsync(int id);
    Task<int> CreateAsync(Recipe recipe);
}
