using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu komentářů k receptům.
/// </summary>
public interface ICommentService
{
    Task<IReadOnlyList<Comment>> GetAllAsync();
    Task<Comment?> GetByIdAsync(int id);
    Task<ServiceResult> AddAsync(int recipeId, string authorId, string content);
    Task<ServiceResult> UpdateAsync(int id, string content);
    Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin);
}
