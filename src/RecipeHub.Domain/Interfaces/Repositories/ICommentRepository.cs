using RecipeHub.Domain.Entities;

namespace RecipeHub.Domain.Interfaces.Repositories;

/// <summary>
/// Specializované rozhraní repozitáře pro práci s komentáři.
/// </summary>
public interface ICommentRepository : IRepository<Comment>
{
    /// <summary>Vrátí všechny komentáře včetně receptu a autora (pro administraci).</summary>
    Task<IReadOnlyList<Comment>> GetAllWithDetailsAsync();

    /// <summary>Vrátí komentáře včetně autora a receptu podle ID.</summary>
    Task<Comment?> GetByIdWithDetailsAsync(int id);
}
