using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;

namespace RecipeHub.Infrastructure.Repositories;

/// <summary>
/// Implementace repozitáře pro jídelníčky a jejich položky.
/// </summary>
public class MealPlanRepository : Repository<MealPlan>, IMealPlanRepository
{
    public MealPlanRepository(RecipeHubDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<MealPlan>> GetAllWithDetailsAsync()
    {
        return await _context.MealPlans
            .AsNoTracking()
            .Include(mp => mp.Owner)
            .Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
            .OrderByDescending(mp => mp.WeekStart)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<MealPlan>> GetByOwnerIdWithDetailsAsync(string ownerId)
    {
        return await _context.MealPlans
            .AsNoTracking()
            .Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
            .Where(mp => mp.OwnerId == ownerId)
            .OrderByDescending(mp => mp.WeekStart)
            .ToListAsync();
    }

    public async Task<MealPlan?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.MealPlans
            .Include(mp => mp.Owner)
            .Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
                    .ThenInclude(r => r!.Category)
            .FirstOrDefaultAsync(mp => mp.Id == id);
    }
}
