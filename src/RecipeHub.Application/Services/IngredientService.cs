using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu katalogu ingrediencí.
/// </summary>
public class IngredientService : IIngredientService
{
    private readonly IRepository<Ingredient> _ingredientRepository;
    private readonly IRecipeRepository _recipeRepository;

    public IngredientService(IRepository<Ingredient> ingredientRepository, IRecipeRepository recipeRepository)
    {
        _ingredientRepository = ingredientRepository;
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync()
    {
        var ingredients = await _ingredientRepository.GetAllAsync();
        return ingredients.OrderBy(i => i.Name).ToList();
    }

    public async Task<Ingredient?> GetByIdAsync(int id)
    {
        return await _ingredientRepository.GetByIdAsync(id);
    }

    public async Task CreateAsync(Ingredient ingredient)
    {
        ingredient.Name = ingredient.Name.Trim();
        await _ingredientRepository.AddAsync(ingredient);
        await _ingredientRepository.SaveAsync();
    }

    public async Task<ServiceResult> UpdateAsync(Ingredient ingredient)
    {
        var existing = await _ingredientRepository.GetByIdAsync(ingredient.Id);
        if (existing is null)
        {
            return ServiceResult.Failure("Ingredience nebyla nalezena.");
        }

        existing.Name = ingredient.Name.Trim();
        _ingredientRepository.Update(existing);
        await _ingredientRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _ingredientRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Ingredience nebyla nalezena.");
        }

        if (await _recipeRepository.IsIngredientInUseAsync(id))
        {
            return ServiceResult.Failure("Ingredienci nelze smazat, protože je použita v některém receptu.");
        }

        _ingredientRepository.Delete(existing);
        await _ingredientRepository.SaveAsync();
        return ServiceResult.Success();
    }
}
