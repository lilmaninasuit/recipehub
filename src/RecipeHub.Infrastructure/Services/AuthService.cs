using Microsoft.AspNetCore.Identity;
using RecipeHub.Application.DTOs.Auth;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Constants;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Infrastructure.Services;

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

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName) ? null : dto.DisplayName.Trim()
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            return AuthResultDto.Failure(createResult.Errors.Select(e => e.Description));
        }

        // Každý nově registrovaný uživatel dostane výchozí roli User
        if (!await _roleManager.RoleExistsAsync(Roles.User))
        {
            await _roleManager.CreateAsync(new IdentityRole(Roles.User));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);
        if (!roleResult.Succeeded)
        {
            return AuthResultDto.Failure(roleResult.Errors.Select(e => e.Description));
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return AuthResultDto.Success();
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            userName: dto.Email,
            password: dto.Password,
            isPersistent: dto.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return AuthResultDto.Success();
        }

        if (result.IsLockedOut)
        {
            return AuthResultDto.Failure("Účet je dočasně uzamčen.");
        }

        return AuthResultDto.Failure("Neplatný e-mail nebo heslo.");
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
