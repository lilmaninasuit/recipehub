using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RecipeHub.Web.Validation;

/// <summary>
/// Vlastní validační atribut ověřující minimální počet slov v textu (např. u postupu přípravy).
/// Podporuje serverovou validaci i klientskou validaci přes jQuery Unobtrusive Validation.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class MinWordsAttribute : ValidationAttribute, IClientModelValidator
{
    public int MinWords { get; }

    public MinWordsAttribute(int minWords)
    {
        if (minWords <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minWords), "Minimální počet slov musí být kladné číslo.");
        }

        MinWords = minWords;
        ErrorMessage = "Pole {0} musí obsahovat alespoň {1} slov.";
    }

    public override string FormatErrorMessage(string name)
    {
        return string.Format(ErrorMessageString, name, MinWords);
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            // Prázdnou hodnotu necháváme na [Required], pokud je vyžadována
            return ValidationResult.Success;
        }

        if (value is not string text)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        var wordCount = CountWords(text);
        if (wordCount < MinWords)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-minwords", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        context.Attributes.TryAdd("data-val-minwords-count", MinWords.ToString());
    }

    private static int CountWords(string text)
    {
        return text
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Length;
    }
}
