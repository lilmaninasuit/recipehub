namespace RecipeHub.Application.Models;

/// <summary>
/// Výsledek aplikační operace (vytvoření, úprava, smazání, kontrola oprávnění).
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult Success() => new() { Succeeded = true };

    public static ServiceResult Failure(string errorMessage) => new()
    {
        Succeeded = false,
        ErrorMessage = errorMessage
    };
}
