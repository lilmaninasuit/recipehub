using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;

namespace RecipeHub.Domain.Interfaces.Repositories;

/// <summary>
/// Specializované rozhraní repozitáře pro práci s recepty a jejich vazbami.
/// </summary>
public interface IRecipeRepository : IRepository<Recipe>
{
    /// <summary>Vrátí recepty včetně souvisejících entit s podporou filtrování.</summary>
    Task<IReadOnlyList<Recipe>> GetAllWithDetailsAsync(
        int? categoryId = null,
        IReadOnlyCollection<int>? dietaryPreferenceIds = null,
        string? searchTerm = null,
        Difficulty? difficulty = null);

    /// <summary>Vrátí detail receptu včetně kategorie, autora, ingrediencí, preferencí a komentářů.</summary>
    Task<Recipe?> GetByIdWithDetailsAsync(int id);

    /// <summary>Nahradí ingredience a stravovací preference u existujícího receptu.</summary>
    Task ReplaceRelationsAsync(
        int recipeId,
        IEnumerable<RecipeIngredient> ingredients,
        IEnumerable<int> dietaryPreferenceIds);

    /// <summary>Ověří, zda je kategorie použita alespoň v jednom receptu.</summary>
    Task<bool> IsCategoryInUseAsync(int categoryId);

    /// <summary>Ověří, zda je ingredience použita alespoň v jednom receptu.</summary>
    Task<bool> IsIngredientInUseAsync(int ingredientId);

    /// <summary>Ověří, zda je recept zařazen v některém jídelníčku.</summary>
    Task<bool> IsRecipeInMealPlanAsync(int recipeId);
}
