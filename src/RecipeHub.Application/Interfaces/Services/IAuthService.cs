using RecipeHub.Application.DTOs.Auth;

namespace RecipeHub.Application.Interfaces.Services;

/// <summary>
/// Kontrakt služby pro registraci, přihlášení a odhlášení uživatelů.
/// Skrývá ASP.NET Core Identity před prezentační vrstvou.
/// </summary>
public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterDto dto);
    Task<AuthResultDto> LoginAsync(LoginDto dto);
    Task LogoutAsync();
}
