using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Domain.Entities;
using RecipeHub.Domain.Enums;
using RecipeHub.Web.Validation;

namespace RecipeHub.Web.Models.Recipes;

/// <summary>
/// ViewModel pro formulář vytvoření a úpravy receptu včetně serverové i klientské validace.
/// </summary>
public class RecipeFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Název receptu je povinný.")]
    [StringLength(200, ErrorMessage = "Název receptu může mít maximálně {1} znaků.")]
    [Display(Name = "Název receptu")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Popis může mít maximálně {1} znaků.")]
    [Display(Name = "Krátký popis")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Postup přípravy je povinný.")]
    [MinWords(10, ErrorMessage = "Postup přípravy musí obsahovat alespoň {1} slov.")]
    [Display(Name = "Postup přípravy")]
    public string Instructions { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doba přípravy je povinná.")]
    [Range(1, 1440, ErrorMessage = "Doba přípravy musí být v rozmezí {1} až {2} minut.")]
    [Display(Name = "Doba přípravy (min)")]
    public int PreparationMinutes { get; set; } = 30;

    [Required(ErrorMessage = "Vyberte obtížnost receptu.")]
    [Display(Name = "Obtížnost")]
    public Difficulty Difficulty { get; set; } = Difficulty.Easy;

    [Url(ErrorMessage = "Zadejte platnou URL adresu obrázku.")]
    [StringLength(500, ErrorMessage = "URL obrázku může mít maximálně {1} znaků.")]
    [Display(Name = "URL obrázku (volitelné)")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Vyberte kategorii receptu.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vyberte platnou kategorii receptu.")]
    [Display(Name = "Kategorie")]
    public int CategoryId { get; set; }

    [Display(Name = "Stravovací preference")]
    public List<int> SelectedDietaryPreferenceIds { get; set; } = new();

    public List<RecipeIngredientInputViewModel> Ingredients { get; set; } = new();

    public IEnumerable<SelectListItem> AvailableCategories { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> AvailableIngredients { get; set; } = Enumerable.Empty<SelectListItem>();
    public IReadOnlyList<DietaryPreference> AvailableDietaryPreferences { get; set; } = Array.Empty<DietaryPreference>();
}
