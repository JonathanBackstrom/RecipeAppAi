using _1._Domain.Entities;

namespace _1._Domain.Interfaces;

public interface IRecipeRepository
{
    Task<IEnumerable<Recipe>> GetAllRecipesAsync();
    Task<Recipe?> GetRecipeByIdAsync(int id);
    Task<Recipe> AddAsync(Recipe recipe);
    Task<Recipe> UpdateAsync(Recipe recipe);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Recipe>> SearchAsync(string query);
}
