namespace RecipeHub.Application.Models;

/// <summary>
/// Výsledek autentizační operace (registrace nebo přihlášení).
/// </summary>
public class AuthResult
{
    public bool Succeeded { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static AuthResult Success() => new() { Succeeded = true };

    public static AuthResult Failure(params string[] errors) => new()
    {
        Succeeded = false,
        Errors = errors
    };

    public static AuthResult Failure(IEnumerable<string> errors) => new()
    {
        Succeeded = false,
        Errors = errors.ToArray()
    };
}
