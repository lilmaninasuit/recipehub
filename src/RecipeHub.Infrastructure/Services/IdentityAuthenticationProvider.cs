using Microsoft.AspNetCore.Identity;
using RecipeHub.Domain.Constants;
using RecipeHub.Domain.Enums;
using RecipeHub.Domain.Interfaces;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Infrastructure.Services;

public class IdentityAuthenticationProvider : IAuthenticationProvider
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityAuthenticationProvider(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<(bool Succeeded, IReadOnlyList<string> Errors)> RegisterAsync(
        string email,
        string password,
        string? displayName)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim()
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return (false, createResult.Errors.Select(e => e.Description).ToList());
        }

        if (!await _roleManager.RoleExistsAsync(Roles.User))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(Roles.User));
            if (!roleResult.Succeeded)
            {
                return (false, roleResult.Errors.Select(e => e.Description).ToList());
            }
        }

        var userRoleResult = await _userManager.AddToRoleAsync(user, Roles.User);
        if (!userRoleResult.Succeeded)
        {
            return (false, userRoleResult.Errors.Select(e => e.Description).ToList());
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return (true, Array.Empty<string>());
    }

    public async Task<IdentitySignInStatus> LoginAsync(string email, string password, bool rememberMe)
    {
        var result = await _signInManager.PasswordSignInAsync(
            userName: email,
            password: password,
            isPersistent: rememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return IdentitySignInStatus.Succeeded;
        }

        return result.IsLockedOut
            ? IdentitySignInStatus.LockedOut
            : IdentitySignInStatus.Failed;
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }
}
