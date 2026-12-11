using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Models.Account;

/// <summary>
/// ViewModel pro registrační formulář.
/// </summary>
public class RegisterViewModel
{
    [Display(Name = "Zobrazované jméno")]
    [StringLength(100, ErrorMessage = "Zobrazované jméno může mít maximálně {1} znaků.")]
    public string? DisplayName { get; set; }

    [Required(ErrorMessage = "E-mail je povinný.")]
    [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Heslo je povinné.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Heslo musí mít alespoň {2} a nejvýše {1} znaků.")]
    [DataType(DataType.Password)]
    [Display(Name = "Heslo")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Potvrzení hesla je povinné.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Zadaná hesla se neshodují.")]
    [Display(Name = "Potvrzení hesla")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
