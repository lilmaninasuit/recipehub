using RecipeHub.Domain.Entities;

namespace RecipeHub.Domain.Interfaces.Repositories;

/// <summary>
/// Specializované rozhraní repozitáře pro práci s jídelníčky a jejich položkami.
/// </summary>
public interface IMealPlanRepository : IRepository<MealPlan>
{
    /// <summary>Vrátí všechny jídelníčky včetně vlastníka a položek (pro administraci).</summary>
    Task<IReadOnlyList<MealPlan>> GetAllWithDetailsAsync();

    /// <summary>Vrátí jídelníčky konkrétního vlastníka včetně položek.</summary>
    Task<IReadOnlyList<MealPlan>> GetByOwnerIdWithDetailsAsync(string ownerId);

    /// <summary>Vrátí detail jídelníčku včetně vlastníka, položek a přiřazených receptů.</summary>
    Task<MealPlan?> GetByIdWithDetailsAsync(int id);
}
