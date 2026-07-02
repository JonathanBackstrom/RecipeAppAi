using _1._Domain.Entities;
using _1._Domain.Enums;
using _1._Domain.Interfaces;
using _2._Application.DTOs;
using _2._Application.Interfaces;
using _2._Application.Mappers;

namespace _2._Application.Services;

public class RecipeService(IRecipeRepository repository) : IRecipeService
{
    public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync()
    {
        var recipes = await repository.GetAllRecipesAsync();
        return recipes.Select(RecipeMapper.ToDto);
    }

    public async Task<RecipeDto?> GetRecipeByIdAsync(int id)
    {
        var recipe = await repository.GetRecipeByIdAsync(id);
        return recipe is not null ? RecipeMapper.ToDto(recipe) : null;
    }

    public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createRecipeDto)
    {
        var recipe = RecipeMapper.ToEntity(createRecipeDto);

        await repository.AddAsync(recipe);
        
        return RecipeMapper.ToDto(recipe);
    }

    public async Task<bool> DeleteRecipeAsync(int id)
    {
        if (await GetRecipeByIdAsync(id) is null)
            return false;
        await repository.DeleteAsync(id);
        return true;
    }

    public async Task<RecipeDto> UpdateRecipeAsync(UpdateRecipeDto updateRecipeDto)
    {
        if (await GetRecipeByIdAsync(updateRecipeDto.Id) is null)
            throw new KeyNotFoundException($"Recipe with id {updateRecipeDto.Id} not found.");

        var recipe = RecipeMapper.ToEntity(updateRecipeDto);
        await repository.UpdateAsync(recipe);
        return RecipeMapper.ToDto(recipe);
    }
    public async Task<IEnumerable<RecipeDto>> SearchRecipeAsync(string query)
    {
        var recipes = await repository.SearchAsync(query);
        return recipes.Select(RecipeMapper.ToDto);
    }
}
