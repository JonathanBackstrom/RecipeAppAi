using _1._Domain.Entities;
using _1._Domain.Interfaces;
using _3._Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace _3._Infrastructure.Repositories;

public class RecipeRepository(AppDbContext db) : IRecipeRepository
{

    public async Task<IEnumerable<Recipe>> GetAllRecipesAsync()
    {
        var recipes = await db.Recipes.ToListAsync();
        return recipes;
    }

    public async Task<Recipe?> GetRecipeByIdAsync(int id)
    {
        var recipe = await db.Recipes.FindAsync(id);
        return recipe;
    }

    public async Task<Recipe> AddAsync(Recipe recipe)
    {
        await db.AddAsync(recipe);
        await db.SaveChangesAsync();
        return recipe;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var recipe = await db.Recipes.FindAsync(id);

        if (recipe == null)
            return false;
        
        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Recipe> UpdateAsync(Recipe recipe)
    {
        var recipeToUpdate = await db.Recipes
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == recipe.Id) ?? throw new KeyNotFoundException($"Recipe with id {recipe.Id} not found.");

        recipeToUpdate.Title = recipe.Title;
        recipeToUpdate.Description = recipe.Description;
        recipeToUpdate.Instructions = recipe.Instructions;
        recipeToUpdate.ServingSize = recipe.ServingSize;
        recipeToUpdate.PrepTime = recipe.PrepTime;
        recipeToUpdate.CookTime = recipe.CookTime;
        recipeToUpdate.Difficulty = recipe.Difficulty;
        recipeToUpdate.ImagePath = recipe.ImagePath;
        recipeToUpdate.CategoryId = recipe.CategoryId;
        
        db.Ingredients.RemoveRange(recipeToUpdate.Ingredients);
        recipeToUpdate.Ingredients = recipe.Ingredients;

        await db.SaveChangesAsync();
        return recipeToUpdate;
    }

    public async Task<IEnumerable<Recipe>> SearchAsync(string query)
    {
        var recipes = await db.Recipes
            .Where(r => r.Title.Contains(query.ToLower()) || r.Description != null && r.Description.Contains(query.ToLower()))
            .ToListAsync();
        return recipes;
    }

}
