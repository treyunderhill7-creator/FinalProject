using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class Movie
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int ReleaseYear { get; set; }

    [Range(0, 10)]
    public double Rating { get; set; }
}
