namespace RecipeHub.Application.DTOs.Auth;

/// <summary>
/// Výsledek autentizační operace (registrace nebo přihlášení).
/// </summary>
public class AuthResultDto
{
    public bool Succeeded { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static AuthResultDto Success() => new() { Succeeded = true };

    public static AuthResultDto Failure(params string[] errors) => new()
    {
        Succeeded = false,
        Errors = errors
    };

    public static AuthResultDto Failure(IEnumerable<string> errors) => new()
    {
        Succeeded = false,
        Errors = errors.ToArray()
    };
}
