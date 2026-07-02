using _1._Domain.Entities;
using _1._Domain.Enums;
using _2._Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2._Application.Mappers;

public static class RecipeMapper
{
    public static Recipe ToEntity(CreateRecipeDto createRecipeDto)
    {
        return new Recipe
        {
            Title = createRecipeDto.Title,
            Description = createRecipeDto.Description,
            Instructions = createRecipeDto.Instructions,
            ServingSize = createRecipeDto.ServingSize,
            PrepTime = createRecipeDto.PrepTime,
            CookTime = createRecipeDto.CookTime,
            Difficulty = Enum.Parse<Difficulty>(createRecipeDto.Difficulty),
            ImagePath = createRecipeDto.ImagePath,
            CategoryId = createRecipeDto.CategoryId,
            Ingredients = createRecipeDto.Ingredients.Select(i => new Ingredient
            {
                Name = i.Name,
                Amount = i.Amount,
                Unit = i.Unit
            }).ToList()
        };
    }

    public static Recipe ToEntity(UpdateRecipeDto updateRecipeDto)
    {
        return new Recipe
        {
            Id = updateRecipeDto.Id,
            Title = updateRecipeDto.Title,
            Description = updateRecipeDto.Description,
            Instructions = updateRecipeDto.Instructions,
            ServingSize = updateRecipeDto.ServingSize,
            PrepTime = updateRecipeDto.PrepTime,
            CookTime = updateRecipeDto.CookTime,
            Difficulty = Enum.Parse<Difficulty>(updateRecipeDto.Difficulty),
            ImagePath = updateRecipeDto.ImagePath,
            CategoryId = updateRecipeDto.CategoryId,
            Ingredients = updateRecipeDto.Ingredients.Select(i => new Ingredient
            {
                Name = i.Name,
                Amount = i.Amount,
                Unit = i.Unit
            }).ToList()
        };
    }

    public static RecipeDto ToDto(Recipe recipe)
    {
        return new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            ServingSize = recipe.ServingSize,
            PrepTime = recipe.PrepTime,
            CookTime = recipe.CookTime,
            Difficulty = recipe.Difficulty.ToString(),
            ImagePath = recipe.ImagePath,
            CategoryName = recipe.Category?.Name ?? string.Empty,
            Ingredients = recipe.Ingredients.Select(i => new IngredientDto
            {
                Name = i.Name,
                Amount = i.Amount,
                Unit = i.Unit
            }).ToList()
        };
    }
}
