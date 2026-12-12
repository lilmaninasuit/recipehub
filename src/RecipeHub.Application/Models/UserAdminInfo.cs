namespace RecipeHub.Application.Models;

/// <summary>
/// Přehledový model uživatele pro správu v administraci.
/// Záměrně neobsahuje hash hesla ani citlivé bezpečnostní tokeny.
/// </summary>
public class UserAdminInfo
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
