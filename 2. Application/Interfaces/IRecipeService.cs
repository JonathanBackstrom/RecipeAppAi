using _2._Application.DTOs;

namespace _2._Application.Interfaces;

public interface IRecipeService
{
    Task<IEnumerable<RecipeDto>> GetAllRecipesAsync();
    Task<RecipeDto?> GetRecipeByIdAsync(int id);
    Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createRecipeDto);
    Task<RecipeDto> UpdateRecipeAsync(UpdateRecipeDto updateRecipeDto);
    Task<bool> DeleteRecipeAsync(int id);
    Task<IEnumerable<RecipeDto>> SearchRecipeAsync(string query);
}
