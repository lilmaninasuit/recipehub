using RecipeHub.Application.Models;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt služby pro registraci, přihlášení a odhlášení uživatelů.
/// Skrývá ASP.NET Core Identity před prezentační vrstvou.
/// </summary>
public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string email, string password, string? displayName);
    Task<AuthResult> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
}
