using System;
using System.Collections.Generic;
using System.Text;

namespace _2._Application.DTOs;

public class UpdateRecipeDto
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
    public int CategoryId { get; set; }
    public List<IngredientDto> Ingredients { get; set; } = new();
}
