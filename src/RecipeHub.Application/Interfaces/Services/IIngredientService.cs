using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu katalogu ingrediencí.
/// </summary>
public interface IIngredientService
{
    Task<IReadOnlyList<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByIdAsync(int id);
    Task CreateAsync(Ingredient ingredient);
    Task<ServiceResult> UpdateAsync(Ingredient ingredient);
    Task<ServiceResult> DeleteAsync(int id);
}
