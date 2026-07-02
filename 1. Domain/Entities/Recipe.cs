using _1._Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace _1._Domain.Entities;

public class Recipe
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; } = string.Empty;
    public int ServingSize { get; set; }
    public TimeSpan PrepTime { get; set; }
    public TimeSpan CookTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Difficulty Difficulty { get; set; }
    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

}
