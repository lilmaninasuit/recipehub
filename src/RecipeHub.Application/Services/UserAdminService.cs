using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Application.Services;

/// <summary>
/// Aplikační služba pro správu uživatelů v administraci.
/// Pracuje s UserManagerem a RoleManagerem, ale nikdy nevystavuje ani nemění PasswordHash.
/// </summary>
public class UserAdminService : IUserAdminService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserAdminService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IReadOnlyList<UserAdminInfo>> GetAllUsersAsync()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        var result = new List<UserAdminInfo>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserAdminInfo
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                DisplayName = user.DisplayName,
                Roles = roles.ToList()
            });
        }

        return result;
    }

    public async Task<UserAdminInfo?> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new UserAdminInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Roles = roles.ToList()
        };
    }

    public async Task<IReadOnlyList<string>> GetAllRolesAsync()
    {
        return await _roleManager.Roles
            .Select(r => r.Name!)
            .OrderBy(name => name)
            .ToListAsync();
    }

    public async Task<ServiceResult> UpdateUserAsync(string id, string email, string? displayName, IEnumerable<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return ServiceResult.Failure("Uživatel nebyl nalezen.");
        }

        var normalizedEmail = email.Trim();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _userManager.SetEmailAsync(user, normalizedEmail);
            if (!emailResult.Succeeded)
            {
                return ServiceResult.Failure(string.Join(" ", emailResult.Errors.Select(e => e.Description)));
            }

            var userNameResult = await _userManager.SetUserNameAsync(user, normalizedEmail);
            if (!userNameResult.Succeeded)
            {
                return ServiceResult.Failure(string.Join(" ", userNameResult.Errors.Select(e => e.Description)));
            }
        }

        user.DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return ServiceResult.Failure(string.Join(" ", updateResult.Errors.Select(e => e.Description)));
        }

        var validRoles = await GetAllRolesAsync();
        var targetRoles = roles
            .Where(r => validRoles.Contains(r))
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
                return ServiceResult.Failure(string.Join(" ", addResult.Errors.Select(e => e.Description)));
            }
        }

        if (rolesToRemove.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                return ServiceResult.Failure(string.Join(" ", removeResult.Errors.Select(e => e.Description)));
            }
        }

        return ServiceResult.Success();
    }
}
