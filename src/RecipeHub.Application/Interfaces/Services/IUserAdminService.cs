using RecipeHub.Application.Models;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt aplikační služby pro správu uživatelů v administraci.
/// Záměrně neumožňuje čtení ani změnu hashe hesla.
/// </summary>
public interface IUserAdminService
{
    Task<IReadOnlyList<UserAdminInfo>> GetAllUsersAsync();
    Task<UserAdminInfo?> GetUserByIdAsync(string id);
    Task<IReadOnlyList<string>> GetAllRolesAsync();
    Task<ServiceResult> UpdateUserAsync(string id, string email, string? displayName, IEnumerable<string> roles);
}
