using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu stravovacích preferencí.
/// </summary>
public interface IDietaryPreferenceService
{
    Task<IReadOnlyList<DietaryPreference>> GetAllAsync();
    Task<DietaryPreference?> GetByIdAsync(int id);
    Task CreateAsync(DietaryPreference preference);
    Task<ServiceResult> UpdateAsync(DietaryPreference preference);
    Task<ServiceResult> DeleteAsync(int id);
}
