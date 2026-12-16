using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Interfaces;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Infrastructure.Services;

public class IdentityUserAdministrationProvider : IUserAdministrationProvider
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityUserAdministrationProvider(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IReadOnlyList<(IUser User, IReadOnlyList<string> Roles)>> GetUsersWithRolesAsync()
    {
        var users = await _userManager.Users
            .OrderBy(user => user.Email)
            .ToListAsync();

        var result = new List<(IUser User, IReadOnlyList<string> Roles)>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add((user, roles.ToList()));
        }

        return result;
    }

    public async Task<(IUser User, IReadOnlyList<string> Roles)?> GetUserWithRolesAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return (user, roles.ToList());
    }

    public async Task<IReadOnlyList<string>> GetAllRolesAsync()
    {
        return await _roleManager.Roles
            .Select(role => role.Name!)
            .OrderBy(name => name)
            .ToListAsync();
    }

    public async Task<(bool Succeeded, IReadOnlyList<string> Errors)> UpdateUserAsync(
        string id,
        string email,
        string? displayName,
        IEnumerable<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return (false, new[] { "Uživatel nebyl nalezen." });
        }

        var normalizedEmail = email.Trim();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _userManager.SetEmailAsync(user, normalizedEmail);
            if (!emailResult.Succeeded)
            {
                return (false, emailResult.Errors.Select(error => error.Description).ToList());
            }

            var userNameResult = await _userManager.SetUserNameAsync(user, normalizedEmail);
            if (!userNameResult.Succeeded)
            {
                return (false, userNameResult.Errors.Select(error => error.Description).ToList());
            }
        }

        user.DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return (false, updateResult.Errors.Select(error => error.Description).ToList());
        }

        var validRoles = await GetAllRolesAsync();
        var targetRoles = roles
            .Where(role => validRoles.Contains(role))
            .Distinct()
            .ToList();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToAdd = targetRoles.Except(currentRoles).ToList();
        var rolesToRemove = currentRoles.Except(targetRoles).ToList();

        if (rolesToAdd.Count > 0)
        {
            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                return (false, addResult.Errors.Select(error => error.Description).ToList());
            }
        }

        if (rolesToRemove.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                return (false, removeResult.Errors.Select(error => error.Description).ToList());
            }
        }

        return (true, Array.Empty<string>());
    }
}
