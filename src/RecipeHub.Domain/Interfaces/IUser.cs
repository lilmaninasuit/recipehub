namespace RecipeHub.Domain.Interfaces;

/// <summary>
/// Rozhraní reprezentující uživatele v doménové vrstvě bez závislosti na ASP.NET Core Identity.
/// Implementováno třídou ApplicationUser v Infrastructure.
/// </summary>
public interface IUser
{
    string Id { get; set; }
    string? UserName { get; set; }
    string? Email { get; set; }
    string? DisplayName { get; set; }
}
