using System;
using System.Collections.Generic;
using System.Text;

namespace _2._Application.DTOs;

public class RecipeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int ServingSize { get; set; }
    public TimeSpan PrepTime { get; set; }
    public TimeSpan CookTime { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<IngredientDto> Ingredients { get; set; } = new();
}
