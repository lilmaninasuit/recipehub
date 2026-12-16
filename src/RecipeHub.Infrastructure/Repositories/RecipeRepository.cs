using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;
using RecipeHub.Domain.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;

namespace RecipeHub.Infrastructure.Repositories;

/// <summary>
/// Implementace repozitáře pro recepty včetně načítání vazeb a filtrování.
/// </summary>
public class RecipeRepository : Repository<Recipe>, IRecipeRepository
{
    public RecipeRepository(RecipeHubDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Recipe>> GetAllWithDetailsAsync(
        int? categoryId = null,
        IReadOnlyCollection<int>? dietaryPreferenceIds = null,
        string? searchTerm = null,
        Difficulty? difficulty = null)
    {
        IQueryable<Recipe> query = _context.Recipes
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.Author)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.RecipeDietaryPreferences)
                .ThenInclude(rdp => rdp.DietaryPreference)
            .AsSplitQuery();

        if (categoryId.HasValue)
        {
            query = query.Where(r => r.CategoryId == categoryId.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(r => r.Difficulty == difficulty.Value);
        }

        if (dietaryPreferenceIds is { Count: > 0 })
        {
            // Recept musí splňovat všechny vybrané stravovací preference
            foreach (var prefId in dietaryPreferenceIds)
            {
                query = query.Where(r => r.RecipeDietaryPreferences.Any(rdp => rdp.DietaryPreferenceId == prefId));
            }
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(r =>
                r.Title.Contains(term) ||
                (r.Description != null && r.Description.Contains(term)) ||
                r.RecipeIngredients.Any(ri => ri.Ingredient != null && ri.Ingredient.Name.Contains(term)));
        }

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Recipe?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Recipes
            .Include(r => r.Category)
            .Include(r => r.Author)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.RecipeDietaryPreferences)
                .ThenInclude(rdp => rdp.DietaryPreference)
            .Include(r => r.Comments)
                .ThenInclude(c => c.Author)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task ReplaceRelationsAsync(
        int recipeId,
        IEnumerable<RecipeIngredient> ingredients,
        IEnumerable<int> dietaryPreferenceIds)
    {
        var existingIngredients = await _context.RecipeIngredients
            .Where(ri => ri.RecipeId == recipeId)
            .ToListAsync();
        _context.RecipeIngredients.RemoveRange(existingIngredients);

        var existingPreferences = await _context.RecipeDietaryPreferences
            .Where(rdp => rdp.RecipeId == recipeId)
            .ToListAsync();
        _context.RecipeDietaryPreferences.RemoveRange(existingPreferences);

        foreach (var ingredient in ingredients)
        {
            ingredient.RecipeId = recipeId;
            await _context.RecipeIngredients.AddAsync(ingredient);
        }

        foreach (var preferenceId in dietaryPreferenceIds.Distinct())
        {
            await _context.RecipeDietaryPreferences.AddAsync(new RecipeDietaryPreference
            {
                RecipeId = recipeId,
                DietaryPreferenceId = preferenceId
            });
        }
    }

    public async Task<bool> IsCategoryInUseAsync(int categoryId)
    {
        return await _context.Recipes.AnyAsync(r => r.CategoryId == categoryId);
    }

    public async Task<bool> IsIngredientInUseAsync(int ingredientId)
    {
        return await _context.RecipeIngredients.AnyAsync(ri => ri.IngredientId == ingredientId);
    }

    public async Task<bool> IsRecipeInMealPlanAsync(int recipeId)
    {
        return await _context.MealPlanEntries.AnyAsync(e => e.RecipeId == recipeId);
    }
}
