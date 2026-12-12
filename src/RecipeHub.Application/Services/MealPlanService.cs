using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu soukromých jídelníčků a jejich položek.
/// Hlídá vlastnictví jídelníčku (OwnerId nebo Admin).
/// </summary>
public class MealPlanService : IMealPlanService
{
    private readonly IMealPlanRepository _mealPlanRepository;
    private readonly IRepository<MealPlanEntry> _entryRepository;
    private readonly IRecipeRepository _recipeRepository;

    public MealPlanService(
        IMealPlanRepository mealPlanRepository,
        IRepository<MealPlanEntry> entryRepository,
        IRecipeRepository recipeRepository)
    {
        _mealPlanRepository = mealPlanRepository;
        _entryRepository = entryRepository;
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<MealPlan>> GetAllAsync()
    {
        return await _mealPlanRepository.GetAllWithDetailsAsync();
    }

    public async Task<IReadOnlyList<MealPlan>> GetByOwnerIdAsync(string ownerId)
    {
        return await _mealPlanRepository.GetByOwnerIdWithDetailsAsync(ownerId);
    }

    public async Task<MealPlan?> GetByIdAsync(int id, string currentUserId, bool isAdmin)
    {
        var plan = await _mealPlanRepository.GetByIdWithDetailsAsync(id);
        if (plan is null)
        {
            return null;
        }

        if (plan.OwnerId != currentUserId && !isAdmin)
        {
            return null;
        }

        return plan;
    }

    public async Task<int> CreateAsync(MealPlan mealPlan)
    {
        mealPlan.Name = mealPlan.Name.Trim();
        await _mealPlanRepository.AddAsync(mealPlan);
        await _mealPlanRepository.SaveAsync();
        return mealPlan.Id;
    }

    public async Task<ServiceResult> UpdateAsync(MealPlan mealPlan, string currentUserId, bool isAdmin)
    {
        var existing = await _mealPlanRepository.GetByIdAsync(mealPlan.Id);
        if (existing is null)
        {
            return ServiceResult.Failure("Jídelníček nebyl nalezen.");
        }

        if (existing.OwnerId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění upravit tento jídelníček.");
        }

        existing.Name = mealPlan.Name.Trim();
        existing.WeekStart = mealPlan.WeekStart;

        _mealPlanRepository.Update(existing);
        await _mealPlanRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin)
    {
        var existing = await _mealPlanRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Jídelníček nebyl nalezen.");
        }

        if (existing.OwnerId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění smazat tento jídelníček.");
        }

        _mealPlanRepository.Delete(existing);
        await _mealPlanRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> AddEntryAsync(
        int mealPlanId,
        DayOfWeek dayOfWeek,
        string mealType,
        int recipeId,
        string currentUserId,
        bool isAdmin)
    {
        var plan = await _mealPlanRepository.GetByIdAsync(mealPlanId);
        if (plan is null)
        {
            return ServiceResult.Failure("Jídelníček nebyl nalezen.");
        }

        if (plan.OwnerId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění upravit tento jídelníček.");
        }

        var recipe = await _recipeRepository.GetByIdAsync(recipeId);
        if (recipe is null)
        {
            return ServiceResult.Failure("Vybraný recept neexistuje.");
        }

        var entry = new MealPlanEntry
        {
            MealPlanId = mealPlanId,
            DayOfWeek = dayOfWeek,
            MealType = mealType.Trim(),
            RecipeId = recipeId
        };

        await _entryRepository.AddAsync(entry);
        await _entryRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RemoveEntryAsync(int entryId, string currentUserId, bool isAdmin)
    {
        var entry = await _entryRepository.GetByIdAsync(entryId);
        if (entry is null)
        {
            return ServiceResult.Failure("Položka jídelníčku nebyla nalezena.");
        }

        var plan = await _mealPlanRepository.GetByIdAsync(entry.MealPlanId);
        if (plan is null || (plan.OwnerId != currentUserId && !isAdmin))
        {
            return ServiceResult.Failure("Nemáte oprávnění odebrat tuto položku.");
        }

        _entryRepository.Delete(entry);
        await _entryRepository.SaveAsync();
        return ServiceResult.Success();
    }
}
