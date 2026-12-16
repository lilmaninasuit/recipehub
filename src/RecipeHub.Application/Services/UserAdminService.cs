using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Interfaces;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu uživatelů v administraci.
/// Pracuje s UserManagerem a RoleManagerem, ale nikdy nevystavuje ani nemění PasswordHash.
/// </summary>
public class UserAdminService : IUserAdminService
{
    private readonly IUserAdministrationProvider _userAdministrationProvider;

    public UserAdminService(IUserAdministrationProvider userAdministrationProvider)
    {
        _userAdministrationProvider = userAdministrationProvider;
    }

    public async Task<IReadOnlyList<UserAdminInfo>> GetAllUsersAsync()
    {
        var users = await _userAdministrationProvider.GetUsersWithRolesAsync();
        return users.Select(MapUser).ToList();
    }

    public async Task<UserAdminInfo?> GetUserByIdAsync(string id)
    {
        var user = await _userAdministrationProvider.GetUserWithRolesAsync(id);
        return user is null ? null : MapUser(user.Value);
    }

    public async Task<IReadOnlyList<string>> GetAllRolesAsync()
    {
        return await _userAdministrationProvider.GetAllRolesAsync();
    }

    public async Task<ServiceResult> UpdateUserAsync(string id, string email, string? displayName, IEnumerable<string> roles)
    {
        var result = await _userAdministrationProvider.UpdateUserAsync(id, email, displayName, roles);
        return result.Succeeded
            ? ServiceResult.Success()
            : ServiceResult.Failure(string.Join(" ", result.Errors));
    }

    private static UserAdminInfo MapUser((IUser User, IReadOnlyList<string> Roles) result) => new()
    {
        Id = result.User.Id,
        Email = result.User.Email ?? string.Empty,
        DisplayName = result.User.DisplayName,
        Roles = result.Roles
    };
}
