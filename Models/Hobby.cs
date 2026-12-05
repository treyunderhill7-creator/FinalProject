using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class Hobby
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 168)]
    public int HoursPerWeek { get; set; }

    public bool IsOutdoor { get; set; }
}
