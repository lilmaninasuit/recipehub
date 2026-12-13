using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel pro úpravu uživatele v administraci (e-mail, zobrazované jméno a role).
/// Hash hesla není součástí modelu ani formuláře.
/// </summary>
public class UserEditViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail je povinný.")]
    [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Zobrazované jméno může mít maximálně {1} znaků.")]
    [Display(Name = "Zobrazované jméno")]
    public string? DisplayName { get; set; }

    [Display(Name = "Role")]
    public List<string> SelectedRoles { get; set; } = new();

    public IReadOnlyList<string> AvailableRoles { get; set; } = Array.Empty<string>();
}
