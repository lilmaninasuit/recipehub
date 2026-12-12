using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu soukromých jídelníčků a jejich položek.
/// </summary>
public interface IMealPlanService
{
    Task<IReadOnlyList<MealPlan>> GetAllAsync();
    Task<IReadOnlyList<MealPlan>> GetByOwnerIdAsync(string ownerId);
    Task<MealPlan?> GetByIdAsync(int id, string currentUserId, bool isAdmin);
    Task<int> CreateAsync(MealPlan mealPlan);
    Task<ServiceResult> UpdateAsync(MealPlan mealPlan, string currentUserId, bool isAdmin);
    Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin);
    Task<ServiceResult> AddEntryAsync(
        int mealPlanId,
        DayOfWeek dayOfWeek,
        string mealType,
        int recipeId,
        string currentUserId,
        bool isAdmin);
    Task<ServiceResult> RemoveEntryAsync(int entryId, string currentUserId, bool isAdmin);
}
