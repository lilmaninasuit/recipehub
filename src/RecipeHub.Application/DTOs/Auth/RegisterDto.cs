namespace RecipeHub.Application.DTOs.Auth;

/// <summary>
/// Vstupní data pro registraci nového uživatele.
/// </summary>
public class RegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}
