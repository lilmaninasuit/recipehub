using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu kategorií receptů.
/// </summary>
public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task CreateAsync(Category category);
    Task<ServiceResult> UpdateAsync(Category category);
    Task<ServiceResult> DeleteAsync(int id);
}
