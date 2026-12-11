namespace RecipeHub.Application.DTOs.Auth;

/// <summary>
/// Vstupní data pro přihlášení uživatele.
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}
