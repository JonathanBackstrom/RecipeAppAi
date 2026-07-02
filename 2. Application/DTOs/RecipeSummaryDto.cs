using System;
using System.Collections.Generic;
using System.Text;

namespace _2._Application.DTOs;

public class RecipeSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public TimeSpan PrepTime { get; set; }
    public TimeSpan CookTime { get; set; }
}
