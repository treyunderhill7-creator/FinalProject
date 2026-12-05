using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class BreakfastFood
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string FoodGroup { get; set; } = string.Empty;

    [Range(0, 5000)]
    public int Calories { get; set; }

    public bool IsVegetarian { get; set; }
}
