using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu, vyhledávání a autorizaci operací nad recepty.
/// </summary>
public class RecipeService : IRecipeService
{
    private readonly IRecipeRepository _recipeRepository;

    public RecipeService(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(
        int? categoryId = null,
        IReadOnlyCollection<int>? dietaryPreferenceIds = null,
        string? searchTerm = null,
        Difficulty? difficulty = null)
    {
        return await _recipeRepository.GetAllWithDetailsAsync(categoryId, dietaryPreferenceIds, searchTerm, difficulty);
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        return await _recipeRepository.GetByIdWithDetailsAsync(id);
    }

    public async Task<int> CreateAsync(
        Recipe recipe,
        IEnumerable<(int IngredientId, decimal Quantity, string Unit)> ingredients,
        IEnumerable<int> dietaryPreferenceIds)
    {
        recipe.Title = recipe.Title.Trim();
        recipe.Description = string.IsNullOrWhiteSpace(recipe.Description) ? null : recipe.Description.Trim();
        recipe.Instructions = recipe.Instructions.Trim();
        recipe.ImageUrl = string.IsNullOrWhiteSpace(recipe.ImageUrl) ? null : recipe.ImageUrl.Trim();
        recipe.CreatedAt = DateTime.UtcNow;

        recipe.RecipeIngredients = BuildRecipeIngredients(ingredients);
        recipe.RecipeDietaryPreferences = dietaryPreferenceIds
            .Distinct()
            .Select(prefId => new RecipeDietaryPreference { DietaryPreferenceId = prefId })
            .ToList();

        await _recipeRepository.AddAsync(recipe);
        await _recipeRepository.SaveAsync();
        return recipe.Id;
    }

    public async Task<ServiceResult> UpdateAsync(
        Recipe recipe,
        IEnumerable<(int IngredientId, decimal Quantity, string Unit)> ingredients,
        IEnumerable<int> dietaryPreferenceIds,
        string currentUserId,
        bool isAdmin)
    {
        var existing = await _recipeRepository.GetByIdAsync(recipe.Id);
        if (existing is null)
        {
            return ServiceResult.Failure("Recept nebyl nalezen.");
        }

        if (existing.AuthorId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění upravit tento recept.");
        }

        existing.Title = recipe.Title.Trim();
        existing.Description = string.IsNullOrWhiteSpace(recipe.Description) ? null : recipe.Description.Trim();
        existing.Instructions = recipe.Instructions.Trim();
        existing.PreparationMinutes = recipe.PreparationMinutes;
        existing.Difficulty = recipe.Difficulty;
        existing.ImageUrl = string.IsNullOrWhiteSpace(recipe.ImageUrl) ? null : recipe.ImageUrl.Trim();
        existing.CategoryId = recipe.CategoryId;

        _recipeRepository.Update(existing);
        await _recipeRepository.ReplaceRelationsAsync(
            existing.Id,
            BuildRecipeIngredients(ingredients),
            dietaryPreferenceIds);
        await _recipeRepository.SaveAsync();

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin)
    {
        var existing = await _recipeRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Recept nebyl nalezen.");
        }

        if (existing.AuthorId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění smazat tento recept.");
        }

        if (await _recipeRepository.IsRecipeInMealPlanAsync(id))
        {
            return ServiceResult.Failure("Recept nelze smazat, protože je zařazen v jídelníčku.");
        }

        _recipeRepository.Delete(existing);
        await _recipeRepository.SaveAsync();
        return ServiceResult.Success();
    }

    private static List<RecipeIngredient> BuildRecipeIngredients(
        IEnumerable<(int IngredientId, decimal Quantity, string Unit)> ingredients)
    {
        return ingredients
            .Where(i => i.IngredientId > 0 && i.Quantity > 0 && !string.IsNullOrWhiteSpace(i.Unit))
            .Select(i => new RecipeIngredient
            {
                IngredientId = i.IngredientId,
                Quantity = i.Quantity,
                Unit = i.Unit.Trim()
            })
            .ToList();
    }
}
