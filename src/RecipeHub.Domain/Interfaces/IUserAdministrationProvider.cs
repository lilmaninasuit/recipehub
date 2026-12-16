namespace RecipeHub.Domain.Interfaces;

public interface IUserAdministrationProvider
{
    Task<IReadOnlyList<(IUser User, IReadOnlyList<string> Roles)>> GetUsersWithRolesAsync();

    Task<(IUser User, IReadOnlyList<string> Roles)?> GetUserWithRolesAsync(string id);

    Task<IReadOnlyList<string>> GetAllRolesAsync();

    Task<(bool Succeeded, IReadOnlyList<string> Errors)> UpdateUserAsync(
        string id,
        string email,
        string? displayName,
        IEnumerable<string> roles);
}
