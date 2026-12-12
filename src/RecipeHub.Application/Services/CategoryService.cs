using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu kategorií receptů.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRecipeRepository _recipeRepository;

    public CategoryService(IRepository<Category> categoryRepository, IRecipeRepository recipeRepository)
    {
        _categoryRepository = categoryRepository;
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return categories.OrderBy(c => c.Name).ToList();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task CreateAsync(Category category)
    {
        category.Name = category.Name.Trim();
        category.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();

        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveAsync();
    }

    public async Task<ServiceResult> UpdateAsync(Category category)
    {
        var existing = await _categoryRepository.GetByIdAsync(category.Id);
        if (existing is null)
        {
            return ServiceResult.Failure("Kategorie nebyla nalezena.");
        }

        existing.Name = category.Name.Trim();
        existing.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();

        _categoryRepository.Update(existing);
        await _categoryRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _categoryRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Kategorie nebyla nalezena.");
        }

        if (await _recipeRepository.IsCategoryInUseAsync(id))
        {
            return ServiceResult.Failure("Kategorii nelze smazat, protože je přiřazena k existujícím receptům.");
        }

        _categoryRepository.Delete(existing);
        await _categoryRepository.SaveAsync();
        return ServiceResult.Success();
    }
}
