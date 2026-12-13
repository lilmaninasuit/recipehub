using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Domain.Entities;
using RecipeHub.Web.Models.Recipes;

namespace RecipeHub.Web.Helpers;

/// <summary>
/// Sdílené pomocné metody pro formuláře receptů (veřejná část i Area Admin).
/// </summary>
public static class RecipeFormHelper
{
    public static List<(int IngredientId, decimal Quantity, string Unit)> ValidateAndExtractIngredients(
        RecipeFormViewModel model,
        ModelStateDictionary modelState)
    {
        var extracted = new List<(int IngredientId, decimal Quantity, string Unit)>();

        for (var i = 0; i < model.Ingredients.Count; i++)
        {
            var item = model.Ingredients[i];
            var hasIngredient = item.IngredientId > 0;
            var hasUnit = !string.IsNullOrWhiteSpace(item.Unit);

            if (!hasIngredient && !hasUnit)
            {
                continue;
            }

            if (!hasIngredient)
            {
                modelState.AddModelError($"Ingredients[{i}].IngredientId", "Vyberte ingredienci.");
            }

            if (!hasUnit)
            {
                modelState.AddModelError($"Ingredients[{i}].Unit", "Zadejte jednotku (např. g, ml, ks).");
            }

            if (item.Quantity <= 0)
            {
                modelState.AddModelError($"Ingredients[{i}].Quantity", "Množství musí být větší než 0.");
            }

            if (hasIngredient && hasUnit && item.Quantity > 0)
            {
                extracted.Add((item.IngredientId, item.Quantity, item.Unit.Trim()));
            }
        }

        if (extracted.Count == 0)
        {
            modelState.AddModelError(string.Empty, "Recept musí obsahovat alespoň jednu platnou ingredienci.");
        }

        return extracted;
    }

    public static async Task PopulateLookupsAsync(
        RecipeFormViewModel model,
        ICategoryService categoryService,
        IIngredientService ingredientService,
        IDietaryPreferenceService preferenceService)
    {
        var categories = await categoryService.GetAllAsync();
        var ingredients = await ingredientService.GetAllAsync();
        var preferences = await preferenceService.GetAllAsync();

        model.AvailableCategories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });

        model.AvailableIngredients = ingredients.Select(i => new SelectListItem
        {
            Value = i.Id.ToString(),
            Text = i.Name
        });

        model.AvailableDietaryPreferences = preferences;
    }

    public static RecipeFormViewModel MapToFormViewModel(Recipe recipe)
    {
        var model = new RecipeFormViewModel
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            PreparationMinutes = recipe.PreparationMinutes,
            Difficulty = recipe.Difficulty,
            ImageUrl = recipe.ImageUrl,
            CategoryId = recipe.CategoryId,
            SelectedDietaryPreferenceIds = recipe.RecipeDietaryPreferences
                .Select(rdp => rdp.DietaryPreferenceId)
                .ToList(),
            Ingredients = recipe.RecipeIngredients
                .Select(ri => new RecipeIngredientInputViewModel
                {
                    IngredientId = ri.IngredientId,
                    Quantity = ri.Quantity,
                    Unit = ri.Unit
                })
                .ToList()
        };

        if (model.Ingredients.Count == 0)
        {
            model.Ingredients.Add(new RecipeIngredientInputViewModel());
        }

        return model;
    }
}
