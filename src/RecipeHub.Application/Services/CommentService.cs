using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Interfaces.Repositories;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu komentářů k receptům.
/// </summary>
public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IRecipeRepository _recipeRepository;

    public CommentService(ICommentRepository commentRepository, IRecipeRepository recipeRepository)
    {
        _commentRepository = commentRepository;
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<Comment>> GetAllAsync()
    {
        return await _commentRepository.GetAllWithDetailsAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _commentRepository.GetByIdWithDetailsAsync(id);
    }

    public async Task<ServiceResult> AddAsync(int recipeId, string authorId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return ServiceResult.Failure("Text komentáře nesmí být prázdný.");
        }

        var recipe = await _recipeRepository.GetByIdAsync(recipeId);
        if (recipe is null)
        {
            return ServiceResult.Failure("Recept nebyl nalezen.");
        }

        var comment = new Comment
        {
            RecipeId = recipeId,
            AuthorId = authorId,
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment);
        await _commentRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> UpdateAsync(int id, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return ServiceResult.Failure("Text komentáře nesmí být prázdný.");
        }

        var existing = await _commentRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Komentář nebyl nalezen.");
        }

        existing.Content = content.Trim();
        _commentRepository.Update(existing);
        await _commentRepository.SaveAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, string currentUserId, bool isAdmin)
    {
        var existing = await _commentRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Komentář nebyl nalezen.");
        }

        if (existing.AuthorId != currentUserId && !isAdmin)
        {
            return ServiceResult.Failure("Nemáte oprávnění smazat tento komentář.");
        }

        _commentRepository.Delete(existing);
        await _commentRepository.SaveAsync();
        return ServiceResult.Success();
    }
}
