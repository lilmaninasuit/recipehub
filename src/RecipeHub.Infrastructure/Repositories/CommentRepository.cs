using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;

namespace RecipeHub.Infrastructure.Repositories;

/// <summary>
/// Implementace repozitáře pro komentáře k receptům.
/// </summary>
public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(RecipeHubDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Comment>> GetAllWithDetailsAsync()
    {
        return await _context.Comments
            .AsNoTracking()
            .Include(c => c.Recipe)
            .Include(c => c.Author)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Comment?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Comments
            .Include(c => c.Recipe)
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
