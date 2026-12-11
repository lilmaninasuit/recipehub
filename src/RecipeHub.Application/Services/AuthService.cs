using Microsoft.AspNetCore.Identity;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Constants;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Application.Services;

/// <summary>
/// Implementace autentizační služby nad ASP.NET Core Identity.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string? displayName)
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
            return AuthResult.Failure(createResult.Errors.Select(e => e.Description));
        }

        // Každý nově registrovaný uživatel dostane výchozí roli User
        if (!await _roleManager.RoleExistsAsync(Roles.User))
        {
            await _roleManager.CreateAsync(new IdentityRole(Roles.User));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);
        if (!roleResult.Succeeded)
        {
            return AuthResult.Failure(roleResult.Errors.Select(e => e.Description));
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return AuthResult.Success();
    }

    public async Task<AuthResult> LoginAsync(string email, string password, bool rememberMe)
    {
        var result = await _signInManager.PasswordSignInAsync(
            userName: email,
            password: password,
            isPersistent: rememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return AuthResult.Success();
        }

        if (result.IsLockedOut)
        {
            return AuthResult.Failure("Účet je dočasně uzamčen.");
        }

        return AuthResult.Failure("Neplatný e-mail nebo heslo.");
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
