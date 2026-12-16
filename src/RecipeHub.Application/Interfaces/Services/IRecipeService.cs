using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu a vyhledávání receptů.
/// </summary>
public interface IRecipeService
{
    Task<IReadOnlyList<Recipe>> GetAllAsync(
        int? categoryId = null,
        IReadOnlyCollection<int>? dietaryPreferenceIds = null,
        string? searchTerm = null,
        Difficulty? difficulty = null);

    Task<Recipe?> GetByIdAsync(int id);

    Task<int> CreateAsync(
        Recipe recipe,
        IEnumerable<(int IngredientId, decimal Quantity, string Unit)> ingredients,
        IEnumerable<int> dietaryPreferenceIds);

    Task<ServiceResult> UpdateAsync(
        Recipe recipe,
        IEnumerable<(int IngredientId, decimal Quantity, string Unit)> ingredients,
        IEnumerable<int> dietaryPreferenceIds,
        string currentUserId,
        bool isAdmin);

    Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin);
}
