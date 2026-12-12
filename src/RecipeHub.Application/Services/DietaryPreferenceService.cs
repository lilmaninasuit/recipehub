using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu stravovacích preferencí.
/// </summary>
public class DietaryPreferenceService : IDietaryPreferenceService
{
    private readonly IRepository<DietaryPreference> _preferenceRepository;

    public DietaryPreferenceService(IRepository<DietaryPreference> preferenceRepository)
    {
        _preferenceRepository = preferenceRepository;
    }

    public async Task<IReadOnlyList<DietaryPreference>> GetAllAsync()
    {
        var preferences = await _preferenceRepository.GetAllAsync();
        return preferences.OrderBy(p => p.Name).ToList();
    }

    public async Task<DietaryPreference?> GetByIdAsync(int id)
    {
        return await _preferenceRepository.GetByIdAsync(id);
    }

    public async Task CreateAsync(DietaryPreference preference)
    {
        preference.Name = preference.Name.Trim();
        await _preferenceRepository.AddAsync(preference);
        await _preferenceRepository.SaveAsync();
    }

    public async Task<ServiceResult> UpdateAsync(DietaryPreference preference)
    {
        var existing = await _preferenceRepository.GetByIdAsync(preference.Id);
        if (existing is null)
        {
            return ServiceResult.Failure("Stravovací preference nebyla nalezena.");
        }

        existing.Name = preference.Name.Trim();
        _preferenceRepository.Update(existing);
        await _preferenceRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _preferenceRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Stravovací preference nebyla nalezena.");
        }

        _preferenceRepository.Delete(existing);
        await _preferenceRepository.SaveAsync();
        return ServiceResult.Success();
    }
}
