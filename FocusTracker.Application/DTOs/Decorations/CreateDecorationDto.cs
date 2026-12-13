using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.Decorations;

public class CreateDecorationDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int RequiredMinutes { get; set; }

    public string? ImageUrl { get; set; }
}