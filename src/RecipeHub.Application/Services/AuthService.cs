using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Models;
using RecipeHub.Domain.Interfaces;
using RecipeHub.Domain.Enums;

namespace RecipeHub.Application.Services;

/// <summary>
/// Implementace autentizační služby nad ASP.NET Core Identity.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IAuthenticationProvider _authenticationProvider;

    public AuthService(IAuthenticationProvider authenticationProvider)
    {
        _authenticationProvider = authenticationProvider;
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string? displayName)
    {
        var result = await _authenticationProvider.RegisterAsync(email, password, displayName);
        return result.Succeeded ? AuthResult.Success() : AuthResult.Failure(result.Errors);
    }

    public async Task<AuthResult> LoginAsync(string email, string password, bool rememberMe)
    {
        var result = await _authenticationProvider.LoginAsync(email, password, rememberMe);
        return result switch
        {
            IdentitySignInStatus.Succeeded => AuthResult.Success(),
            IdentitySignInStatus.LockedOut => AuthResult.Failure("Účet je dočasně uzamčen."),
            _ => AuthResult.Failure("Neplatný e-mail nebo heslo.")
        };
    }

    public Task LogoutAsync()
    {
        return _authenticationProvider.LogoutAsync();
    }
}
