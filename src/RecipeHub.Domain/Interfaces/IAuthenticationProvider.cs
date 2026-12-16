using RecipeHub.Domain.Enums;

namespace RecipeHub.Domain.Interfaces;

public interface IAuthenticationProvider
{
    Task<(bool Succeeded, IReadOnlyList<string> Errors)> RegisterAsync(
        string email,
        string password,
        string? displayName);

    Task<IdentitySignInStatus> LoginAsync(string email, string password, bool rememberMe);

    Task LogoutAsync();
}
